import { useState } from "react";
import type { FormEvent } from "react";
import type { ImportTicketsRequest, ImportTicketsResponse } from "../api/types";

const sampleCsv = [
  "external_id,customer_name,email,subject,body,created_at",
  "TCK-1001,Avery Stone,avery@example.com,Wrong item received,I ordered a black backpack but received a blue lunch bag. My order number is SO-1001.,2026-06-01T09:15:00Z",
  "TCK-1002,Jordan Lee,jordan@example.com,Refund status,Can you confirm whether my refund for SO-1002 has been processed?,2026-06-02T10:30:00Z"
].join("\n");

interface TicketImportProps {
  error: string | null;
  isImporting: boolean;
  onImport: (request: ImportTicketsRequest) => Promise<boolean>;
  result: ImportTicketsResponse | null;
}

export function TicketImport({ error, isImporting, onImport, result }: TicketImportProps) {
  const [csvContent, setCsvContent] = useState(sampleCsv);
  const [sourceName, setSourceName] = useState("sample_tickets.csv");

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const saved = await onImport({
      sourceName: sourceName.trim() || "tickets.csv",
      csvContent
    });

    if (saved) {
      setSourceName(sourceName.trim() || "tickets.csv");
    }
  }

  return (
    <section className="panel" aria-labelledby="ticket-import-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 2</p>
          <h2 id="ticket-import-title">Import tickets</h2>
        </div>
        {result ? <span className="count-pill">{result.importedCount} imported</span> : null}
      </div>

      <form className="stacked-form" onSubmit={handleSubmit}>
        <label>
          <span>Source</span>
          <input value={sourceName} onChange={(event) => setSourceName(event.target.value)} />
        </label>

        <label>
          <span>CSV content</span>
          <textarea rows={7} value={csvContent} onChange={(event) => setCsvContent(event.target.value)} />
        </label>

        {error ? <p className="panel-error">{error}</p> : null}

        <div className="button-row">
          <button className="button" type="submit" disabled={isImporting || csvContent.trim().length === 0}>
            {isImporting ? "Importing" : "Import CSV"}
          </button>
        </div>
      </form>

      {result ? (
        <dl className="metric-strip" aria-label="Import result">
          <div>
            <dt>Imported</dt>
            <dd>{result.importedCount}</dd>
          </div>
          <div>
            <dt>Skipped</dt>
            <dd>{result.skippedCount}</dd>
          </div>
        </dl>
      ) : null}
    </section>
  );
}
