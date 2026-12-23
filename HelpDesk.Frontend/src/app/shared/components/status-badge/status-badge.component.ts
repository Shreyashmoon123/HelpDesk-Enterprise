import { Component, computed, input } from '@angular/core';
import {
  TicketPriority,
  TicketStatus,
  getPriorityBadgeClass,
  getStatusBadgeClass,
  normalizePriorityLabel,
  normalizeStatusLabel,
} from '../../models/enums';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  templateUrl: './status-badge.component.html',
  styleUrl: './status-badge.component.scss',
})
export class StatusBadge {
  readonly kind = input<'status' | 'priority'>('status');
  readonly value = input.required<TicketStatus | TicketPriority | string>();

  protected readonly label = computed(() =>
    this.kind() === 'status'
      ? normalizeStatusLabel(this.value() as TicketStatus | string)
      : normalizePriorityLabel(this.value() as TicketPriority | string),
  );

  protected readonly badgeClass = computed(() =>
    this.kind() === 'status'
      ? getStatusBadgeClass(this.value() as TicketStatus | string)
      : getPriorityBadgeClass(this.value() as TicketPriority | string),
  );
}
