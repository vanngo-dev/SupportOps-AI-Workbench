$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$env:DOTNET_CLI_HOME = Join-Path $repoRoot ".dotnet_home"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:NUGET_PACKAGES = Join-Path $repoRoot ".nuget/packages"
$env:UseSharedCompilation = "false"
$env:DOTNET_ROLL_FORWARD = "Major"

dotnet build (Join-Path $repoRoot "backend/SupportOpsAI.sln") -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet test (Join-Path $repoRoot "backend/SupportOpsAI.sln") -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
