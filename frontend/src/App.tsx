import { useEffect, useState } from "react";
import { supportOpsClient } from "./api/supportOpsClient";
import type { HealthResponse } from "./api/types";

function App() {
  const [health, setHealth] = useState<HealthResponse | null>(null);
  const [healthState, setHealthState] = useState<"checking" | "ok" | "offline">("checking");

  useEffect(() => {
    let isMounted = true;

    supportOpsClient
      .getHealth()
      .then((response) => {
        if (isMounted) {
          setHealth(response);
          setHealthState("ok");
        }
      })
      .catch(() => {
        if (isMounted) {
          setHealthState("offline");
        }
      });

    return () => {
      isMounted = false;
    };
  }, []);

  return (
    <main className="app-shell">
      <section className="workbench-header" aria-labelledby="page-title">
        <div>
          <p className="eyebrow">Local-first support operations</p>
          <h1 id="page-title">SupportOps AI Workbench</h1>
        </div>
        <div className={`health-pill health-pill--${healthState}`}>
          <span className="health-dot" aria-hidden="true" />
          <span>{healthState === "checking" ? "Checking API" : healthState === "ok" ? "API online" : "API offline"}</span>
        </div>
      </section>

      <section className="panel-grid" aria-label="Workbench anchor panels">
        <article className="panel">
          <h2>Tickets</h2>
          <dl>
            <div>
              <dt>Import</dt>
              <dd>CSV contract ready</dd>
            </div>
            <div>
              <dt>List</dt>
              <dd>Typed client ready</dd>
            </div>
          </dl>
        </article>

        <article className="panel">
          <h2>Knowledge</h2>
          <dl>
            <div>
              <dt>Documents</dt>
              <dd>Markdown-ready contract</dd>
            </div>
            <div>
              <dt>Citations</dt>
              <dd>DTOs frozen</dd>
            </div>
          </dl>
        </article>

        <article className="panel">
          <h2>AI workflow</h2>
          <dl>
            <div>
              <dt>Triage</dt>
              <dd>Mock provider first</dd>
            </div>
            <div>
              <dt>Drafting</dt>
              <dd>Citation-aware shape</dd>
            </div>
          </dl>
        </article>

        <article className="panel">
          <h2>Safety and QA</h2>
          <dl>
            <div>
              <dt>Redaction</dt>
              <dd>PII contract ready</dd>
            </div>
            <div>
              <dt>Evals</dt>
              <dd>Gate scripts ready</dd>
            </div>
          </dl>
        </article>
      </section>

      <section className="status-band" aria-label="API status detail">
        <span>Service</span>
        <strong>{health?.service ?? "SupportOps AI Workbench"}</strong>
        <span>Version</span>
        <strong>{health?.version ?? "0.1.0"}</strong>
      </section>
    </main>
  );
}

export default App;
