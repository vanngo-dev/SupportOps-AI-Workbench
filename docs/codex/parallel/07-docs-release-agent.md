# Docs/Release Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/docs-release`

## Worktree

`..\supportops-docs-release`

## Ownership Boundaries

Owns:

- `README.md`
- `docs/`
- `.env.example`
- `scripts/verify_release.ps1`
- `scripts/start_backend.ps1`
- `scripts/start_frontend.ps1`

## Files It May Edit

- README and documentation files
- Release verification script
- Backend/frontend start scripts
- `.env.example`

## Files It Must Not Edit

- Backend production code
- Frontend production code
- `backend/src/SupportOpsAI.Contracts/`
- `docs/contracts/` except explanatory documentation updates explicitly approved during integration

## Implementation Scope

Must create:

- `docs/youtube/00-project-overview.md`
- `docs/youtube/01-contract-freeze.md`
- `docs/youtube/02-backend-api.md`
- `docs/youtube/03-storage-layer.md`
- `docs/youtube/04-frontend-dashboard.md`
- `docs/youtube/05-ai-rag-adapter.md`
- `docs/youtube/06-evaluation-tests.md`
- `docs/youtube/07-security-pii-redaction.md`
- `docs/youtube/08-integration.md`
- `docs/youtube/09-release.md`

README must include:

- Overview
- Architecture
- Setup
- Run backend
- Run frontend
- Test commands
- Sample workflow
- Contract-first parallel workflow
- Known limitations

Rules:

- Do not change backend production code.
- Do not change frontend production code.
- Do not change contracts except explanatory docs.

## Test Commands

```powershell
.\scripts\verify_release.ps1
```

## Required Commit Message

```text
Docs: add setup run testing and tutorial docs
```

## Stop-After-Commit Rule

Commit your branch and stop. Do not merge into `integration/v0.1`.

## Final Report Format

```text
Branch:
Commit:
Files changed:
Tests run:
Build result:
Known limitations:
Integration notes:
```
