import { useState } from "react";
import type { FormEvent } from "react";
import type { CreateKnowledgeDocumentRequest, KnowledgeDocumentDto } from "../api/types";
import { formatDateTime } from "../utils/format";

interface KnowledgePanelProps {
  documents: KnowledgeDocumentDto[];
  error: string | null;
  isLoading: boolean;
  isSaving: boolean;
  onCreate: (request: CreateKnowledgeDocumentRequest) => Promise<boolean>;
  onRefresh: () => void;
}

export function KnowledgePanel({ documents, error, isLoading, isSaving, onCreate, onRefresh }: KnowledgePanelProps) {
  const [content, setContent] = useState("Customers may request a refund within 30 days when an order is missing, damaged, or incorrect.");
  const [tags, setTags] = useState("refund, policy");
  const [title, setTitle] = useState("Refund Policy");

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    const saved = await onCreate({
      title: title.trim(),
      content: content.trim(),
      tags: tags
        .split(",")
        .map((tag) => tag.trim())
        .filter(Boolean)
    });

    if (saved) {
      setTitle("");
      setContent("");
      setTags("");
    }
  }

  return (
    <section className="panel knowledge-panel" aria-labelledby="knowledge-title">
      <div className="panel-heading">
        <div>
          <p className="section-kicker">Step 5</p>
          <h2 id="knowledge-title">Knowledge</h2>
        </div>
        <button className="button button--secondary" type="button" onClick={onRefresh} disabled={isLoading}>
          {isLoading ? "Loading" : "Refresh"}
        </button>
      </div>

      <form className="stacked-form" onSubmit={handleSubmit}>
        <label>
          <span>Title</span>
          <input value={title} onChange={(event) => setTitle(event.target.value)} />
        </label>
        <label>
          <span>Content</span>
          <textarea rows={5} value={content} onChange={(event) => setContent(event.target.value)} />
        </label>
        <label>
          <span>Tags</span>
          <input value={tags} onChange={(event) => setTags(event.target.value)} placeholder="refund, policy" />
        </label>

        {error ? <p className="panel-error">{error}</p> : null}

        <button className="button" type="submit" disabled={isSaving || title.trim().length === 0 || content.trim().length === 0}>
          {isSaving ? "Saving" : "Add document"}
        </button>
      </form>

      <div className="document-list" aria-label="Knowledge documents">
        {documents.length === 0 ? (
          <p className="panel-empty">{isLoading ? "Loading knowledge documents" : "No knowledge documents yet."}</p>
        ) : (
          documents.map((document) => (
            <article className="document-item" key={document.id}>
              <div>
                <h3>{document.title}</h3>
                <p>{document.content}</p>
              </div>
              <div className="tag-row">
                {document.tags.map((tag) => (
                  <span className="tag" key={tag}>
                    {tag}
                  </span>
                ))}
              </div>
              <span className="muted-label">{formatDateTime(document.createdAt)}</span>
            </article>
          ))
        )}
      </div>
    </section>
  );
}
