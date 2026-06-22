$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$env:DOTNET_CLI_HOME = Join-Path $repoRoot ".dotnet_home"
$env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
$env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
$env:NUGET_PACKAGES = Join-Path $repoRoot ".nuget/packages"
$env:DOTNET_ROLL_FORWARD = "Major"
$env:UseSharedCompilation = "false"
$env:ASPNETCORE_URLS = "http://127.0.0.1:5000"

$apiProject = Join-Path $repoRoot "backend/src/SupportOpsAI.Api/SupportOpsAI.Api.csproj"

dotnet build $apiProject -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

dotnet run --project $apiProject --no-launch-profile --no-build
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
