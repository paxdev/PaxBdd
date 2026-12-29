$ErrorActionPreference = 'Stop'

$solution = Join-Path $PSScriptRoot 'PaxBdd.slnx'

dotnet restore $solution
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet restore (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/PaxBdd.Sample.csproj')
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet format $solution --verify-no-changes --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet build $solution --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test --solution $solution --configuration Release --no-build --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$library = Join-Path $PSScriptRoot 'src/PaxBdd/PaxBdd.csproj'
$packageVersion = dotnet msbuild $library -getProperty:PackageVersion -property:Configuration=Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if (-not $packageVersion) { throw 'Package version is missing.' }
$temporaryDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid().ToString())
$sample = Join-Path $temporaryDirectory 'sample'
try {
    New-Item $sample -ItemType Directory | Out-Null
    $packageDirectory = Join-Path $temporaryDirectory 'packages'
    dotnet pack $library --configuration Release --no-build --no-restore --output $packageDirectory
    if ($LASTEXITCODE -ne 0) { throw 'Package creation failed.' }
    $packages = @(Get-ChildItem $packageDirectory -Filter '*.nupkg' -File)
    if ($packages.Count -ne 1) { throw 'Expected exactly one package.' }
    $package = $packages[0]
    $artifacts = Join-Path $PSScriptRoot 'artifacts/packages'
    New-Item $artifacts -ItemType Directory -Force | Out-Null
    Copy-Item $package.FullName $artifacts -Force
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.cs') $sample
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.csproj') $sample
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/nuget.config') $sample
    Copy-Item (Join-Path $PSScriptRoot 'Directory.Packages.props') $sample
    Copy-Item (Join-Path $PSScriptRoot 'global.json') $sample
    Copy-Item $package.FullName $sample
    Push-Location $sample
    try {
        foreach ($xunitVersion in @('3.2.2', '4.0.4')) {
            Remove-Item 'bin/Release/net10.0/TestResults/results.xml' -Force -ErrorAction SilentlyContinue
            dotnet restore PaxBdd.Sample.csproj --configfile nuget.config --packages (Join-Path $temporaryDirectory 'cache') --no-http-cache -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion" "-p:XunitVersion=$xunitVersion"
            if ($LASTEXITCODE -ne 0) { throw 'Sample restore failed.' }
            $assets = Get-Content 'obj/project.assets.json' -Raw | ConvertFrom-Json
            if (-not $assets.libraries."xunit.v3.core/$xunitVersion" -or -not $assets.libraries."xunit.v3.extensibility.core/$xunitVersion") { throw 'Sample changed xUnit version.' }
            dotnet test --project PaxBdd.Sample.csproj --configuration Release --no-restore -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion" "-p:XunitVersion=$xunitVersion" -- --report-xunit --report-xunit-filename results.xml
            if ($LASTEXITCODE -ne 0) { throw 'Sample tests failed.' }
            [xml] $results = Get-Content 'bin/Release/net10.0/TestResults/results.xml'
            $assembly = $results.assemblies.assembly
            if (([int] $assembly.total - [int] $assembly.skipped - [int] $assembly.'not-run') -lt 1) { throw 'Sample ran no tests.' }
        }
        Remove-Item 'global.json'
        dotnet restore PaxBdd.Sample.csproj --configfile nuget.config --packages (Join-Path $temporaryDirectory 'cache') --no-http-cache -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion" -p:XunitVersion=3.2.2 -p:UseVSTest=true
        if ($LASTEXITCODE -ne 0) { throw 'VSTest sample restore failed.' }
        $assets = Get-Content 'obj/project.assets.json' -Raw | ConvertFrom-Json
        if (-not $assets.libraries.'xunit.v3.core/3.2.2' -or -not $assets.libraries.'xunit.v3.extensibility.core/3.2.2') { throw 'VSTest sample changed xUnit version.' }
        dotnet test PaxBdd.Sample.csproj --configuration Release --no-restore -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion" -p:XunitVersion=3.2.2 -p:UseVSTest=true --logger "trx;LogFileName=results.trx" --results-directory TestResults
        if ($LASTEXITCODE -ne 0) { throw 'VSTest sample tests failed.' }
        [xml] $results = Get-Content 'TestResults/results.trx'
        if ([int] $results.TestRun.ResultSummary.Counters.passed -lt 1) { throw 'VSTest sample ran no tests.' }
    }
    finally {
        Pop-Location
    }
}
finally {
    Remove-Item $temporaryDirectory -Recurse -Force -ErrorAction SilentlyContinue
}
