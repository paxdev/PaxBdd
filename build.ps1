$ErrorActionPreference = 'Stop'

$solution = Join-Path $PSScriptRoot 'PaxBdd.slnx'

dotnet restore $solution
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet format $solution --verify-no-changes --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet build $solution --configuration Release --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test --solution $solution --configuration Release --no-build --no-restore
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
