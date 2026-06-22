import type {
  ApiErrorEnvelope,
  CreateKnowledgeDocumentRequest,
  CreateKnowledgeDocumentResponse,
  DraftReplyDto,
  HealthResponse,
  ImportTicketsRequest,
  ImportTicketsResponse,
  KnowledgeDocumentDto,
  RedactionRequest,
  RedactionResultDto,
  RunEvaluationsResponse,
  TicketDto,
  TicketSummaryDto,
  TriageResultDto
} from "./types";

export const supportOpsApiBaseUrl = import.meta.env.VITE_SUPPORTOPS_API_BASE_URL ?? "http://127.0.0.1:5000";

async function readErrorMessage(response: Response): Promise<string> {
  const fallback = `SupportOps API request failed: ${response.status}`;

  if (!response.headers.get("content-type")?.includes("application/json")) {
    return fallback;
  }

  try {
    const payload = (await response.json()) as Partial<ApiErrorEnvelope>;
    return payload.error?.message ?? fallback;
  } catch {
    return fallback;
  }
}

async function requestJson<T>(path: string, init?: RequestInit): Promise<T> {
  const response = await fetch(`${supportOpsApiBaseUrl}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...init?.headers
    }
  });

  if (!response.ok) {
    throw new Error(await readErrorMessage(response));
  }

  return response.json() as Promise<T>;
}

function postJson<TResponse, TRequest>(path: string, body?: TRequest): Promise<TResponse> {
  return requestJson<TResponse>(path, {
    method: "POST",
    body: body === undefined ? undefined : JSON.stringify(body)
  });
}

export const supportOpsClient = {
  getHealth: () => requestJson<HealthResponse>("/health"),
  importTickets: (request: ImportTicketsRequest) => postJson<ImportTicketsResponse, ImportTicketsRequest>("/tickets/import", request),
  listTickets: () => requestJson<TicketSummaryDto[]>("/tickets"),
  getTicket: (id: string) => requestJson<TicketDto>(`/tickets/${encodeURIComponent(id)}`),
  createKnowledgeDocument: (request: CreateKnowledgeDocumentRequest) =>
    postJson<CreateKnowledgeDocumentResponse, CreateKnowledgeDocumentRequest>("/knowledge", request),
  listKnowledgeDocuments: () => requestJson<KnowledgeDocumentDto[]>("/knowledge"),
  triageTicket: (id: string) => postJson<TriageResultDto, undefined>(`/tickets/${encodeURIComponent(id)}/triage`),
  draftReply: (id: string) => postJson<DraftReplyDto, undefined>(`/tickets/${encodeURIComponent(id)}/draft-reply`),
  redact: (request: RedactionRequest) => postJson<RedactionResultDto, RedactionRequest>("/security/redact", request),
  runEvaluations: () => postJson<RunEvaluationsResponse, undefined>("/evals/run")
};
