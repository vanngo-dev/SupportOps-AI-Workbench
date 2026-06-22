$ErrorActionPreference = "Stop"
Set-StrictMode -Version Latest

function Invoke-GateScript {
    param([string] $ScriptPath)

    if (-not (Test-Path $ScriptPath)) {
        throw "Gate script not found at '$ScriptPath'."
    }

    Write-Host "Running: $ScriptPath"
    & $ScriptPath
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

Invoke-GateScript -ScriptPath (Join-Path $PSScriptRoot "run_backend_tests.ps1")
Invoke-GateScript -ScriptPath (Join-Path $PSScriptRoot "run_frontend_build.ps1")
