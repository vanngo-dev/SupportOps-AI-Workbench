# Data Model Contract

Status: frozen for `v0.1-contract-anchor`.

All IDs are strings. All timestamps are ISO 8601 UTC strings in API JSON. C# DTOs may use `DateTimeOffset`.

## Ticket

Represents a customer support ticket imported from local data.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| id | string | yes | Internal ID. |
| externalId | string | yes | Source ticket ID. |
| customerName | string | yes | Customer display name. |
| email | string | yes | Customer email address. |
| subject | string | yes | Ticket subject. |
| body | string | yes | Ticket body. |
| status | string | yes | Initial value: `open`. |
| createdAt | timestamp | yes | Source ticket creation time. |
| importedAt | timestamp | yes | Local import time. |

## KnowledgeDocument

Represents local knowledge used for retrieval and citations.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| id | string | yes | Internal ID. |
| title | string | yes | Human-readable title. |
| content | string | yes | Markdown or plain text content. |
| tags | string[] | no | Optional classification tags. |
| createdAt | timestamp | yes | Local creation time. |

## TriageResult

Represents ticket classification output.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| ticketId | string | yes | Ticket being triaged. |
| category | string | yes | Example values: `order_issue`, `refund`, `shipping`, `general`. |
| priority | string | yes | Example values: `low`, `normal`, `high`, `urgent`. |
| summary | string | yes | Concise internal summary. |
| missingInformation | string[] | no | Missing fields such as `order_number`. |
| confidence | number | yes | 0.0 to 1.0. |
| createdAt | timestamp | yes | Local generation time. |

## DraftReply

Represents a generated customer reply.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| ticketId | string | yes | Ticket being answered. |
| body | string | yes | Draft reply text. |
| citations | Citation[] | no | Knowledge citations used by the reply. |
| createdAt | timestamp | yes | Local generation time. |

## Citation

Represents one cited knowledge source.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| documentId | string | yes | Knowledge document ID. |
| title | string | yes | Knowledge document title. |
| excerpt | string | yes | Short supporting excerpt. |
| relevanceScore | number | yes | 0.0 to 1.0. |

## EvaluationResult

Represents one evaluation case result.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| id | string | yes | Result ID. |
| caseId | string | yes | Evaluation case ID. |
| name | string | yes | Evaluation case display name. |
| passed | boolean | yes | Pass/fail result. |
| score | number | yes | 0.0 to 1.0. |
| notes | string | yes | Human-readable reason. |
| createdAt | timestamp | yes | Local evaluation time. |

## RedactionResult

Represents text after local PII redaction.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| redactedText | string | yes | Text after replacement tokens are applied. |
| detectedTypes | string[] | yes | Values include `email`, `phone`, `order_number`. |
| replacementCount | number | yes | Number of replacements applied. |

## ApiErrorResponse

Represents a single error object.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| code | string | yes | Stable error code. |
| message | string | yes | Human-readable message. |
| details | string[] | yes | Empty array when no details exist. |

## ApiErrorEnvelope

Top-level error response.

| Field | Type | Required | Notes |
| --- | --- | --- | --- |
| error | ApiErrorResponse | yes | Error payload. |
