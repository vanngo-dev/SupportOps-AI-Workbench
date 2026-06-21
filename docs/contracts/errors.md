# Error Contract

Status: frozen for `v0.1-contract-anchor`.

All non-success API responses use this shape:

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "The request was invalid.",
    "details": []
  }
}
```

## Error Codes

| Code | HTTP Status | Meaning |
| --- | --- | --- |
| VALIDATION_ERROR | 400 | Request body, route value, or query value is invalid. |
| NOT_FOUND | 404 | Requested ticket, knowledge document, or evaluation item was not found. |
| IMPORT_FAILED | 400 | Ticket import failed after request validation. |
| AI_PROVIDER_ERROR | 502 | AI provider failed or returned unusable output. |
| RAG_PROVIDER_ERROR | 502 | Retrieval provider failed or returned unusable output. |
| SECURITY_ERROR | 400 | Redaction or safety operation failed. |
| INTERNAL_ERROR | 500 | Unexpected application error. |

## Rules

- `details` is always present and defaults to an empty array.
- `message` is safe to show in the frontend.
- Implementation details, stack traces, file paths, and secrets must never appear in error responses.
- Validation failures should use `VALIDATION_ERROR`.
- Missing route resources should use `NOT_FOUND`.
