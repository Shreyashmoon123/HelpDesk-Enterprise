import { TicketPriority, TicketStatus } from './enums';

export interface DashboardSummaryResponse {
  totalTickets: number;
  openTickets: number;
  assignedTickets: number;
  inProgressTickets: number;
  onHoldTickets: number;
  resolvedTickets: number;
  closedTickets: number;
  reopenedTickets: number;
}

export interface TicketStatusStatisticsResponse {
  status: string;
  count: number;
}

export interface TicketPriorityStatisticsResponse {
  priority: string;
  count: number;
}

export interface AgentTicketStatisticsResponse {
  agentId: string;
  agentName: string;
  assignedTicketCount: number;
  inProgressTicketCount: number;
  resolvedTicketCount: number;
}

export interface MonthlyTicketTrendResponse {
  month: string;
  year: number;
  ticketCount: number;
}

export interface RecentTicketResponse {
  id: string;
  ticketNumber: string;
  title: string;
  status: string;
  priority: string;
  createdBy: string;
  assignedTo: string | null;
  department: string;
  createdAt: string;
}

export interface NotificationResponse {
  id: string;
  title: string;
  message: string;
  type: string;
  isRead: boolean;
  readAt: string | null;
  createdAt: string;
}

export interface SlaPolicyResponse {
  id: string;
  name: string;
  description: string | null;
  priority: TicketPriority;
  responseTimeMinutes: number;
  resolutionTimeMinutes: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateSlaPolicyRequest {
  name: string;
  description?: string | null;
  priority: TicketPriority;
  responseTimeMinutes: number;
  resolutionTimeMinutes: number;
}

export interface UpdateSlaPolicyRequest {
  name: string;
  description?: string | null;
  priority: TicketPriority;
  responseTimeMinutes: number;
  resolutionTimeMinutes: number;
  isActive: boolean;
}

export interface KnowledgeArticleResponse {
  id: string;
  title: string;
  summary: string;
  content: string;
  category: string;
  tags: string | null;
  authorId: string;
  authorName: string;
  isPublished: boolean;
  publishedAt: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateKnowledgeArticleRequest {
  title: string;
  summary: string;
  content: string;
  category: string;
  tags?: string | null;
}

export interface UpdateKnowledgeArticleRequest {
  title: string;
  summary: string;
  content: string;
  category: string;
  tags?: string | null;
}

export interface TicketReportFilterRequest {
  fromDate?: string;
  toDate?: string;
  status?: TicketStatus | '';
  priority?: TicketPriority | '';
  departmentId?: string;
}

export interface TicketReportRowResponse {
  id: string;
  ticketNumber: string;
  title: string;
  status: string;
  priority: string;
  departmentName: string;
  createdByName: string;
  assignedToName: string | null;
  createdAt: string;
}

export interface AuditLogFilterRequest {
  userId?: string;
  action?: string;
  entityName?: string;
  fromDate?: string;
  toDate?: string;
}

export interface AuditLogResponse {
  id: string;
  userId: string | null;
  userName: string;
  action: string;
  entityName: string;
  entityId: string | null;
  details: string | null;
  ipAddress: string | null;
  createdAt: string;
}

export interface SystemSettingResponse {
  id: string;
  key: string;
  value: string;
  description: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface UpdateSystemSettingRequest {
  value: string;
  description: string;
}
