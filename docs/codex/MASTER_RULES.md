# Codex Master Rules

This repository uses contract-first true parallel implementation.

## Rules

1. Contracts are frozen before parallel feature work starts.
2. Feature agents branch from `v0.1-contract-anchor`.
3. Feature agents must stay inside their assigned ownership boundaries.
4. Feature agents must not change `docs/contracts/` or `backend/src/SupportOpsAI.Contracts/` unless explicitly approved.
5. Feature agents must run their assigned gate before committing.
6. Feature agents must commit and stop.
7. Feature agents must not merge into `integration/v0.1`.
8. Integration happens only on `integration/v0.1`.
9. Integration fixes are limited to compatibility and build/test issues.
10. Any required contract change stops the integration flow and requires explicit review.

## Branches

- `main`: stable only
- `integration/v0.1`: integration branch
- `contract-freeze/v0.1`: frozen contracts and compileable skeleton, represented by tag `v0.1-contract-anchor`
- `feature/backend-api`
- `feature/storage-data`
- `feature/frontend-ui`
- `feature/ai-rag-provider`
- `feature/security-pii`
- `feature/eval-qa`
- `feature/docs-release`
