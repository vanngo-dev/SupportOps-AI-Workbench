# Backend API Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/backend-api`

## Worktree

`..\supportops-backend-api`

## Ownership Boundaries

Owns:

- `backend/src/SupportOpsAI.Api/`
- `backend/tests/SupportOpsAI.IntegrationTests/`

## Files It May Edit

- API endpoint mapping, validation, filters, and API-local helpers under `backend/src/SupportOpsAI.Api/`
- Integration endpoint tests under `backend/tests/SupportOpsAI.IntegrationTests/`

## Files It Must Not Edit

- `docs/contracts/`
- `backend/src/SupportOpsAI.Contracts/`
- `frontend/`
- `backend/src/SupportOpsAI.Infrastructure/` except with explicit approval
- `backend/src/SupportOpsAI.Domain/`
- Other agents' test folders

## Implementation Scope

Must implement:

- `GET /health`
- `POST /tickets/import`
- `GET /tickets`
- `GET /tickets/{id}`
- `POST /knowledge`
- `GET /knowledge`
- `POST /tickets/{id}/triage`
- `POST /tickets/{id}/draft-reply`
- `POST /security/redact`
- `POST /evals/run`

Rules:

- Use frozen contract DTOs.
- Use application service interfaces.
- Do not implement SQLite.
- Do not implement AI provider logic.
- Do not implement PII redactor logic.
- Use test-only fake services if needed for endpoint tests.
- Do not change contracts.

## Test Commands

```powershell
dotnet build backend/SupportOpsAI.sln
dotnet test backend/SupportOpsAI.sln
```

## Required Commit Message

```text
Backend: implement API endpoints against frozen contracts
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
