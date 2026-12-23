import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { NotificationService } from '../../core/services/notification.service';
import { SignalRService } from '../../core/services/signalr.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { RelativeTimePipe } from '../../shared/pipes/relative-time.pipe';
import { extractErrorMessage } from '../../shared/utils/error.util';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [DatePipe, PageHeader, EmptyState, RelativeTimePipe],
  templateUrl: './notifications.component.html',
  styleUrl: './notifications.component.scss',
})
export class Notifications implements OnInit {
  protected readonly notificationService = inject(NotificationService);
  protected readonly signalR = inject(SignalRService);
  private readonly toastService = inject(ToastService);

  protected readonly filter = signal<'all' | 'unread'>('all');

  protected readonly visibleNotifications = computed(() => {
    const list = this.notificationService.notifications();
    return this.filter() === 'unread' ? list.filter((n) => !n.isRead) : list;
  });

  ngOnInit(): void {
    this.refresh();
  }

  protected refresh(): void {
    this.notificationService.load();
  }

  protected markRead(id: string): void {
    this.notificationService.markAsRead(id).subscribe({
      error: (err) => this.toastService.error(extractErrorMessage(err)),
    });
  }

  protected markAllRead(): void {
    this.notificationService.markAllAsRead().subscribe({
      next: () => this.toastService.success('All notifications marked as read.'),
      error: (err) => this.toastService.error(extractErrorMessage(err)),
    });
  }

  protected iconName(type: string): string {
    if (type.includes('Assigned')) return 'bi-person-check';
    if (type.includes('Status')) return 'bi-arrow-repeat';
    if (type.includes('Comment')) return 'bi-chat-left-text';
    return 'bi-bell';
  }

  protected iconClass(type: string): string {
    if (type.includes('Assigned')) return 'bg-soft-indigo';
    if (type.includes('Status')) return 'bg-soft-amber';
    if (type.includes('Comment')) return 'bg-soft-green';
    return 'bg-soft-blue';
  }
}
