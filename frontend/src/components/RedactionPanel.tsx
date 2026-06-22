import { useState } from "react";
import type { FormEvent } from "react";
import type { RedactionResultDto, TicketDto } from "../api/types";

interface RedactionPanelProps {
  error: string | null;
  isRunning: boolean;
  onRedact: (text: string) => Promise<void>;
  result: RedactionResultDto | null;
  ticket: TicketDto | null;
}

export function RedactionPanel({ error, isRunning, onRedact, result, ticket }: RedactionPanelProps) {
  const [text, setText] = useState("");

  function useTicketBody() {
    if (ticket) {
      setText(`${ticket.subject}\n\n${ticket.body}`);
    }
  }

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    await onRedact(text);
  }

  return (
    <section className="panel" aria-labelledby="redaction-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 9</p>
          <h2 id="redaction-title">Redaction</h2>
        </div>
        <button className="button button--secondary" type="button" onClick={useTicketBody} disabled={!ticket}>
          Use ticket
        </button>
      </div>

      <form className="stacked-form" onSubmit={handleSubmit}>
        <label>
          <span>Text</span>
          <textarea rows={5} value={text} onChange={(event) => setText(event.target.value)} />
        </label>

        {error ? <p className="panel-error">{error}</p> : null}

        <button className="button" type="submit" disabled={isRunning || text.trim().length === 0}>
          {isRunning ? "Redacting" : "Redact"}
        </button>
      </form>

      {result ? (
        <div className="redaction-result">
          <dl className="metric-strip">
            <div>
              <dt>Replacements</dt>
              <dd>{result.replacementCount}</dd>
            </div>
            <div>
              <dt>Types</dt>
              <dd>{result.detectedTypes.length}</dd>
            </div>
          </dl>
          <div className="body-block">
            <span>Redacted text</span>
            <p>{result.redactedText}</p>
          </div>
          <div className="tag-row">
            {result.detectedTypes.map((type) => (
              <span className="tag tag--danger" key={type}>
                {type}
              </span>
            ))}
          </div>
        </div>
      ) : null}
    </section>
  );
}
