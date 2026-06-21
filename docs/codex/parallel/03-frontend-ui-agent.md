# Frontend UI Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/frontend-ui`

## Worktree

`..\supportops-frontend-ui`

## Ownership Boundaries

Owns:

- `frontend/`

## Files It May Edit

- All files under `frontend/`

## Files It Must Not Edit

- `docs/contracts/`
- `backend/`
- `data/`
- `scripts/` except with explicit approval

## Implementation Scope

Must implement:

- `HealthPanel`
- `TicketImport`
- `TicketList`
- `TicketDetail`
- `KnowledgePanel`
- `TriagePanel`
- `DraftReplyPanel`
- `CitationList`
- `EvaluationPanel`
- `RedactionPanel`

API client:

- `frontend/src/api/supportOpsClient.ts`

Types:

- `frontend/src/api/types.ts`

Workflow:

1. Check health.
2. Import tickets.
3. List tickets.
4. Select ticket.
5. Add knowledge document.
6. Run triage.
7. Draft reply.
8. View citations.
9. Redact text.
10. Run evaluations.

Rules:

- Do not change backend.
- Do not change contracts.
- Use `VITE_SUPPORTOPS_API_BASE_URL`.

## Test Commands

```powershell
cd frontend
npm install
npm run build
```

## Required Commit Message

```text
Frontend: implement support operations dashboard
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
