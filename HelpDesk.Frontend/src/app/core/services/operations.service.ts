import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AgentTicketStatisticsResponse,
  AuditLogFilterRequest,
  AuditLogResponse,
  CreateKnowledgeArticleRequest,
  CreateSlaPolicyRequest,
  DashboardSummaryResponse,
  KnowledgeArticleResponse,
  MonthlyTicketTrendResponse,
  RecentTicketResponse,
  SlaPolicyResponse,
  SystemSettingResponse,
  TicketPriorityStatisticsResponse,
  TicketReportFilterRequest,
  TicketReportRowResponse,
  TicketStatusStatisticsResponse,
  UpdateKnowledgeArticleRequest,
  UpdateSlaPolicyRequest,
  UpdateSystemSettingRequest,
} from '../../shared/models/operations.models';
import { ApiMessageResponse } from '../../shared/models/ticket.models';

@Injectable({ providedIn: 'root' })
export class OperationsService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  // Dashboard
  getDashboardSummary(): Observable<DashboardSummaryResponse> {
    return this.http.get<DashboardSummaryResponse>(`${this.base}/Dashboard/summary`);
  }

  getTicketsByStatus(): Observable<TicketStatusStatisticsResponse[]> {
    return this.http.get<TicketStatusStatisticsResponse[]>(
      `${this.base}/Dashboard/tickets-by-status`,
    );
  }

  getTicketsByPriority(): Observable<TicketPriorityStatisticsResponse[]> {
    return this.http.get<TicketPriorityStatisticsResponse[]>(
      `${this.base}/Dashboard/tickets-by-priority`,
    );
  }

  getAgentStatistics(): Observable<AgentTicketStatisticsResponse[]> {
    return this.http.get<AgentTicketStatisticsResponse[]>(
      `${this.base}/Dashboard/agent-statistics`,
    );
  }

  getMonthlyTrends(months = 6): Observable<MonthlyTicketTrendResponse[]> {
    return this.http.get<MonthlyTicketTrendResponse[]>(
      `${this.base}/Dashboard/monthly-trends`,
      { params: new HttpParams().set('months', months) },
    );
  }

  getRecentTickets(count = 10): Observable<RecentTicketResponse[]> {
    return this.http.get<RecentTicketResponse[]>(`${this.base}/Dashboard/recent-tickets`, {
      params: new HttpParams().set('count', count),
    });
  }

  // SLA Policies
  getSlaPolicies(): Observable<SlaPolicyResponse[]> {
    return this.http.get<SlaPolicyResponse[]>(`${this.base}/SlaPolicies`);
  }

  createSlaPolicy(request: CreateSlaPolicyRequest): Observable<SlaPolicyResponse> {
    return this.http.post<SlaPolicyResponse>(`${this.base}/SlaPolicies`, request);
  }

  updateSlaPolicy(id: string, request: UpdateSlaPolicyRequest): Observable<SlaPolicyResponse> {
    return this.http.put<SlaPolicyResponse>(`${this.base}/SlaPolicies/${id}`, request);
  }

  deactivateSlaPolicy(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/SlaPolicies/${id}`);
  }

  // Knowledge Base
  getPublishedArticles(search?: string, category?: string): Observable<KnowledgeArticleResponse[]> {
    let params = new HttpParams();
    if (search?.trim()) params = params.set('search', search.trim());
    if (category?.trim()) params = params.set('category', category.trim());
    return this.http.get<KnowledgeArticleResponse[]>(`${this.base}/KnowledgeBase`, { params });
  }

  getMyArticles(): Observable<KnowledgeArticleResponse[]> {
    return this.http.get<KnowledgeArticleResponse[]>(`${this.base}/KnowledgeBase/my-articles`);
  }

  getArticleById(id: string): Observable<KnowledgeArticleResponse> {
    return this.http.get<KnowledgeArticleResponse>(`${this.base}/KnowledgeBase/${id}`);
  }

  createArticle(request: CreateKnowledgeArticleRequest): Observable<KnowledgeArticleResponse> {
    return this.http.post<KnowledgeArticleResponse>(`${this.base}/KnowledgeBase`, request);
  }

  updateArticle(
    id: string,
    request: UpdateKnowledgeArticleRequest,
  ): Observable<KnowledgeArticleResponse> {
    return this.http.put<KnowledgeArticleResponse>(`${this.base}/KnowledgeBase/${id}`, request);
  }

  publishArticle(id: string): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.base}/KnowledgeBase/${id}/publish`, {});
  }

  deleteArticle(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/KnowledgeBase/${id}`);
  }

  // Reports
  getTicketReport(filter: TicketReportFilterRequest): Observable<TicketReportRowResponse[]> {
    return this.http.get<TicketReportRowResponse[]>(`${this.base}/Reports/tickets`, {
      params: this.buildReportParams(filter),
    });
  }

  exportTicketReportCsv(filter: TicketReportFilterRequest): Observable<Blob> {
    return this.http.get(`${this.base}/Reports/tickets/export`, {
      params: this.buildReportParams(filter),
      responseType: 'blob',
    });
  }

  // Audit Logs
  getAuditLogs(filter: AuditLogFilterRequest): Observable<AuditLogResponse[]> {
    let params = new HttpParams();
    if (filter.userId?.trim()) params = params.set('userId', filter.userId.trim());
    if (filter.action?.trim()) params = params.set('action', filter.action.trim());
    if (filter.entityName?.trim()) params = params.set('entityName', filter.entityName.trim());
    if (filter.fromDate) params = params.set('fromDate', filter.fromDate);
    if (filter.toDate) params = params.set('toDate', filter.toDate);
    return this.http.get<AuditLogResponse[]>(`${this.base}/AuditLogs`, { params });
  }

  // System Settings
  getSettings(): Observable<SystemSettingResponse[]> {
    return this.http.get<SystemSettingResponse[]>(`${this.base}/SystemSettings`);
  }

  saveSetting(key: string, request: UpdateSystemSettingRequest): Observable<SystemSettingResponse> {
    return this.http.put<SystemSettingResponse>(
      `${this.base}/SystemSettings/${encodeURIComponent(key)}`,
      request,
    );
  }

  private buildReportParams(filter: TicketReportFilterRequest): HttpParams {
    let params = new HttpParams();
    if (filter.fromDate) params = params.set('fromDate', filter.fromDate);
    if (filter.toDate) params = params.set('toDate', filter.toDate);
    if (filter.status) params = params.set('status', String(filter.status));
    if (filter.priority) params = params.set('priority', String(filter.priority));
    if (filter.departmentId) params = params.set('departmentId', filter.departmentId);
    return params;
  }
}
