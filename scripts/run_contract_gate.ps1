$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

function Initialize-DotNetGateEnvironment {
    param([string] $RepoRoot)

    $env:DOTNET_CLI_HOME = Join-Path $RepoRoot ".dotnet_home"
    $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = "1"
    $env:NUGET_PACKAGES = Join-Path $RepoRoot ".nuget/packages"
    $env:UseSharedCompilation = "false"
    $env:DOTNET_ROLL_FORWARD = "Major"

    New-Item -ItemType Directory -Force -Path $env:DOTNET_CLI_HOME | Out-Null
    New-Item -ItemType Directory -Force -Path $env:NUGET_PACKAGES | Out-Null
}

function Assert-CommandAvailable {
    param([string] $CommandName)

    if (-not (Get-Command $CommandName -ErrorAction SilentlyContinue)) {
        throw "Required command '$CommandName' was not found on PATH."
    }
}

function Invoke-GateCommand {
    param(
        [string] $FilePath,
        [string[]] $Arguments
    )

    Write-Host "Running: $FilePath $($Arguments -join ' ')"
    & $FilePath @Arguments
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..")).Path
$contractProject = Join-Path $repoRoot "backend/src/SupportOpsAI.Contracts/SupportOpsAI.Contracts.csproj"
$contractTestsProject = Join-Path $repoRoot "backend/tests/SupportOpsAI.ContractTests/SupportOpsAI.ContractTests.csproj"

foreach ($path in @($contractProject, $contractTestsProject)) {
    if (-not (Test-Path $path)) {
        throw "Required project file not found at '$path'."
    }
}

Assert-CommandAvailable -CommandName "dotnet"
Initialize-DotNetGateEnvironment -RepoRoot $repoRoot

Invoke-GateCommand -FilePath "dotnet" -Arguments @(
    "build",
    $contractProject,
    "-m:1",
    "--nologo",
    "/p:BuildInParallel=false",
    "/p:UseSharedCompilation=false"
)

Invoke-GateCommand -FilePath "dotnet" -Arguments @(
    "test",
    $contractTestsProject,
    "-m:1",
    "--nologo",
    "/p:BuildInParallel=false",
    "/p:UseSharedCompilation=false"
)
