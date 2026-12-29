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
    Copy-Item $package.FullName $sample
    Push-Location $sample
    try {
        dotnet restore PaxBdd.Sample.csproj --configfile nuget.config --packages (Join-Path $temporaryDirectory 'cache') --no-http-cache -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion"
        if ($LASTEXITCODE -ne 0) { throw 'Sample restore failed.' }
        dotnet run --project PaxBdd.Sample.csproj --configuration Release --no-restore -p:UseLocalPaxBddPackage=true "-p:PaxBddPackageVersion=$packageVersion" -- -result-xml results.xml
        if ($LASTEXITCODE -ne 0) { throw 'Sample tests failed.' }
        [xml] $results = Get-Content 'results.xml'
        $assembly = $results.assemblies.assembly
        if (([int] $assembly.total - [int] $assembly.skipped - [int] $assembly.'not-run') -lt 1) { throw 'Sample ran no tests.' }
    }
    finally {
        Pop-Location
    }
}
finally {
    Remove-Item $temporaryDirectory -Recurse -Force -ErrorAction SilentlyContinue
}
