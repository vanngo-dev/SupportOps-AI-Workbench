# SupportOps AI Workbench

SupportOps AI Workbench is a local-first AI workbench for customer support and operations teams. It imports tickets, searches a knowledge base, triages issues, drafts customer replies with citations, redacts sensitive data, and evaluates answer quality.

The project is intentionally built contract-first. API, DTO, error, interface, and configuration contracts are frozen before feature work starts, and each implementation stream works from the same anchor tag in a separate Git worktree.

## Overview

Support teams often need a safe way to test AI-assisted workflows before connecting production ticket systems or model providers. This workbench keeps the first version local and deterministic so teams can inspect the whole path from ticket import to reply quality evaluation.

The MVP demonstrates:

- Ticket import from CSV.
- Local SQLite persistence.
- Knowledge document creation and listing.
- Mock AI and RAG providers.
- Ticket triage.
- Draft replies with citations.
- PII redaction for email, phone, and order numbers.
- Evaluation cases and release gates.

## Target User

The target user is a support operations lead, support engineer, or internal tooling team that wants to prototype support AI workflows with local data and deterministic behavior before adding production integrations.

## Architecture

The backend is split into clear layers:

- `SupportOpsAI.Api`: ASP.NET Core Minimal API endpoints and HTTP error handling.
- `SupportOpsAI.Contracts`: frozen DTOs shared by backend tests and frontend types.
- `SupportOpsAI.Domain`: domain entities and repository contracts.
- `SupportOpsAI.Application`: use-case services and provider interfaces.
- `SupportOpsAI.Infrastructure`: SQLite, mock AI/RAG, redaction, and adapters.

The frontend is a React + TypeScript + Vite workbench that talks to the backend through `frontend/src/api/supportOpsClient.ts`.

## Setup

Prerequisites:

- .NET SDK capable of building `net8.0`.
- Node.js and npm.
- Git with worktree support.

Install frontend dependencies:

```powershell
cd frontend
npm install
cd ..
```

Environment configuration starts from `.env.example`:

```text
SUPPORTOPS_DB_PATH=./data/supportops.db
SUPPORTOPS_AI_PROVIDER=mock
SUPPORTOPS_RAG_PROVIDER=mock
VITE_SUPPORTOPS_API_BASE_URL=http://127.0.0.1:5000
```

## Run Backend

```powershell
.\scripts\start_backend.ps1
```

The backend listens on `http://127.0.0.1:5000` by default. Health check:

```powershell
Invoke-RestMethod http://127.0.0.1:5000/health
```

## Run Frontend

```powershell
.\scripts\start_frontend.ps1
```

The frontend dev server uses Vite on `http://127.0.0.1:5173`.

## Test Commands

Backend build and tests:

```powershell
.\scripts\run_backend_tests.ps1
```

Frontend install and build:

```powershell
.\scripts\run_frontend_build.ps1
```

Full release verification:

```powershell
.\scripts\verify_release.ps1
```

## Sample Workflow

1. Start the backend.
2. Start the frontend.
3. Import `data/sample_tickets.csv`.
4. Add knowledge from `data/sample_knowledge_base.md`.
5. Select a ticket and run triage.
6. Draft a customer reply.
7. Review citations.
8. Redact customer text that contains PII.
9. Run evaluations from `data/sample_eval_cases.json`.

## Contract-First Parallel Workflow

The implementation uses this sequence:

1. Freeze contracts in `docs/contracts/` and `backend/src/SupportOpsAI.Contracts/`.
2. Create the compileable anchor skeleton.
3. Tag the anchor as `v0.1-contract-anchor`.
4. Create worktrees with `.\scripts\setup_worktrees.ps1`.
5. Run feature agents on isolated branches.
6. Commit each feature branch and stop.
7. Merge through `integration/v0.1` in the documented order.
8. Run gates after each merge.

Feature agents must not change frozen contracts without explicit approval.

## Tutorial Notes

The `docs/youtube/` folder contains a step-by-step tutorial outline for explaining the project from contract freeze through integration and release.

## Known Limitations

- Local-first only; no authentication or multi-user access.
- Mock AI/RAG provider first; no production model provider is required.
- SQLite is the local persistence target.
- Sample data is synthetic and intentionally small.
- The frontend build includes a sandbox-compatible Vite helper script used by this repo's local gates.
