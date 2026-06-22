$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

function Invoke-GateScript {
    param([string] $ScriptPath)

    if (-not (Test-Path $ScriptPath)) {
        throw "Gate script not found at '$ScriptPath'."
    }

    Write-Host "Running: $ScriptPath"
    & powershell -NoProfile -ExecutionPolicy Bypass -File $ScriptPath
    if ($LASTEXITCODE -ne 0) {
        exit $LASTEXITCODE
    }
}

Write-Host "Running SupportOps AI Workbench release verification..."

Invoke-GateScript -ScriptPath (Join-Path $repoRoot "scripts/run_contract_gate.ps1")
Invoke-GateScript -ScriptPath (Join-Path $repoRoot "scripts/run_frontend_build.ps1")

Write-Host "Release verification passed."
