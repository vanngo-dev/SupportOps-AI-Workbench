# Integration Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`integration/v0.1`

## Worktree

Main repo root.

## Ownership Boundaries

Owns integration only.

## Files It May Edit

- Files required to resolve merge conflicts.
- Small compatibility fixes required to pass gates after merges.

## Files It Must Not Edit

- Frozen contracts unless a required contract change is reported and explicitly approved.
- Unrelated feature code.
- New feature files not needed for integration.

## Merge Scope

Must merge:

- `feature/storage-data`
- `feature/ai-rag-provider`
- `feature/security-pii`
- `feature/backend-api`
- `feature/eval-qa`
- `feature/frontend-ui`
- `feature/docs-release`

Merge order:

1. `feature/storage-data`
2. `feature/ai-rag-provider`
3. `feature/security-pii`
4. `feature/backend-api`
5. `feature/eval-qa`
6. `feature/frontend-ui`
7. `feature/docs-release`

After each merge:

```powershell
dotnet test backend/SupportOpsAI.sln
```

If frontend changed:

```powershell
cd frontend
npm install
npm run build
cd ..
```

Rules:

- Do not add new features.
- Only fix integration issues.
- Do not change frozen contracts unless absolutely necessary.
- If contract change is required, stop and report before changing.
- Run final full gate.

## Final Full Gate

```powershell
dotnet test backend/SupportOpsAI.sln
cd frontend
npm run build
cd ..
```

## Required Commit Message

```text
Integration: merge parallel workstreams and pass full gate
```

## Final Report Format

```text
Branches merged:
Conflicts resolved:
Tests run:
Frontend build result:
Known limitations:
How to run backend:
How to run frontend:
Next recommended improvement:
```
