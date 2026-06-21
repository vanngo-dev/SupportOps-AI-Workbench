# Storage/Data Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/storage-data`

## Worktree

`..\supportops-storage-data`

## Ownership Boundaries

Owns:

- `backend/src/SupportOpsAI.Domain/`
- `backend/src/SupportOpsAI.Infrastructure/`
- `backend/tests/SupportOpsAI.Tests/`

## Files It May Edit

- Domain entities and repository abstractions under `backend/src/SupportOpsAI.Domain/`
- SQLite persistence and repository implementations under `backend/src/SupportOpsAI.Infrastructure/`
- Storage-focused tests under `backend/tests/SupportOpsAI.Tests/`

## Files It Must Not Edit

- `docs/contracts/`
- `backend/src/SupportOpsAI.Contracts/`
- `backend/src/SupportOpsAI.Api/`
- `frontend/`
- Other agents' test folders

## Implementation Scope

Must implement:

- `Ticket` entity
- `KnowledgeDocument` entity
- `EvaluationResult` entity
- `ITicketRepository`
- `IKnowledgeRepository`
- `IEvaluationRepository`
- `SupportOpsDbContext`
- SQLite EF Core mappings
- `TicketRepository`
- `KnowledgeRepository`
- `EvaluationRepository`

Rules:

- Do not change API endpoints.
- Do not change frontend.
- Do not change contracts.
- Do not change `docs/contracts`.
- Avoid touching `Program.cs` unless necessary.

## Required Tests

- Save ticket.
- List tickets.
- Get ticket by ID.
- Save knowledge document.
- List knowledge documents.
- Save evaluation result.
- SQLite roundtrip.

## Test Commands

```powershell
dotnet build backend/SupportOpsAI.sln
dotnet test backend/SupportOpsAI.sln
```

## Required Commit Message

```text
Storage: implement SQLite persistence and repositories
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
