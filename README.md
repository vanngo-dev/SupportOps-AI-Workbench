# SupportOps AI Workbench

SupportOps AI Workbench is a local-first AI workbench for customer support and operations teams. It imports support tickets, searches a knowledge base, triages issues, drafts customer replies with citations, redacts sensitive data, and evaluates answer quality.

This repository is prepared for contract-first, true parallel implementation. The first milestone freezes API, data, interface, error, and configuration contracts, then creates a compileable anchor for parallel Codex agents.

## MVP Scope

- Import tickets from local CSV files.
- Store tickets, knowledge documents, draft replies, triage results, redaction results, and evaluation output locally.
- Search local knowledge documents through a provider abstraction.
- Draft customer replies with citations using an AI provider abstraction.
- Redact email addresses, phone numbers, and order numbers.
- Run evaluation cases against triage, drafting, citation, and redaction behavior.
- Keep the first implementation mock-provider first so the project works without cloud credentials.

## Target User

The target user is a support operations lead, support engineer, or tooling-minded customer support team that wants to test AI-assisted workflows locally before connecting production systems or external providers.

## Tech Stack

- Backend: .NET 8, ASP.NET Core Minimal APIs, C#
- Contracts: shared DTO project with frozen request and response shapes
- Persistence: SQLite local database, implemented behind repository abstractions
- Frontend: React, TypeScript, Vite
- AI and RAG: provider interfaces with mock implementations first
- Tests: .NET test projects for contracts, integration, security, and application behavior
- Data: local sample CSV, Markdown knowledge base, and JSON evaluation cases

## Architecture Overview

The backend is split into API, Contracts, Domain, Application, and Infrastructure projects. The API layer exposes frozen HTTP endpoints and delegates to application interfaces. The Application layer owns service contracts and use-case orchestration. The Infrastructure layer owns SQLite, mock providers, search, and redaction implementations. The frontend consumes the API through typed client functions.

The system is intentionally local-first for the MVP. All persistence is file-based SQLite, and AI/RAG behavior starts with deterministic mock providers. External AI, hosted vector databases, authentication, multi-user collaboration, and production deployment are out of scope for the anchor.

## True Parallel Contract-First Workflow

1. Freeze contracts in `docs/contracts/` and `backend/src/SupportOpsAI.Contracts/`.
2. Create a compileable anchor skeleton with stable project and file boundaries.
3. Tag the anchor as `v0.1-contract-anchor`.
4. Create independent worktrees from the same tag.
5. Assign each Codex agent a strict ownership boundary.
6. Implement feature branches in parallel without changing frozen contracts.
7. Merge through `integration/v0.1` with gates after every merge.

## Local-First Limitation

The MVP is designed for local evaluation only. It does not include authentication, cloud deployment, shared multi-user storage, hosted observability, or production provider credentials. Sensitive data should be tested with synthetic examples only.

## Mock AI First

The first provider implementation is mock-based by design. This keeps the project reproducible, testable, and suitable for contract-first development before any external model or retrieval provider is introduced.

## Testing Strategy

- Contract tests verify stable response shapes and endpoint behavior.
- Application tests verify provider and service behavior.
- Security tests verify redaction behavior and prompt-injection-looking input handling.
- Integration gates verify the backend test suite and frontend build.
- Release verification runs all available gates before a tag or release.

## Current Milestone

The repository is being prepared for the `v0.1-contract-anchor`. Feature implementation starts only after the anchor tag exists and parallel worktrees are created from that tag.
