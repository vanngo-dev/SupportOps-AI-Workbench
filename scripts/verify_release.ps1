$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

& (Join-Path $repoRoot "scripts/run_contract_gate.ps1")
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

& (Join-Path $repoRoot "scripts/run_frontend_build.ps1")
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
