import { TicketPriority, TicketStatus } from './enums';

export interface TicketResponse {
  id: string;
  ticketNumber: string;
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdByUserId: string;
  assignedToUserId: string | null;
  departmentId: string;
  teamId: string | null;
  categoryId: string | null;
  categoryName: string | null;
  createdAt: string;
  slaPolicyId: string | null;
  slaResponseTimeMinutes: number | null;
  slaResolutionTimeMinutes: number | null;
  responseDeadline: string | null;
  resolutionDeadline: string | null;
  firstResponseAt: string | null;
  resolvedAt: string | null;
  isResponseBreached: boolean | null;
  isResolutionBreached: boolean | null;
  responseMinutesRemaining: number | null;
  resolutionMinutesRemaining: number | null;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: TicketPriority;
  createdByUserId: string;
  departmentId: string;
  categoryId?: string | null;
  teamId?: string | null;
}

export interface UpdateTicketStatusRequest {
  status: TicketStatus;
  changedByUserId: string;
}

export interface AssignTicketRequest {
  assignedToUserId: string;
  changedByUserId: string;
}

export interface UpdateTicketPriorityRequest {
  priority: TicketPriority;
  changedByUserId: string;
}

export interface TicketHistoryResponse {
  id: string;
  action: string;
  oldValue: string | null;
  newValue: string | null;
  changedByUserId: string;
  createdAt: string;
}

export interface TicketCommentResponse {
  id: string;
  ticketId: string;
  userId: string;
  authorName: string;
  content: string;
  isInternal: boolean;
  createdAt: string;
}

export interface AddTicketCommentRequest {
  content: string;
  isInternal: boolean;
}

export interface TicketAttachmentResponse {
  id: string;
  ticketId: string;
  uploadedByUserId: string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  createdAt: string;
}

export interface ApiMessageResponse {
  message: string;
}
