# 07 Security PII Redaction

## Story

The workbench includes explicit PII redaction so support workflows can inspect customer text safely.

## Demo Beats

- Show `IPiiRedactor`.
- Show expected replacement tokens.
- Run redaction tests.
- Explain prompt-injection-looking input as a safety regression case.

## Key Talking Points

- Redaction is local and regex-based for v0.1.
- Replacement tokens are stable: `[EMAIL]`, `[PHONE]`, `[ORDER_NUMBER]`.
- Security tests belong in their own gate.
