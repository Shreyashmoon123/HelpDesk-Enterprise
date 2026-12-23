import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OperationsService } from '../../core/services/operations.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { Pagination } from '../../shared/components/pagination/pagination.component';
import { AuditLogResponse } from '../../shared/models/operations.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-audit-logs',
  standalone: true,
  imports: [DatePipe, FormsModule, PageHeader, EmptyState, Pagination],
  templateUrl: './audit-logs.component.html',
  styleUrl: './audit-logs.component.scss',
})
export class AuditLogs implements OnInit {
  private readonly operations = inject(OperationsService);
  private readonly toastService = inject(ToastService);

  protected readonly loading = signal(true);
  protected readonly forbidden = signal(false);
  protected readonly logs = signal<AuditLogResponse[]>([]);
  protected readonly search = signal('');
  protected readonly page = signal(1);
  protected readonly pageSize = 15;

  protected action = '';
  protected entityName = '';
  protected fromDate = '';
  protected toDate = '';

  protected readonly filteredLogs = computed(() => {
    const q = this.search().trim().toLowerCase();
    if (!q) return this.logs();
    return this.logs().filter(
      (l) =>
        l.userName.toLowerCase().includes(q) ||
        l.action.toLowerCase().includes(q) ||
        l.entityName.toLowerCase().includes(q) ||
        (l.details ?? '').toLowerCase().includes(q),
    );
  });

  protected readonly pagedLogs = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filteredLogs().slice(start, start + this.pageSize);
  });

  ngOnInit(): void {
    this.loadLogs();
  }

  protected loadLogs(): void {
    this.loading.set(true);
    this.forbidden.set(false);
    this.page.set(1);

    this.operations
      .getAuditLogs({
        action: this.action || undefined,
        entityName: this.entityName || undefined,
        fromDate: this.fromDate || undefined,
        toDate: this.toDate || undefined,
      })
      .subscribe({
        next: (list) => {
          this.logs.set(list);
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

  protected clear(): void {
    this.action = '';
    this.entityName = '';
    this.fromDate = '';
    this.toDate = '';
    this.search.set('');
    this.loadLogs();
  }
}
