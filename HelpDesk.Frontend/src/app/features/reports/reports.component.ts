import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, forkJoin, of } from 'rxjs';
import { OperationsService } from '../../core/services/operations.service';
import { OrganizationService } from '../../core/services/organization.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { Pagination } from '../../shared/components/pagination/pagination.component';
import { StatusBadge } from '../../shared/components/status-badge/status-badge.component';
import {
  TICKET_PRIORITY_LABELS,
  TICKET_STATUS_LABELS,
  TicketPriority,
  TicketStatus,
} from '../../shared/models/enums';
import { DepartmentResponse } from '../../shared/models/organization.models';
import {
  TicketReportFilterRequest,
  TicketReportRowResponse,
} from '../../shared/models/operations.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [DatePipe, FormsModule, RouterLink, PageHeader, StatusBadge, EmptyState, Pagination],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.scss',
})
export class Reports implements OnInit {
  private readonly operations = inject(OperationsService);
  private readonly orgService = inject(OrganizationService);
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
  protected readonly exporting = signal(false);
  protected readonly forbidden = signal(false);
  protected readonly departments = signal<DepartmentResponse[]>([]);
  protected readonly rows = signal<TicketReportRowResponse[]>([]);
  protected readonly page = signal(1);
  protected readonly pageSize = 15;

  protected fromDate = '';
  protected toDate = '';
  protected status = '';
  protected priority = '';
  protected departmentId = '';

  protected readonly pagedRows = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.rows().slice(start, start + this.pageSize);
  });

  ngOnInit(): void {
    forkJoin({
      departments: this.orgService.getDepartments().pipe(catchError(() => of([]))),
    }).subscribe(({ departments }) => {
      this.departments.set(departments);
      this.loadReport();
    });
  }

  protected loadReport(): void {
    this.loading.set(true);
    this.forbidden.set(false);
    this.page.set(1);

    this.operations.getTicketReport(this.currentFilter()).subscribe({
      next: (data) => {
        this.rows.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.loading.set(false);
        if (isForbiddenError(err)) {
          this.forbidden.set(true);
        } else {
          this.toastService.error(extractErrorMessage(err));
        }
      },
    });
  }

  protected exportCsv(): void {
    this.exporting.set(true);
    this.operations.exportTicketReportCsv(this.currentFilter()).subscribe({
      next: (blob) => {
        this.exporting.set(false);
        const url = window.URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `TicketReport_${new Date().toISOString().slice(0, 10)}.csv`;
        link.click();
        window.URL.revokeObjectURL(url);
        this.toastService.success('CSV report downloaded.');
      },
      error: (err) => {
        this.exporting.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected clear(): void {
    this.fromDate = '';
    this.toDate = '';
    this.status = '';
    this.priority = '';
    this.departmentId = '';
    this.loadReport();
  }

  private currentFilter(): TicketReportFilterRequest {
    return {
      fromDate: this.fromDate || undefined,
      toDate: this.toDate || undefined,
      status: this.status ? (Number(this.status) as TicketStatus) : undefined,
      priority: this.priority ? (Number(this.priority) as TicketPriority) : undefined,
      departmentId: this.departmentId || undefined,
    };
  }
}
