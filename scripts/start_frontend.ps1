$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")
$env:npm_config_cache = Join-Path $repoRoot ".npm-cache"

Push-Location (Join-Path $repoRoot "frontend")
try {
    npm install --ignore-scripts --no-audit --no-fund
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    npm run dev
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
    Pop-Location
}
