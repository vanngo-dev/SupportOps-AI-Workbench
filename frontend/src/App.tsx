import { useEffect, useState } from "react";
import { supportOpsApiBaseUrl, supportOpsClient } from "./api/supportOpsClient";
import type {
  CreateKnowledgeDocumentRequest,
  DraftReplyDto,
  HealthResponse,
  ImportTicketsRequest,
  ImportTicketsResponse,
  KnowledgeDocumentDto,
  RedactionResultDto,
  RunEvaluationsResponse,
  TicketDto,
  TicketSummaryDto,
  TriageResultDto
} from "./api/types";
import { DraftReplyPanel } from "./components/DraftReplyPanel";
import { EvaluationPanel } from "./components/EvaluationPanel";
import { HealthPanel } from "./components/HealthPanel";
import type { HealthState } from "./components/HealthPanel";
import { KnowledgePanel } from "./components/KnowledgePanel";
import { RedactionPanel } from "./components/RedactionPanel";
import { TicketDetail } from "./components/TicketDetail";
import { TicketImport } from "./components/TicketImport";
import { TicketList } from "./components/TicketList";
import { TriagePanel } from "./components/TriagePanel";

function getErrorMessage(error: unknown): string {
  return error instanceof Error ? error.message : "The SupportOps workflow hit an unexpected error.";
}

function App() {
  const [draftError, setDraftError] = useState<string | null>(null);
  const [draftReply, setDraftReply] = useState<DraftReplyDto | null>(null);
  const [evaluationError, setEvaluationError] = useState<string | null>(null);
  const [evaluationResult, setEvaluationResult] = useState<RunEvaluationsResponse | null>(null);
  const [health, setHealth] = useState<HealthResponse | null>(null);
  const [healthError, setHealthError] = useState<string | null>(null);
  const [healthState, setHealthState] = useState<HealthState>("checking");
  const [importError, setImportError] = useState<string | null>(null);
  const [importResult, setImportResult] = useState<ImportTicketsResponse | null>(null);
  const [isDrafting, setIsDrafting] = useState(false);
  const [isEvaluating, setIsEvaluating] = useState(false);
  const [isImporting, setIsImporting] = useState(false);
  const [isKnowledgeLoading, setIsKnowledgeLoading] = useState(false);
  const [isKnowledgeSaving, setIsKnowledgeSaving] = useState(false);
  const [isRedacting, setIsRedacting] = useState(false);
  const [isRefreshingHealth, setIsRefreshingHealth] = useState(false);
  const [isTicketDetailLoading, setIsTicketDetailLoading] = useState(false);
  const [isTicketsLoading, setIsTicketsLoading] = useState(false);
  const [isTriageRunning, setIsTriageRunning] = useState(false);
  const [knowledgeDocuments, setKnowledgeDocuments] = useState<KnowledgeDocumentDto[]>([]);
  const [knowledgeError, setKnowledgeError] = useState<string | null>(null);
  const [redactionError, setRedactionError] = useState<string | null>(null);
  const [redactionResult, setRedactionResult] = useState<RedactionResultDto | null>(null);
  const [selectedTicket, setSelectedTicket] = useState<TicketDto | null>(null);
  const [selectedTicketId, setSelectedTicketId] = useState<string | null>(null);
  const [ticketDetailError, setTicketDetailError] = useState<string | null>(null);
  const [tickets, setTickets] = useState<TicketSummaryDto[]>([]);
  const [ticketsError, setTicketsError] = useState<string | null>(null);
  const [triageError, setTriageError] = useState<string | null>(null);
  const [triageResult, setTriageResult] = useState<TriageResultDto | null>(null);

  useEffect(() => {
    refreshHealth();
    void loadTickets();
    void loadKnowledgeDocuments();
  }, []);

  useEffect(() => {
    let isCurrent = true;

    setDraftReply(null);
    setDraftError(null);
    setTriageResult(null);
    setTriageError(null);

    if (!selectedTicketId) {
      setSelectedTicket(null);
      setTicketDetailError(null);
      setIsTicketDetailLoading(false);
      return () => {
        isCurrent = false;
      };
    }

    setIsTicketDetailLoading(true);
    setTicketDetailError(null);

    supportOpsClient
      .getTicket(selectedTicketId)
      .then((ticket) => {
        if (isCurrent) {
          setSelectedTicket(ticket);
        }
      })
      .catch((error) => {
        if (isCurrent) {
          setSelectedTicket(null);
          setTicketDetailError(getErrorMessage(error));
        }
      })
      .finally(() => {
        if (isCurrent) {
          setIsTicketDetailLoading(false);
        }
      });

    return () => {
      isCurrent = false;
    };
  }, [selectedTicketId]);

  function refreshHealth() {
    setIsRefreshingHealth(true);
    setHealthError(null);
    setHealthState("checking");

    supportOpsClient
      .getHealth()
      .then((response) => {
        setHealth(response);
        setHealthState("ok");
      })
      .catch((error) => {
        setHealthState("offline");
        setHealthError(getErrorMessage(error));
      })
      .finally(() => {
        setIsRefreshingHealth(false);
      });
  }

  async function loadTickets(): Promise<TicketSummaryDto[]> {
    setIsTicketsLoading(true);
    setTicketsError(null);

    try {
      const nextTickets = await supportOpsClient.listTickets();
      setTickets(nextTickets);
      setSelectedTicketId((currentId) => {
        if (nextTickets.length === 0) {
          return null;
        }

        if (currentId && nextTickets.some((ticket) => ticket.id === currentId)) {
          return currentId;
        }

        return nextTickets[0].id;
      });
      return nextTickets;
    } catch (error) {
      setTicketsError(getErrorMessage(error));
      return [];
    } finally {
      setIsTicketsLoading(false);
    }
  }

  async function loadKnowledgeDocuments() {
    setIsKnowledgeLoading(true);
    setKnowledgeError(null);

    try {
      setKnowledgeDocuments(await supportOpsClient.listKnowledgeDocuments());
    } catch (error) {
      setKnowledgeError(getErrorMessage(error));
    } finally {
      setIsKnowledgeLoading(false);
    }
  }

  async function handleImportTickets(request: ImportTicketsRequest): Promise<boolean> {
    setIsImporting(true);
    setImportError(null);

    try {
      const response = await supportOpsClient.importTickets(request);
      setImportResult(response);

      const nextTickets = await loadTickets();
      setSelectedTicketId(response.tickets[0]?.id ?? nextTickets[0]?.id ?? null);
      return true;
    } catch (error) {
      setImportError(getErrorMessage(error));
      return false;
    } finally {
      setIsImporting(false);
    }
  }

  async function handleCreateKnowledgeDocument(request: CreateKnowledgeDocumentRequest): Promise<boolean> {
    setIsKnowledgeSaving(true);
    setKnowledgeError(null);

    try {
      const response = await supportOpsClient.createKnowledgeDocument(request);
      setKnowledgeDocuments((currentDocuments) => [
        response.document,
        ...currentDocuments.filter((document) => document.id !== response.document.id)
      ]);
      return true;
    } catch (error) {
      setKnowledgeError(getErrorMessage(error));
      return false;
    } finally {
      setIsKnowledgeSaving(false);
    }
  }

  async function handleRunTriage() {
    if (!selectedTicket) {
      return;
    }

    setIsTriageRunning(true);
    setTriageError(null);

    try {
      setTriageResult(await supportOpsClient.triageTicket(selectedTicket.id));
    } catch (error) {
      setTriageError(getErrorMessage(error));
    } finally {
      setIsTriageRunning(false);
    }
  }

  async function handleDraftReply() {
    if (!selectedTicket) {
      return;
    }

    setIsDrafting(true);
    setDraftError(null);

    try {
      setDraftReply(await supportOpsClient.draftReply(selectedTicket.id));
    } catch (error) {
      setDraftError(getErrorMessage(error));
    } finally {
      setIsDrafting(false);
    }
  }

  async function handleRedact(text: string) {
    setIsRedacting(true);
    setRedactionError(null);

    try {
      setRedactionResult(await supportOpsClient.redact({ text }));
    } catch (error) {
      setRedactionError(getErrorMessage(error));
    } finally {
      setIsRedacting(false);
    }
  }

  async function handleRunEvaluations() {
    setIsEvaluating(true);
    setEvaluationError(null);

    try {
      setEvaluationResult(await supportOpsClient.runEvaluations());
    } catch (error) {
      setEvaluationError(getErrorMessage(error));
    } finally {
      setIsEvaluating(false);
    }
  }

  const openTicketCount = tickets.filter((ticket) => ticket.status.toLowerCase() === "open").length;
  const selectedTicketLabel = selectedTicket?.externalId ?? "None";

  return (
    <main className="app-shell">
      <header className="workbench-header" aria-labelledby="page-title">
        <div className="title-block">
          <p className="eyebrow">Support operations console</p>
          <h1 id="page-title">SupportOps AI Workbench</h1>
        </div>
        <HealthPanel
          apiBaseUrl={supportOpsApiBaseUrl}
          error={healthError}
          health={health}
          isRefreshing={isRefreshingHealth}
          onRefresh={refreshHealth}
          state={healthState}
        />
      </header>

      <section className="ops-summary" aria-label="Workbench summary">
        <div>
          <span>Total tickets</span>
          <strong>{tickets.length}</strong>
        </div>
        <div>
          <span>Open tickets</span>
          <strong>{openTicketCount}</strong>
        </div>
        <div>
          <span>Knowledge docs</span>
          <strong>{knowledgeDocuments.length}</strong>
        </div>
        <div>
          <span>Selected</span>
          <strong>{selectedTicketLabel}</strong>
        </div>
      </section>

      <section className="workflow-grid" aria-label="Support operations workflow">
        <div className="workflow-column workflow-column--queue">
          <TicketImport error={importError} isImporting={isImporting} onImport={handleImportTickets} result={importResult} />
          <TicketList
            error={ticketsError}
            isLoading={isTicketsLoading}
            onRefresh={() => {
              void loadTickets();
            }}
            onSelect={setSelectedTicketId}
            selectedTicketId={selectedTicketId}
            tickets={tickets}
          />
        </div>

        <div className="workflow-column workflow-column--analysis">
          <TicketDetail error={ticketDetailError} isLoading={isTicketDetailLoading} ticket={selectedTicket} />
          <TriagePanel
            error={triageError}
            isRunning={isTriageRunning}
            onRun={handleRunTriage}
            result={triageResult}
            ticket={selectedTicket}
          />
          <DraftReplyPanel
            draft={draftReply}
            error={draftError}
            isDrafting={isDrafting}
            onDraft={handleDraftReply}
            ticket={selectedTicket}
          />
        </div>

        <div className="workflow-column workflow-column--support">
          <KnowledgePanel
            documents={knowledgeDocuments}
            error={knowledgeError}
            isLoading={isKnowledgeLoading}
            isSaving={isKnowledgeSaving}
            onCreate={handleCreateKnowledgeDocument}
            onRefresh={() => {
              void loadKnowledgeDocuments();
            }}
          />
          <RedactionPanel
            error={redactionError}
            isRunning={isRedacting}
            onRedact={handleRedact}
            result={redactionResult}
            ticket={selectedTicket}
          />
          <EvaluationPanel error={evaluationError} isRunning={isEvaluating} onRun={handleRunEvaluations} result={evaluationResult} />
        </div>
      </section>
    </main>
  );
}

export default App;
