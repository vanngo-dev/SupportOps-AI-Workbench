import type { DraftReplyDto, TicketDto } from "../api/types";
import { formatDateTime } from "../utils/format";
import { CitationList } from "./CitationList";

interface DraftReplyPanelProps {
  draft: DraftReplyDto | null;
  error: string | null;
  isDrafting: boolean;
  onDraft: () => void;
  ticket: TicketDto | null;
}

export function DraftReplyPanel({ draft, error, isDrafting, onDraft, ticket }: DraftReplyPanelProps) {
  return (
    <section className="panel draft-panel" aria-labelledby="draft-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 7</p>
          <h2 id="draft-title">Draft reply</h2>
        </div>
        <button className="button" type="button" onClick={onDraft} disabled={!ticket || isDrafting}>
          {isDrafting ? "Drafting" : "Draft reply"}
        </button>
      </div>

      {error ? <p className="panel-error">{error}</p> : null}

      {!draft ? (
        <p className="panel-empty">{ticket ? "Generate a citation-aware reply for the selected ticket." : "Select a ticket before drafting."}</p>
      ) : (
        <div className="draft-output">
          <div className="body-block">
            <span>Reply body</span>
            <p>{draft.body}</p>
          </div>

          <div className="subsection-heading">
            <strong>Step 8 citations</strong>
            <span>{formatDateTime(draft.createdAt)}</span>
          </div>
          <CitationList citations={draft.citations} />
        </div>
      )}
    </section>
  );
}
