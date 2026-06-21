# AI/RAG Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/ai-rag-provider`

## Worktree

`..\supportops-ai-rag`

## Ownership Boundaries

Owns:

- `backend/src/SupportOpsAI.Application/Ai/`
- `backend/src/SupportOpsAI.Application/Rag/`
- `backend/src/SupportOpsAI.Infrastructure/Ai/`
- `backend/src/SupportOpsAI.Infrastructure/Rag/`
- `backend/tests/SupportOpsAI.Tests/`

## Files It May Edit

- AI and RAG application services under owned Application folders
- Mock provider implementations under owned Infrastructure folders
- AI/RAG-focused tests under `backend/tests/SupportOpsAI.Tests/`

## Files It Must Not Edit

- `docs/contracts/`
- `backend/src/SupportOpsAI.Contracts/`
- `backend/src/SupportOpsAI.Api/`
- `frontend/`
- Security-owned folders

## Implementation Scope

Must implement:

- `IAiProvider`
- `IRagProvider`
- `MockAiProvider`
- `MockRagProvider`
- `TriageService`
- `DraftReplyService`

Mock behavior:

- Wrong item tickets classify as `order_issue`.
- Refund tickets cite refund policy.
- Shipping tickets cite shipping policy.
- Missing order issue information includes order number.
- Draft replies are professional and concise.
- Draft replies include citations when knowledge is available.

Rules:

- Do not change API.
- Do not change frontend.
- Do not change contracts.

## Required Tests

- Triage category.
- Triage priority.
- Draft reply generation.
- Citation generation.
- Missing information detection.

## Test Commands

```powershell
dotnet build backend/SupportOpsAI.sln
dotnet test backend/SupportOpsAI.sln
```

## Required Commit Message

```text
AI: implement mock AI and RAG providers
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
