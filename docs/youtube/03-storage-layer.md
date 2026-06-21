# 03 Storage Layer

## Story

The storage layer keeps imported tickets, knowledge documents, and evaluation results local in SQLite.

## Demo Beats

- Open `backend/src/SupportOpsAI.Domain/`.
- Open `backend/src/SupportOpsAI.Infrastructure/`.
- Explain repository ownership.
- Show `SUPPORTOPS_DB_PATH` in `.env.example`.

## Key Talking Points

- SQLite is enough for a local workbench.
- Repositories keep persistence out of API code.
- Roundtrip tests prove the schema and mappings work.
