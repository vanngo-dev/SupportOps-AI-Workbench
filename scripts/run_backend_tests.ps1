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
$solutionPath = Join-Path $repoRoot "backend/SupportOpsAI.sln"

if (-not (Test-Path $solutionPath)) {
    throw "Solution file not found at '$solutionPath'."
}

Assert-CommandAvailable -CommandName "dotnet"
Initialize-DotNetGateEnvironment -RepoRoot $repoRoot

Invoke-GateCommand -FilePath "dotnet" -Arguments @(
    "test",
    $solutionPath,
    "-m:1",
    "--nologo",
    "/p:BuildInParallel=false",
    "/p:UseSharedCompilation=false"
)
