import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormBuilder, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { catchError, forkJoin, of } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { OrganizationService } from '../../../core/services/organization.service';
import { TicketService } from '../../../core/services/ticket.service';
import { ToastService } from '../../../core/services/toast.service';
import { EmptyState } from '../../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../../shared/components/page-header/page-header.component';
import { Pagination } from '../../../shared/components/pagination/pagination.component';
import { StatusBadge } from '../../../shared/components/status-badge/status-badge.component';
import {
  TICKET_PRIORITY_LABELS,
  TICKET_STATUS_LABELS,
  TicketPriority,
  TicketStatus,
} from '../../../shared/models/enums';
import {
  DepartmentResponse,
  TeamResponse,
  TicketCategoryResponse,
  UserResponse,
} from '../../../shared/models/organization.models';
import { TicketResponse } from '../../../shared/models/ticket.models';
import { extractErrorMessage } from '../../../shared/utils/error.util';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    DatePipe,
    FormsModule,
    ReactiveFormsModule,
    RouterLink,
    PageHeader,
    StatusBadge,
    EmptyState,
    Pagination,
  ],
  templateUrl: './ticket-list.component.html',
  styleUrl: './ticket-list.component.scss',
})
export class TicketList implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly ticketService = inject(TicketService);
  private readonly orgService = inject(OrganizationService);
  private readonly authService = inject(AuthService);
  private readonly toastService = inject(ToastService);

  protected readonly statuses = Object.entries(TICKET_STATUS_LABELS).map(([k, label]) => ({
    value: Number(k) as TicketStatus,
    label,
  }));

  protected readonly priorities = Object.entries(TICKET_PRIORITY_LABELS).map(([k, label]) => ({
    value: Number(k) as TicketPriority,
    label,
  }));

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly createOpen = signal(false);

  protected readonly tickets = signal<TicketResponse[]>([]);
  protected readonly departments = signal<DepartmentResponse[]>([]);
  protected readonly users = signal<UserResponse[]>([]);
  protected readonly categories = signal<TicketCategoryResponse[]>([]);
  protected readonly teams = signal<TeamResponse[]>([]);

  protected readonly search = signal('');
  protected readonly statusFilter = signal('');
  protected readonly priorityFilter = signal('');
  protected readonly slaFilter = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 10;

  protected readonly filteredTickets = computed(() => {
    const q = this.search().trim().toLowerCase();
    const st = this.statusFilter();
    const pr = this.priorityFilter();
    const sla = this.slaFilter();

    return this.tickets().filter((t) => {
      if (q) {
        const match =
          t.title.toLowerCase().includes(q) ||
          t.ticketNumber.toLowerCase().includes(q) ||
          t.description.toLowerCase().includes(q);
        if (!match) return false;
      }
      if (st && String(t.status) !== st) return false;
      if (pr && String(t.priority) !== pr) return false;
      if (sla === 'breached' && !(t.isResponseBreached || t.isResolutionBreached)) return false;
      if (sla === 'ok' && (t.isResponseBreached || t.isResolutionBreached)) return false;
      return true;
    });
  });

  protected readonly pagedTickets = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filteredTickets().slice(start, start + this.pageSize);
  });

  protected readonly createForm = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    description: ['', [Validators.required, Validators.maxLength(5000)]],
    departmentId: ['', [Validators.required]],
    priority: [TicketPriority.Medium as TicketPriority, [Validators.required]],
    categoryId: [''],
    teamId: [''],
  });

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      const q = params.get('search');
      if (q !== null) {
        this.search.set(q);
        this.page.set(1);
      }
    });
    this.loadAll();
  }

  protected loadAll(): void {
    this.loading.set(true);
    forkJoin({
      tickets: this.ticketService.getAll().pipe(catchError(() => of([]))),
      departments: this.orgService.getDepartments().pipe(catchError(() => of([]))),
      users: this.orgService.getUsers().pipe(catchError(() => of([]))),
      categories: this.orgService.getCategories().pipe(catchError(() => of([]))),
      teams: this.orgService.getTeams().pipe(catchError(() => of([]))),
    }).subscribe(({ tickets, departments, users, categories, teams }) => {
      this.tickets.set(tickets);
      this.departments.set(departments);
      this.users.set(users);
      this.categories.set(categories.filter((c) => c.isActive));
      this.teams.set(teams.filter((t) => t.isActive));
      this.loading.set(false);
    });
  }

  protected resetFilters(): void {
    this.search.set('');
    this.statusFilter.set('');
    this.priorityFilter.set('');
    this.slaFilter.set('');
    this.page.set(1);
  }

  protected openCreate(): void {
    this.createForm.reset({
      title: '',
      description: '',
      departmentId: this.departments()[0]?.id ?? '',
      priority: TicketPriority.Medium,
      categoryId: '',
      teamId: '',
    });
    this.createOpen.set(true);
  }

  protected closeCreate(): void {
    this.createOpen.set(false);
  }

  protected submitCreate(): void {
    if (this.createForm.invalid) {
      this.createForm.markAllAsTouched();
      return;
    }
    const raw = this.createForm.getRawValue();
    this.saving.set(true);
    this.ticketService
      .create({
        title: raw.title.trim(),
        description: raw.description.trim(),
        priority: Number(raw.priority) as TicketPriority,
        createdByUserId: this.authService.currentUserId(),
        departmentId: raw.departmentId,
        categoryId: raw.categoryId || null,
        teamId: raw.teamId || null,
      })
      .subscribe({
        next: (created) => {
          this.saving.set(false);
          this.createOpen.set(false);
          this.tickets.update((list) => [created, ...list]);
          this.toastService.success(`Ticket ${created.ticketNumber} created.`);
        },
        error: (err) => {
          this.saving.set(false);
          this.toastService.error(extractErrorMessage(err, 'Failed to create ticket.'));
        },
      });
  }

  protected departmentName(id: string): string {
    return this.departments().find((d) => d.id === id)?.name ?? '—';
  }

  protected userName(id: string | null): string {
    if (!id) return 'Unassigned';
    const user = this.users().find((u) => u.id === id);
    return user ? `${user.firstName} ${user.lastName}` : 'Assigned';
  }
}
