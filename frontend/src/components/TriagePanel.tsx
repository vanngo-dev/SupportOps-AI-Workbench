import type { TicketDto, TriageResultDto } from "../api/types";
import { formatDateTime, formatPercent } from "../utils/format";

interface TriagePanelProps {
  error: string | null;
  isRunning: boolean;
  onRun: () => void;
  result: TriageResultDto | null;
  ticket: TicketDto | null;
}

export function TriagePanel({ error, isRunning, onRun, result, ticket }: TriagePanelProps) {
  return (
    <section className="panel" aria-labelledby="triage-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 6</p>
          <h2 id="triage-title">Triage</h2>
        </div>
        <button className="button" type="button" onClick={onRun} disabled={!ticket || isRunning}>
          {isRunning ? "Running" : "Run triage"}
        </button>
      </div>

      {error ? <p className="panel-error">{error}</p> : null}

      {!result ? (
        <p className="panel-empty">{ticket ? "Run triage to classify the selected ticket." : "Select a ticket before triage."}</p>
      ) : (
        <div className="analysis-block">
          <div className="result-grid">
            <div>
              <span>Category</span>
              <strong>{result.category}</strong>
            </div>
            <div>
              <span>Priority</span>
              <strong>{result.priority}</strong>
            </div>
            <div>
              <span>Confidence</span>
              <strong>{formatPercent(result.confidence)}</strong>
            </div>
            <div>
              <span>Created</span>
              <strong>{formatDateTime(result.createdAt)}</strong>
            </div>
          </div>

          <div className="confidence-meter" aria-label={`Confidence ${formatPercent(result.confidence)}`}>
            <span style={{ width: `${Math.max(0, Math.min(result.confidence, 1)) * 100}%` }} />
          </div>

          <div className="body-block">
            <span>Summary</span>
            <p>{result.summary}</p>
          </div>

          <div className="tag-row">
            {result.missingInformation.length === 0 ? (
              <span className="tag tag--ok">No missing information</span>
            ) : (
              result.missingInformation.map((item) => (
                <span className="tag tag--warn" key={item}>
                  {item}
                </span>
              ))
            )}
          </div>
        </div>
      )}
    </section>
  );
}
