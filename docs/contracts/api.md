# API Contract

Status: frozen for `v0.1-contract-anchor`.

Base URL for local development:

```text
http://127.0.0.1:5000
```

All request and response bodies are JSON unless otherwise noted. All timestamps are ISO 8601 UTC strings. All IDs are strings.

## GET /health

Returns service health.

Response `200`:

```json
{
  "status": "ok",
  "service": "SupportOps AI Workbench",
  "version": "0.1.0"
}
```

## POST /tickets/import

Imports tickets from CSV content.

Request `ImportTicketsRequest`:

```json
{
  "sourceName": "sample_tickets.csv",
  "csvContent": "external_id,customer_name,email,subject,body,created_at\n..."
}
```

Response `200` `ImportTicketsResponse`:

```json
{
  "importedCount": 3,
  "skippedCount": 0,
  "tickets": [
    {
      "id": "ticket-1",
      "externalId": "TCK-1001",
      "customerName": "Avery Stone",
      "subject": "Wrong item received",
      "status": "open",
      "createdAt": "2026-06-01T09:15:00Z"
    }
  ]
}
```

## GET /tickets

Lists imported tickets.

Response `200`:

```json
[
  {
    "id": "ticket-1",
    "externalId": "TCK-1001",
    "customerName": "Avery Stone",
    "subject": "Wrong item received",
    "status": "open",
    "createdAt": "2026-06-01T09:15:00Z"
  }
]
```

## GET /tickets/{id}

Gets a ticket by ID.

Response `200` `TicketDto`:

```json
{
  "id": "ticket-1",
  "externalId": "TCK-1001",
  "customerName": "Avery Stone",
  "email": "avery@example.com",
  "subject": "Wrong item received",
  "body": "I ordered a black backpack but received a blue lunch bag. My order number is SO-1001.",
  "status": "open",
  "createdAt": "2026-06-01T09:15:00Z",
  "importedAt": "2026-06-20T12:00:00Z"
}
```

Response `404`: `ApiErrorEnvelope`.

## POST /knowledge

Creates a knowledge document.

Request `CreateKnowledgeDocumentRequest`:

```json
{
  "title": "Refund Policy",
  "content": "Customers may request a refund within 30 days...",
  "tags": ["refund", "policy"]
}
```

Response `201` `CreateKnowledgeDocumentResponse`:

```json
{
  "document": {
    "id": "knowledge-1",
    "title": "Refund Policy",
    "content": "Customers may request a refund within 30 days...",
    "tags": ["refund", "policy"],
    "createdAt": "2026-06-20T12:00:00Z"
  }
}
```

## GET /knowledge

Lists knowledge documents.

Response `200`:

```json
[
  {
    "id": "knowledge-1",
    "title": "Refund Policy",
    "content": "Customers may request a refund within 30 days...",
    "tags": ["refund", "policy"],
    "createdAt": "2026-06-20T12:00:00Z"
  }
]
```

## POST /tickets/{id}/triage

Runs triage for a ticket.

Response `200` `TriageResultDto`:

```json
{
  "ticketId": "ticket-1",
  "category": "order_issue",
  "priority": "normal",
  "summary": "Customer received the wrong item.",
  "missingInformation": ["order_number"],
  "confidence": 0.86,
  "createdAt": "2026-06-20T12:00:00Z"
}
```

Response `404`: `ApiErrorEnvelope`.

## POST /tickets/{id}/draft-reply

Drafts a customer reply for a ticket.

Response `200` `DraftReplyDto`:

```json
{
  "ticketId": "ticket-1",
  "body": "Thanks for reaching out. I am sorry you received the wrong item...",
  "citations": [
    {
      "documentId": "knowledge-1",
      "title": "Wrong Item Policy",
      "excerpt": "When a customer receives the wrong item...",
      "relevanceScore": 0.92
    }
  ],
  "createdAt": "2026-06-20T12:00:00Z"
}
```

Response `404`: `ApiErrorEnvelope`.

## POST /security/redact

Redacts sensitive data from supplied text.

Request `RedactionRequest`:

```json
{
  "text": "Email avery@example.com about order SO-1001."
}
```

Response `200` `RedactionResultDto`:

```json
{
  "redactedText": "Email [EMAIL] about order [ORDER_NUMBER].",
  "detectedTypes": ["email", "order_number"],
  "replacementCount": 2
}
```

## POST /evals/run

Runs local evaluation cases.

Response `200` `RunEvaluationsResponse`:

```json
{
  "runId": "eval-run-1",
  "startedAt": "2026-06-20T12:00:00Z",
  "completedAt": "2026-06-20T12:00:03Z",
  "passed": 5,
  "failed": 1,
  "results": [
    {
      "id": "result-1",
      "caseId": "eval-wrong-item-triage",
      "name": "Wrong item ticket triage",
      "passed": true,
      "score": 1.0,
      "notes": "Matched expected category and priority.",
      "createdAt": "2026-06-20T12:00:03Z"
    }
  ]
}
```

## Errors

All non-success responses use `ApiErrorEnvelope`:

```json
{
  "error": {
    "code": "VALIDATION_ERROR",
    "message": "The request was invalid.",
    "details": []
  }
}
```
