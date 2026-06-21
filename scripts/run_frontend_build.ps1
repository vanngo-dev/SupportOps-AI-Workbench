$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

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
$frontendRoot = Join-Path $repoRoot "frontend"
$packageJsonPath = Join-Path $frontendRoot "package.json"
$packageLockPath = Join-Path $frontendRoot "package-lock.json"

if (-not (Test-Path $packageJsonPath)) {
    throw "Frontend package.json not found at '$packageJsonPath'."
}

Assert-CommandAvailable -CommandName "npm"

$env:npm_config_cache = Join-Path $repoRoot ".npm-cache"
New-Item -ItemType Directory -Force -Path $env:npm_config_cache | Out-Null

Push-Location $frontendRoot
try {
    if (Test-Path $packageLockPath) {
        Invoke-GateCommand -FilePath "npm" -Arguments @("ci", "--no-audit", "--no-fund")
    }
    else {
        Invoke-GateCommand -FilePath "npm" -Arguments @("install", "--no-audit", "--no-fund")
    }

    Invoke-GateCommand -FilePath "npm" -Arguments @("run", "build")
}
finally {
    Pop-Location
}
