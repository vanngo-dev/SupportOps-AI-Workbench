import type { TicketSummaryDto } from "../api/types";
import { formatDateTime } from "../utils/format";

interface TicketListProps {
  error: string | null;
  isLoading: boolean;
  onRefresh: () => void;
  onSelect: (id: string) => void;
  selectedTicketId: string | null;
  tickets: TicketSummaryDto[];
}

function statusClassName(status: string): string {
  return `status-token status-token--${status.toLowerCase().replace(/[^a-z0-9]+/g, "-")}`;
}

export function TicketList({ error, isLoading, onRefresh, onSelect, selectedTicketId, tickets }: TicketListProps) {
  return (
    <section className="panel ticket-list-panel" aria-labelledby="ticket-list-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 3</p>
          <h2 id="ticket-list-title">Ticket queue</h2>
        </div>
        <button className="button button--secondary" type="button" onClick={onRefresh} disabled={isLoading}>
          {isLoading ? "Loading" : "Refresh"}
        </button>
      </div>

      {error ? <p className="panel-error">{error}</p> : null}

      <div className="table-shell">
        <table>
          <thead>
            <tr>
              <th>Ticket</th>
              <th>Customer</th>
              <th>Status</th>
              <th>Created</th>
            </tr>
          </thead>
          <tbody>
            {tickets.length === 0 ? (
              <tr>
                <td colSpan={4} className="empty-cell">
                  {isLoading ? "Loading tickets" : "No tickets imported"}
                </td>
              </tr>
            ) : (
              tickets.map((ticket) => (
                <tr key={ticket.id} className={ticket.id === selectedTicketId ? "is-selected" : undefined}>
                  <td>
                    <button className="table-link" type="button" onClick={() => onSelect(ticket.id)}>
                      <span>{ticket.externalId}</span>
                      <strong>{ticket.subject}</strong>
                    </button>
                  </td>
                  <td>{ticket.customerName}</td>
                  <td>
                    <span className={statusClassName(ticket.status)}>{ticket.status}</span>
                  </td>
                  <td>{formatDateTime(ticket.createdAt)}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
