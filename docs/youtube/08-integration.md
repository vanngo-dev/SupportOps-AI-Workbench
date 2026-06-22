# 08 Integration

## Story

Integration happens after feature branches commit and stop. The integration agent merges in a fixed order and runs gates after each merge.

## Merge Order

1. `feature/storage-data`
2. `feature/ai-rag-provider`
3. `feature/security-pii`
4. `feature/backend-api`
5. `feature/eval-qa`
6. `feature/frontend-ui`
7. `feature/docs-release`

## Key Talking Points

- Integration is not feature development.
- Fix conflicts and compatibility only.
- Stop before contract changes.
- Run the final full gate before release.
