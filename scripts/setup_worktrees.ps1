$ErrorActionPreference = "Stop"

$repoRoot = Resolve-Path (Join-Path $PSScriptRoot "..")

Push-Location $repoRoot
try {
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-backend-api -b feature/backend-api v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-storage-data -b feature/storage-data v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-frontend-ui -b feature/frontend-ui v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-ai-rag -b feature/ai-rag-provider v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-security-pii -b feature/security-pii v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-eval-qa -b feature/eval-qa v0.1-contract-anchor
    git -c "safe.directory=$repoRoot" worktree add ..\supportops-docs-release -b feature/docs-release v0.1-contract-anchor
}
finally {
    Pop-Location
}
