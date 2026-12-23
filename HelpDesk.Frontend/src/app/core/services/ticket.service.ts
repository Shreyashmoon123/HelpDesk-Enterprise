import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AddTicketCommentRequest,
  ApiMessageResponse,
  AssignTicketRequest,
  CreateTicketRequest,
  TicketAttachmentResponse,
  TicketCommentResponse,
  TicketHistoryResponse,
  TicketResponse,
  UpdateTicketPriorityRequest,
  UpdateTicketStatusRequest,
} from '../../shared/models/ticket.models';

@Injectable({ providedIn: 'root' })
export class TicketService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Tickets`;

  getAll(): Observable<TicketResponse[]> {
    return this.http.get<TicketResponse[]>(this.apiUrl);
  }

  getById(id: string): Observable<TicketResponse> {
    return this.http.get<TicketResponse>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateTicketRequest): Observable<TicketResponse> {
    return this.http.post<TicketResponse>(this.apiUrl, request);
  }

  updateStatus(id: string, request: UpdateTicketStatusRequest): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.apiUrl}/${id}/status`, request);
  }

  assign(id: string, request: AssignTicketRequest): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.apiUrl}/${id}/assignment`, request);
  }

  updatePriority(id: string, request: UpdateTicketPriorityRequest): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.apiUrl}/${id}/priority`, request);
  }

  getHistory(id: string): Observable<TicketHistoryResponse[]> {
    return this.http.get<TicketHistoryResponse[]>(`${this.apiUrl}/${id}/history`);
  }

  getComments(ticketId: string): Observable<TicketCommentResponse[]> {
    return this.http.get<TicketCommentResponse[]>(`${this.apiUrl}/${ticketId}/comments`);
  }

  addComment(
    ticketId: string,
    userId: string,
    request: AddTicketCommentRequest,
  ): Observable<TicketCommentResponse> {
    const params = new HttpParams().set('userId', userId);
    return this.http.post<TicketCommentResponse>(`${this.apiUrl}/${ticketId}/comments`, request, {
      params,
    });
  }

  getAttachments(ticketId: string): Observable<TicketAttachmentResponse[]> {
    return this.http.get<TicketAttachmentResponse[]>(`${this.apiUrl}/${ticketId}/attachments`);
  }

  uploadAttachment(
    ticketId: string,
    userId: string,
    file: File,
  ): Observable<TicketAttachmentResponse> {
    const params = new HttpParams().set('userId', userId);
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<TicketAttachmentResponse>(
      `${this.apiUrl}/${ticketId}/attachments`,
      formData,
      { params },
    );
  }
}
