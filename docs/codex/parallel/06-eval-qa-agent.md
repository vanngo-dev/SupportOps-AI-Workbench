# Evaluation/QA Agent

Include `00-universal-agent-rules.md` in your working context before making changes.

## Branch

`feature/eval-qa`

## Worktree

`..\supportops-eval-qa`

## Ownership Boundaries

Owns:

- `backend/tests/`
- `data/sample_eval_cases.json`
- `scripts/run_backend_tests.ps1`
- `scripts/run_frontend_build.ps1`
- `scripts/run_contract_gate.ps1`
- `scripts/run_integration_gate.ps1`

## Files It May Edit

- Evaluation fixtures in `data/sample_eval_cases.json`
- Test files under `backend/tests/`
- Gate scripts listed above

## Files It Must Not Edit

- `docs/contracts/`
- `backend/src/SupportOpsAI.Contracts/`
- Production backend code unless required for test compilation
- Frontend app code
- Docs-release-owned files outside the listed scripts

## Implementation Scope

Must implement:

- Evaluation fixtures
- Contract gate
- Backend test gate
- Frontend build gate
- Integration gate

Evaluation cases:

- Wrong item ticket triage.
- Refund ticket triage.
- Shipping ticket triage.
- Draft reply contains helpful answer.
- Citations are present.
- PII redaction works.

Rules:

- Do not change production backend code unless required for test compilation.
- Do not change frontend app code.
- Do not change contracts.

## Test Commands

```powershell
dotnet test backend/SupportOpsAI.sln
```

## Required Commit Message

```text
QA: add evaluation fixtures and gate scripts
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
