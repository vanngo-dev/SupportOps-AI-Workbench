# 02 Backend API

## Story

The API layer exposes the frozen HTTP surface and delegates real work to application interfaces.

## Demo Beats

- Open `backend/src/SupportOpsAI.Api/Program.cs`.
- Show `GET /health`.
- Show the target endpoints in `docs/contracts/api.md`.
- Explain how fake services can support endpoint tests before infrastructure is merged.

## Key Talking Points

- Minimal APIs keep the HTTP boundary easy to inspect.
- The API should not know SQLite, AI provider internals, or redaction internals.
- Integration tests protect the HTTP contract.
