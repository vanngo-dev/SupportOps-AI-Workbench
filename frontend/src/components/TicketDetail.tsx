import type { TicketDto } from "../api/types";
import { formatDateTime } from "../utils/format";

interface TicketDetailProps {
  error: string | null;
  isLoading: boolean;
  ticket: TicketDto | null;
}

export function TicketDetail({ error, isLoading, ticket }: TicketDetailProps) {
  return (
    <section className="panel ticket-detail-panel" aria-labelledby="ticket-detail-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 4</p>
          <h2 id="ticket-detail-title">Ticket detail</h2>
        </div>
        {ticket ? <span className="count-pill">{ticket.externalId}</span> : null}
      </div>

      {error ? <p className="panel-error">{error}</p> : null}

      {!ticket ? (
        <p className="panel-empty">{isLoading ? "Loading ticket detail" : "Select a ticket to inspect the customer issue."}</p>
      ) : (
        <div className="ticket-detail">
          <div className="ticket-title-row">
            <div>
              <span className="muted-label">{ticket.customerName}</span>
              <h3>{ticket.subject}</h3>
            </div>
            <span className="status-token">{ticket.status}</span>
          </div>

          <dl className="compact-list compact-list--grid">
            <div>
              <dt>Email</dt>
              <dd>{ticket.email}</dd>
            </div>
            <div>
              <dt>Created</dt>
              <dd>{formatDateTime(ticket.createdAt)}</dd>
            </div>
            <div>
              <dt>Imported</dt>
              <dd>{formatDateTime(ticket.importedAt)}</dd>
            </div>
          </dl>

          <div className="body-block">
            <span>Customer message</span>
            <p>{ticket.body}</p>
          </div>
        </div>
      )}
    </section>
  );
}
