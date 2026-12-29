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

$packageDirectory = Join-Path $PSScriptRoot 'artifacts/packages'
$package = Join-Path $packageDirectory 'PaxBdd.0.1.0-alpha.1.nupkg'
if (Test-Path $package) { Remove-Item $package -Force }
dotnet pack (Join-Path $PSScriptRoot 'src/PaxBdd/PaxBdd.csproj') --configuration Release --no-build --no-restore --output $packageDirectory
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if (-not (Test-Path $package)) { throw "Package was not created: $package" }

$temporaryDirectory = Join-Path ([System.IO.Path]::GetTempPath()) ([System.Guid]::NewGuid().ToString())
$sample = Join-Path $temporaryDirectory 'sample'
try {
    New-Item $sample -ItemType Directory | Out-Null
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.cs') $sample
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/*.csproj') $sample
    Copy-Item (Join-Path $PSScriptRoot 'samples/PaxBdd.Sample/nuget.config') $sample
    Copy-Item (Join-Path $PSScriptRoot 'Directory.Packages.props') $sample
    Copy-Item $package $sample
    Push-Location $sample
    try {
        dotnet restore PaxBdd.Sample.csproj --configfile nuget.config --packages (Join-Path $temporaryDirectory 'cache') --no-http-cache -p:UseLocalPaxBddPackage=true
        if ($LASTEXITCODE -ne 0) { throw 'Sample restore failed.' }
        dotnet run --project PaxBdd.Sample.csproj --configuration Release --no-restore -p:UseLocalPaxBddPackage=true -- -result-xml results.xml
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
