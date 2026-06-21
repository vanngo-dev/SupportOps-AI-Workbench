# Configuration Contract

Status: frozen for `v0.1-contract-anchor`.

Configuration is local-first and environment-variable driven.

## Environment Variables

| Name | Required | Default | Notes |
| --- | --- | --- | --- |
| SUPPORTOPS_DB_PATH | yes | `./data/supportops.db` | SQLite database path. |
| SUPPORTOPS_AI_PROVIDER | yes | `mock` | AI provider key. Only `mock` is required for v0.1. |
| SUPPORTOPS_RAG_PROVIDER | yes | `mock` | RAG provider key. Only `mock` is required for v0.1. |
| VITE_SUPPORTOPS_API_BASE_URL | yes | `http://127.0.0.1:5000` | Frontend API base URL. |

## Provider Keys

The v0.1 anchor requires these provider keys:

- `mock`

Future provider keys must be additive and must not change existing request or response contracts.

## Local Paths

Relative paths are resolved from the repository root when running scripts from the root. Backend implementation may resolve paths from the process working directory but must document any difference before release.

## Configuration Failure Rules

- Missing required values should fail fast at startup or return a clear `INTERNAL_ERROR` during local development.
- Unknown provider values should fail fast with a safe message.
- Secrets are not required for the mock provider and must not be added to `.env.example`.
