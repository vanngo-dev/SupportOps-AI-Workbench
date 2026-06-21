# Security/PII Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/security-pii`

## Worktree

`..\supportops-security-pii`

## Ownership Boundaries

Owns:

- `backend/src/SupportOpsAI.Application/Security/`
- `backend/src/SupportOpsAI.Infrastructure/Security/`
- `backend/tests/SupportOpsAI.SecurityTests/`

## Files It May Edit

- Security application services under owned Application folder
- PII redaction implementations under owned Infrastructure folder
- Security tests under `backend/tests/SupportOpsAI.SecurityTests/`

## Files It Must Not Edit

- `docs/contracts/`
- `backend/src/SupportOpsAI.Contracts/`
- `backend/src/SupportOpsAI.Api/`
- `frontend/`
- AI/RAG-owned folders

## Implementation Scope

Must implement:

- `IPiiRedactor`
- `RegexPiiRedactor`

Detect and redact:

- email
- phone
- order number

Use replacements:

- `[EMAIL]`
- `[PHONE]`
- `[ORDER_NUMBER]`

Rules:

- Do not change API.
- Do not change frontend.
- Do not change contracts.

## Required Tests

- Email redaction.
- Phone redaction.
- Order number redaction.
- Multiple PII types.
- Empty input.
- Text with no PII.
- Prompt-injection-looking text.

## Test Commands

```powershell
dotnet build backend/SupportOpsAI.sln
dotnet test backend/SupportOpsAI.sln
```

## Required Commit Message

```text
Security: implement PII redaction and safety tests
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
