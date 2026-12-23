import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { NotificationResponse } from '../../shared/models/operations.models';
import { ApiMessageResponse } from '../../shared/models/ticket.models';

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Notifications`;

  private readonly itemsSignal = signal<NotificationResponse[]>([]);
  private readonly loadingSignal = signal(false);

  readonly notifications = this.itemsSignal.asReadonly();
  readonly loading = this.loadingSignal.asReadonly();
  readonly unreadCount = computed(() => this.itemsSignal().filter((n) => !n.isRead).length);

  load(): void {
    this.loadingSignal.set(true);
    this.http.get<NotificationResponse[]>(this.apiUrl).subscribe({
      next: (list) => {
        this.itemsSignal.set(list);
        this.loadingSignal.set(false);
      },
      error: () => {
        this.loadingSignal.set(false);
      },
    });
  }

  getMyNotifications(): Observable<NotificationResponse[]> {
    return this.http
      .get<NotificationResponse[]>(this.apiUrl)
      .pipe(tap((list) => this.itemsSignal.set(list)));
  }

  markAsRead(id: string): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.apiUrl}/${id}/read`, {}).pipe(
      tap(() => {
        this.itemsSignal.update((list) =>
          list.map((n) =>
            n.id === id ? { ...n, isRead: true, readAt: new Date().toISOString() } : n,
          ),
        );
      }),
    );
  }

  markAllAsRead(): Observable<ApiMessageResponse> {
    return this.http.patch<ApiMessageResponse>(`${this.apiUrl}/read-all`, {}).pipe(
      tap(() => {
        const now = new Date().toISOString();
        this.itemsSignal.update((list) =>
          list.map((n) => (n.isRead ? n : { ...n, isRead: true, readAt: now })),
        );
      }),
    );
  }

  prependIncoming(notification: NotificationResponse): void {
    this.itemsSignal.update((list) => {
      if (list.some((n) => n.id === notification.id)) return list;
      return [notification, ...list];
    });
  }

  clear(): void {
    this.itemsSignal.set([]);
  }
}
