param(
    [ValidateNotNullOrEmpty()]
    [string] $Version = '0.0.0-dev'
)

$ErrorActionPreference = 'Stop'

$solution = Join-Path $PSScriptRoot 'PaxBdd.slnx'

dotnet restore $solution
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet restore (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/PaxBdd.Sample.csproj')
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet format $solution --verify-no-changes --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet build $solution --configuration Release --no-restore "-p:Version=$Version" -p:IncludeSourceRevisionInInformationalVersion=false
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test --solution $solution --configuration Release --no-build --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$library = Join-Path $PSScriptRoot 'src/PaxBdd/PaxBdd.csproj'
$packageVersions = dotnet msbuild $library -getItem:PackageVersion | ConvertFrom-Json
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
$xunitVersions = @(
    ($packageVersions.Items.PackageVersion | Where-Object Identity -eq 'xunit.v3.extensibility.core').Version
    ($packageVersions.Items.PackageVersion | Where-Object Identity -eq 'xunit.v3.core').Version
)
if ($xunitVersions.Count -ne 2 -or @($xunitVersions | Where-Object { -not $_ }).Count -ne 0) { throw 'xUnit versions are missing.' }
$temporaryDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid().ToString())
try {
    $packageDirectory = Join-Path $temporaryDirectory 'packages'
    dotnet pack $library --configuration Release --no-build --no-restore --output $packageDirectory "-p:Version=$Version"
    if ($LASTEXITCODE -ne 0) { throw 'Package creation failed.' }
    $packages = @(Get-ChildItem $packageDirectory -Filter '*.nupkg' -File)
    if ($packages.Count -ne 1) { throw 'Expected exactly one package.' }
    $package = $packages[0]
    $archive = [System.IO.Compression.ZipFile]::OpenRead($package.FullName)
    try {
        $manifests = @($archive.Entries | Where-Object { $_.FullName -like '*.nuspec' })
        if ($manifests.Count -ne 1) { throw 'Expected exactly one package manifest.' }
        $reader = [System.IO.StreamReader]::new($manifests[0].Open())
        try {
            [xml] $manifest = $reader.ReadToEnd()
        }
        finally {
            $reader.Dispose()
        }
        $actualVersion = [string] $manifest.package.metadata.version
        if ($actualVersion -cne $Version) { throw "Expected package version '$Version', got '$actualVersion'." }
    }
    finally {
        $archive.Dispose()
    }
    $artifacts = Join-Path $PSScriptRoot 'artifacts/packages'
    New-Item $artifacts -ItemType Directory -Force | Out-Null
    Copy-Item $package.FullName $artifacts -Force
    $caseNumber = 0
    foreach ($xunitVersion in $xunitVersions) {
        foreach ($useVSTest in @($false, $true)) {
            $caseNumber++
            $sample = Join-Path $temporaryDirectory "sample-$caseNumber"
            New-Item $sample -ItemType Directory | Out-Null
            Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.cs') $sample
            Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.csproj') $sample
            Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/nuget.config') $sample
            Copy-Item (Join-Path $PSScriptRoot 'Directory.Packages.props') $sample
            Copy-Item $package.FullName $sample
            $settings = Get-Content (Join-Path $PSScriptRoot 'global.json') -Raw | ConvertFrom-Json
            if ($useVSTest) { $settings.test.runner = 'VSTest' }
            $settings | ConvertTo-Json -Depth 10 | Set-Content (Join-Path $sample 'global.json')
            Push-Location $sample
            try {
                $properties = @('-p:UseLocalPaxBddPackage=true', "-p:PaxBddPackageVersion=$Version", "-p:XunitVersion=$xunitVersion", "-p:UseVSTest=$useVSTest")
                dotnet restore PaxBdd.Sample.csproj --configfile nuget.config --packages (Join-Path $temporaryDirectory 'cache') --no-http-cache -warnaserror:NU1608 @properties
                if ($LASTEXITCODE -ne 0) { throw "Sample restore failed for $xunitVersion (VSTest: $useVSTest)." }
                $assets = Get-Content 'obj/project.assets.json' -Raw | ConvertFrom-Json
                if (-not $assets.libraries."PaxBdd/$Version") { throw "Sample did not resolve PaxBdd version '$Version'." }
                $xunitPackage = if ($useVSTest) { 'xunit.v3.mtp-off' } else { 'xunit.v3.core' }
                if (-not $assets.libraries."$xunitPackage/$xunitVersion" -or -not $assets.libraries."xunit.v3.extensibility.core/$xunitVersion") { throw 'Sample changed xUnit version.' }
                $testArguments = if ($useVSTest) {
                    @('PaxBdd.Sample.csproj', '--logger', 'trx;LogFileName=results.trx', '--results-directory', 'TestResults')
                }
                else {
                    @('--project', 'PaxBdd.Sample.csproj')
                }
                $runnerArguments = if ($useVSTest) { @() } else { @('--', '--minimum-expected-tests', '1') }
                dotnet test @testArguments --configuration Release --no-restore @properties @runnerArguments
                if ($LASTEXITCODE -ne 0) { throw "Sample tests failed for $xunitVersion (VSTest: $useVSTest)." }
                if ($useVSTest) {
                    [xml] $results = Get-Content 'TestResults/results.trx'
                    if ([int] $results.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'VSTest sample ran no tests.' }
                }
            }
            finally {
                Pop-Location
            }
        }
    }
}
finally {
    Remove-Item $temporaryDirectory -Recurse -Force -ErrorAction SilentlyContinue
}
