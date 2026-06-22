import type { HealthResponse } from "../api/types";

export type HealthState = "checking" | "ok" | "offline";

interface HealthPanelProps {
  apiBaseUrl: string;
  error: string | null;
  health: HealthResponse | null;
  isRefreshing: boolean;
  onRefresh: () => void;
  state: HealthState;
}

export function HealthPanel({ apiBaseUrl, error, health, isRefreshing, onRefresh, state }: HealthPanelProps) {
  const label = state === "checking" ? "Checking" : state === "ok" ? "Online" : "Offline";

  return (
    <section className="panel health-panel" aria-labelledby="health-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 1</p>
          <h2 id="health-title">API connection</h2>
        </div>
        <span className={`status-pill status-pill--${state}`} aria-live="polite">
          <span className="status-dot" aria-hidden="true" />
          {label}
        </span>
      </div>

      <dl className="compact-list">
        <div>
          <dt>Base URL</dt>
          <dd>{apiBaseUrl}</dd>
        </div>
        <div>
          <dt>Service</dt>
          <dd>{health?.service ?? "SupportOps AI Workbench"}</dd>
        </div>
        <div>
          <dt>Version</dt>
          <dd>{health?.version ?? "0.1.0"}</dd>
        </div>
      </dl>

      {error ? <p className="panel-error">{error}</p> : null}

      <button className="button button--secondary" type="button" onClick={onRefresh} disabled={isRefreshing}>
        {isRefreshing ? "Checking" : "Refresh"}
      </button>
    </section>
  );
}
