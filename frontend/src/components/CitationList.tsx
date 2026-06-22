import type { CitationDto } from "../api/types";
import { formatPercent } from "../utils/format";

interface CitationListProps {
  citations: CitationDto[];
}

export function CitationList({ citations }: CitationListProps) {
  if (citations.length === 0) {
    return <p className="panel-empty">No citations returned for this draft.</p>;
  }

  return (
    <div className="citation-list" aria-label="Draft citations">
      {citations.map((citation) => (
        <article className="citation-item" key={`${citation.documentId}-${citation.title}`}>
          <div className="citation-heading">
            <strong>{citation.title}</strong>
            <span>{formatPercent(citation.relevanceScore)}</span>
          </div>
          <p>{citation.excerpt}</p>
        </article>
      ))}
    </div>
  );
}

