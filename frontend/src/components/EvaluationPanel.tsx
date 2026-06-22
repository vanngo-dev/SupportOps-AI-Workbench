import type { RunEvaluationsResponse } from "../api/types";
import { formatDateTime, formatPercent } from "../utils/format";

interface EvaluationPanelProps {
  error: string | null;
  isRunning: boolean;
  onRun: () => void;
  result: RunEvaluationsResponse | null;
}

export function EvaluationPanel({ error, isRunning, onRun, result }: EvaluationPanelProps) {
  return (
    <section className="panel evaluation-panel" aria-labelledby="evaluation-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 10</p>
          <h2 id="evaluation-title">Evaluations</h2>
        </div>
        <button className="button" type="button" onClick={onRun} disabled={isRunning}>
          {isRunning ? "Running" : "Run evals"}
        </button>
      </div>

      {error ? <p className="panel-error">{error}</p> : null}

      {!result ? (
        <p className="panel-empty">Run local evaluation cases to check the workflow.</p>
      ) : (
        <div className="eval-output">
          <dl className="metric-strip metric-strip--three">
            <div>
              <dt>Passed</dt>
              <dd>{result.passed}</dd>
            </div>
            <div>
              <dt>Failed</dt>
              <dd>{result.failed}</dd>
            </div>
            <div>
              <dt>Run</dt>
              <dd>{result.runId}</dd>
            </div>
          </dl>

          <p className="muted-line">
            {formatDateTime(result.startedAt)} to {formatDateTime(result.completedAt)}
          </p>

          <div className="table-shell table-shell--compact">
            <table>
              <thead>
                <tr>
                  <th>Case</th>
                  <th>Score</th>
                  <th>Result</th>
                </tr>
              </thead>
              <tbody>
                {result.results.map((evaluation) => (
                  <tr key={evaluation.id}>
                    <td>
                      <span className="muted-label">{evaluation.caseId}</span>
                      <strong>{evaluation.name}</strong>
                      <p>{evaluation.notes}</p>
                    </td>
                    <td>{formatPercent(evaluation.score)}</td>
                    <td>
                      <span className={evaluation.passed ? "status-token status-token--passed" : "status-token status-token--failed"}>
                        {evaluation.passed ? "passed" : "failed"}
                      </span>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </section>
  );
}
