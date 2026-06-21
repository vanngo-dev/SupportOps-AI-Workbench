# Architecture

SupportOps AI Workbench follows a contract-first layered architecture.

## Layers

- `SupportOpsAI.Api`: HTTP endpoints, validation surface, API composition.
- `SupportOpsAI.Contracts`: frozen DTOs shared by API, tests, and frontend contract mapping.
- `SupportOpsAI.Domain`: domain entities and domain-specific value rules.
- `SupportOpsAI.Application`: service interfaces and use-case orchestration.
- `SupportOpsAI.Infrastructure`: SQLite persistence, mock AI/RAG providers, redaction, and adapters.
- `frontend`: React TypeScript dashboard consuming the API through a typed client.

## Data Flow

1. The user imports tickets or creates knowledge documents through the frontend.
2. The API receives frozen contract DTOs.
3. Application services coordinate repositories, AI providers, RAG providers, redaction, and evaluation.
4. Infrastructure persists local state to SQLite and provides deterministic mock AI/RAG behavior.
5. Responses return through frozen contract DTOs.

## Provider Boundary

AI and RAG providers are abstractions. The mock provider is required first. External providers can be added later without changing API or DTO contracts.

## Persistence Boundary

SQLite persistence belongs to Infrastructure. API endpoints and frontend code must not depend on SQLite types, EF Core types, or local file details.
