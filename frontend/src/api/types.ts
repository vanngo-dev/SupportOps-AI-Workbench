export interface HealthResponse {
  status: string;
  service: string;
  version: string;
}

export interface TicketDto {
  id: string;
  externalId: string;
  customerName: string;
  email: string;
  subject: string;
  body: string;
  status: string;
  createdAt: string;
  importedAt: string;
}

export interface TicketSummaryDto {
  id: string;
  externalId: string;
  customerName: string;
  subject: string;
  status: string;
  createdAt: string;
}

export interface ImportTicketsRequest {
  sourceName: string;
  csvContent: string;
}

export interface ImportTicketsResponse {
  importedCount: number;
  skippedCount: number;
  tickets: TicketSummaryDto[];
}

export interface KnowledgeDocumentDto {
  id: string;
  title: string;
  content: string;
  tags: string[];
  createdAt: string;
}

export interface CreateKnowledgeDocumentRequest {
  title: string;
  content: string;
  tags: string[];
}

export interface CreateKnowledgeDocumentResponse {
  document: KnowledgeDocumentDto;
}

export interface TriageResultDto {
  ticketId: string;
  category: string;
  priority: string;
  summary: string;
  missingInformation: string[];
  confidence: number;
  createdAt: string;
}

export interface DraftReplyDto {
  ticketId: string;
  body: string;
  citations: CitationDto[];
  createdAt: string;
}

export interface CitationDto {
  documentId: string;
  title: string;
  excerpt: string;
  relevanceScore: number;
}

export interface EvaluationResultDto {
  id: string;
  caseId: string;
  name: string;
  passed: boolean;
  score: number;
  notes: string;
  createdAt: string;
}

export interface RunEvaluationsResponse {
  runId: string;
  startedAt: string;
  completedAt: string;
  passed: number;
  failed: number;
  results: EvaluationResultDto[];
}

export interface RedactionRequest {
  text: string;
}

export interface RedactionResultDto {
  redactedText: string;
  detectedTypes: string[];
  replacementCount: number;
}

export interface ApiErrorResponse {
  code: string;
  message: string;
  details: string[];
}

export interface ApiErrorEnvelope {
  error: ApiErrorResponse;
}
