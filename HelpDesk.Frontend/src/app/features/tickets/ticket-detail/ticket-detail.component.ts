import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, of } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationService } from '../../../core/services/organization.service';
import { TicketService } from '../../../core/services/ticket.service';
import { ToastService } from '../../../core/services/toast.service';
import { EmptyState } from '../../../shared/components/empty-state/empty-state.component';
import { StatusBadge } from '../../../shared/components/status-badge/status-badge.component';
import {
  TICKET_PRIORITY_LABELS,
  TICKET_STATUS_LABELS,
  TICKET_STATUS_TRANSITIONS,
  TicketPriority,
  TicketStatus,
} from '../../../shared/models/enums';
import { DepartmentResponse, UserResponse } from '../../../shared/models/organization.models';
import {
  TicketAttachmentResponse,
  TicketCommentResponse,
  TicketHistoryResponse,
  TicketResponse,
} from '../../../shared/models/ticket.models';
import { FileSizePipe } from '../../../shared/pipes/file-size.pipe';
import { RelativeTimePipe } from '../../../shared/pipes/relative-time.pipe';
import { extractErrorMessage } from '../../../shared/utils/error.util';

@Component({
  selector: 'app-ticket-detail',
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, StatusBadge, EmptyState, FileSizePipe, RelativeTimePipe],
  templateUrl: './ticket-detail.component.html',
  styleUrl: './ticket-detail.component.scss',
})
export class TicketDetail implements OnInit {
  private readonly ticketService = inject(TicketService);
  private readonly orgService = inject(OrganizationService);
  private readonly authService = inject(AuthService);
  private readonly toastService = inject(ToastService);

  readonly id = input.required<string>();

  protected readonly priorities = Object.entries(TICKET_PRIORITY_LABELS).map(([k, label]) => ({
    value: Number(k) as TicketPriority,
    label,
  }));

  protected readonly loading = signal(true);
  protected readonly activeTab = signal<'comments' | 'attachments' | 'history'>('comments');
  protected readonly ticket = signal<TicketResponse | null>(null);
  protected readonly comments = signal<TicketCommentResponse[]>([]);
  protected readonly attachments = signal<TicketAttachmentResponse[]>([]);
  protected readonly history = signal<TicketHistoryResponse[]>([]);
  protected readonly users = signal<UserResponse[]>([]);
  protected readonly departments = signal<DepartmentResponse[]>([]);

  protected nextStatus: TicketStatus | null = null;
  protected nextAssigneeId = '';
  protected nextPriority: TicketPriority = TicketPriority.Medium;

  protected commentContent = '';
  protected commentInternal = false;
  protected readonly submittingComment = signal(false);
  protected readonly selectedFile = signal<File | null>(null);
  protected readonly uploading = signal(false);
  protected readonly updatingStatus = signal(false);
  protected readonly assigning = signal(false);
  protected readonly updatingPriority = signal(false);

  protected readonly allowedStatuses = computed(() => {
    const t = this.ticket();
    if (!t) return [];
    return (TICKET_STATUS_TRANSITIONS[t.status] ?? []).map((value) => ({
      value,
      label: TICKET_STATUS_LABELS[value],
    }));
  });

  ngOnInit(): void {
    this.loadTicket();
  }

  protected loadTicket(): void {
    this.loading.set(true);
    const ticketId = this.id();

    forkJoin({
      ticket: this.ticketService.getById(ticketId).pipe(catchError(() => of(null))),
      comments: this.ticketService.getComments(ticketId).pipe(catchError(() => of([]))),
      attachments: this.ticketService.getAttachments(ticketId).pipe(catchError(() => of([]))),
      history: this.ticketService.getHistory(ticketId).pipe(catchError(() => of([]))),
      users: this.orgService.getUsers().pipe(catchError(() => of([]))),
      departments: this.orgService.getDepartments().pipe(catchError(() => of([]))),
    }).subscribe(({ ticket, comments, attachments, history, users, departments }) => {
      this.ticket.set(ticket);
      this.comments.set(comments);
      this.attachments.set(attachments);
      this.history.set(history);
      this.users.set(users);
      this.departments.set(departments);

      if (ticket) {
        this.nextPriority = ticket.priority;
        this.nextAssigneeId = ticket.assignedToUserId ?? '';
        this.nextStatus = null;
      }
      this.loading.set(false);
    });
  }

  protected changeStatus(): void {
    const t = this.ticket();
    if (!t || !this.nextStatus) return;

    this.updatingStatus.set(true);
    this.ticketService
      .updateStatus(t.id, {
        status: this.nextStatus,
        changedByUserId: this.authService.currentUserId(),
      })
      .subscribe({
        next: (res) => {
          this.updatingStatus.set(false);
          this.toastService.success(res.message);
          this.loadTicket();
        },
        error: (err) => {
          this.updatingStatus.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected assignTicket(): void {
    const t = this.ticket();
    if (!t || !this.nextAssigneeId) return;

    this.assigning.set(true);
    this.ticketService
      .assign(t.id, {
        assignedToUserId: this.nextAssigneeId,
        changedByUserId: this.authService.currentUserId(),
      })
      .subscribe({
        next: (res) => {
          this.assigning.set(false);
          this.toastService.success(res.message);
          this.loadTicket();
        },
        error: (err) => {
          this.assigning.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected changePriority(): void {
    const t = this.ticket();
    if (!t) return;

    this.updatingPriority.set(true);
    this.ticketService
      .updatePriority(t.id, {
        priority: this.nextPriority,
        changedByUserId: this.authService.currentUserId(),
      })
      .subscribe({
        next: (res) => {
          this.updatingPriority.set(false);
          this.toastService.success(res.message);
          this.loadTicket();
        },
        error: (err) => {
          this.updatingPriority.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected submitComment(): void {
    const t = this.ticket();
    const content = this.commentContent.trim();
    if (!t || !content) return;

    this.submittingComment.set(true);
    this.ticketService
      .addComment(t.id, this.authService.currentUserId(), {
        content,
        isInternal: this.commentInternal,
      })
      .subscribe({
        next: (created) => {
          this.submittingComment.set(false);
          const withAuthor: TicketCommentResponse = {
            ...created,
            authorName: created.authorName || this.authService.currentUserName(),
          };
          this.comments.update((list) => [...list, withAuthor]);
          this.commentContent = '';
          this.commentInternal = false;
          this.toastService.success('Comment posted.');
        },
        error: (err) => {
          this.submittingComment.set(false);
          this.toastService.error(extractErrorMessage(err));
        },
      });
  }

  protected onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.selectedFile.set(file);
  }

  protected uploadFile(): void {
    const t = this.ticket();
    const file = this.selectedFile();
    if (!t || !file) return;

    this.uploading.set(true);
    this.ticketService.uploadAttachment(t.id, this.authService.currentUserId(), file).subscribe({
      next: (att) => {
        this.uploading.set(false);
        this.attachments.update((list) => [att, ...list]);
        this.selectedFile.set(null);
        this.toastService.success(`Uploaded ${att.fileName}.`);
      },
      error: (err) => {
        this.uploading.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected departmentName(id: string): string {
    return this.departments().find((d) => d.id === id)?.name ?? '—';
  }

  protected userName(id: string | null): string {
    if (!id) return 'Unassigned';
    const user = this.users().find((u) => u.id === id);
    return user ? `${user.firstName} ${user.lastName}` : id.slice(0, 8);
  }

  protected initials(name: string): string {
    return name
      .split(/\s+/)
      .slice(0, 2)
      .map((p) => p[0]?.toUpperCase() ?? '')
      .join('');
  }

  protected formatAction(action: string): string {
    return action.replace(/([A-Z])/g, ' $1').trim();
  }

  protected formatMinutes(minutes: number): string {
    const abs = Math.abs(Math.round(minutes));
    const hrs = Math.floor(abs / 60);
    const mins = abs % 60;
    const label = hrs > 0 ? `${hrs}h ${mins}m` : `${mins}m`;
    return minutes < 0 ? `Overdue by ${label}` : `${label} remaining`;
  }
}
