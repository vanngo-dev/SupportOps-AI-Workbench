# True Parallel Workflow

The implementation flow is contract-first, parallel second, integration third.

## Phase 00: Initialize

Create project structure, sample data, README, and workflow documentation.

## Phase 01: Freeze Contracts

Create frozen API, data-model, interface, error, and configuration contracts in `docs/contracts/`.

## Phase 01.5: Anchor Skeleton

Create a compileable backend and frontend skeleton. Add stable project files, DTOs, application interfaces, scripts, and agent prompts. Run backend and frontend gates.

## Anchor Tag

After gates pass, create:

```powershell
git tag v0.1-contract-anchor
```

## Parallel Worktrees

Run:

```powershell
.\scripts\setup_worktrees.ps1
```

Each worktree starts from `v0.1-contract-anchor` and owns one feature branch.

## Integration

Merge feature branches into `integration/v0.1` in the documented order. Run backend tests after each merge. Run the frontend build after frontend changes. Do not add new features during integration.
