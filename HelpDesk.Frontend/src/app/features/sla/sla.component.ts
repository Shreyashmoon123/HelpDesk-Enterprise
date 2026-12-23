import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { OperationsService } from '../../core/services/operations.service';
import { ToastService } from '../../core/services/toast.service';
import { ConfirmModal } from '../../shared/components/confirm-modal/confirm-modal.component';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { StatusBadge } from '../../shared/components/status-badge/status-badge.component';
import { TICKET_PRIORITY_LABELS, TicketPriority } from '../../shared/models/enums';
import { SlaPolicyResponse } from '../../shared/models/operations.models';
import { extractErrorMessage, isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-sla',
  standalone: true,
  imports: [DatePipe, ReactiveFormsModule, PageHeader, StatusBadge, EmptyState, ConfirmModal],
  templateUrl: './sla.component.html',
  styleUrl: './sla.component.scss',
})
export class Sla implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly operations = inject(OperationsService);
  private readonly toastService = inject(ToastService);

  protected readonly priorities = Object.entries(TICKET_PRIORITY_LABELS).map(([k, label]) => ({
    value: Number(k) as TicketPriority,
    label,
  }));

  protected readonly loading = signal(true);
  protected readonly forbidden = signal(false);
  protected readonly saving = signal(false);
  protected readonly modalOpen = signal(false);
  protected readonly editing = signal<SlaPolicyResponse | null>(null);
  protected readonly policies = signal<SlaPolicyResponse[]>([]);
  protected readonly toDeactivate = signal<SlaPolicyResponse | null>(null);
  protected readonly deactivating = signal(false);

  protected readonly form = this.fb.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150)]],
    description: ['', [Validators.maxLength(500)]],
    priority: [TicketPriority.Medium as TicketPriority, [Validators.required]],
    responseTimeMinutes: [60, [Validators.required, Validators.min(1)]],
    resolutionTimeMinutes: [480, [Validators.required, Validators.min(1)]],
    isActive: [true],
  });

  ngOnInit(): void {
    this.loadData();
  }

  protected loadData(): void {
    this.loading.set(true);
    this.forbidden.set(false);
    this.operations.getSlaPolicies().subscribe({
      next: (list) => {
        this.policies.set(list);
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

  protected openCreate(): void {
    this.editing.set(null);
    this.form.reset({
      name: '',
      description: '',
      priority: TicketPriority.Medium,
      responseTimeMinutes: 60,
      resolutionTimeMinutes: 480,
      isActive: true,
    });
    this.modalOpen.set(true);
  }

  protected openEdit(policy: SlaPolicyResponse): void {
    this.editing.set(policy);
    this.form.reset({
      name: policy.name,
      description: policy.description ?? '',
      priority: policy.priority,
      responseTimeMinutes: policy.responseTimeMinutes,
      resolutionTimeMinutes: policy.resolutionTimeMinutes,
      isActive: policy.isActive,
    });
    this.modalOpen.set(true);
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }
    const raw = this.form.getRawValue();
    if (raw.responseTimeMinutes > raw.resolutionTimeMinutes) {
      this.toastService.warning('Response time cannot exceed resolution time.');
      return;
    }

    this.saving.set(true);
    const editing = this.editing();
    const obs = editing
      ? this.operations.updateSlaPolicy(editing.id, {
          name: raw.name.trim(),
          description: raw.description.trim() || null,
          priority: Number(raw.priority) as TicketPriority,
          responseTimeMinutes: Number(raw.responseTimeMinutes),
          resolutionTimeMinutes: Number(raw.resolutionTimeMinutes),
          isActive: raw.isActive,
        })
      : this.operations.createSlaPolicy({
          name: raw.name.trim(),
          description: raw.description.trim() || null,
          priority: Number(raw.priority) as TicketPriority,
          responseTimeMinutes: Number(raw.responseTimeMinutes),
          resolutionTimeMinutes: Number(raw.resolutionTimeMinutes),
        });

    obs.subscribe({
      next: () => {
        this.saving.set(false);
        this.modalOpen.set(false);
        this.toastService.success(editing ? 'SLA policy updated.' : 'SLA policy created.');
        this.loadData();
      },
      error: (err) => {
        this.saving.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected confirmDeactivate(): void {
    const p = this.toDeactivate();
    if (!p) return;
    this.deactivating.set(true);
    this.operations.deactivateSlaPolicy(p.id).subscribe({
      next: () => {
        this.deactivating.set(false);
        this.toDeactivate.set(null);
        this.toastService.success('SLA policy deactivated.');
        this.loadData();
      },
      error: (err) => {
        this.deactivating.set(false);
        this.toastService.error(extractErrorMessage(err));
      },
    });
  }

  protected formatDuration(minutes: number): string {
    if (minutes < 60) return `${minutes} min`;
    const hrs = Math.floor(minutes / 60);
    const rem = minutes % 60;
    return rem > 0 ? `${hrs}h ${rem}m` : `${hrs}h`;
  }
}
