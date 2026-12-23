export enum TicketStatus {
  Open = 1,
  Assigned = 2,
  InProgress = 3,
  OnHold = 4,
  Resolved = 5,
  Closed = 6,
  Reopened = 7,
}

export enum TicketPriority {
  Low = 1,
  Medium = 2,
  High = 3,
  Critical = 4,
}

export const TICKET_STATUS_LABELS: Record<TicketStatus, string> = {
  [TicketStatus.Open]: 'Open',
  [TicketStatus.Assigned]: 'Assigned',
  [TicketStatus.InProgress]: 'In Progress',
  [TicketStatus.OnHold]: 'On Hold',
  [TicketStatus.Resolved]: 'Resolved',
  [TicketStatus.Closed]: 'Closed',
  [TicketStatus.Reopened]: 'Reopened',
};

export const TICKET_PRIORITY_LABELS: Record<TicketPriority, string> = {
  [TicketPriority.Low]: 'Low',
  [TicketPriority.Medium]: 'Medium',
  [TicketPriority.High]: 'High',
  [TicketPriority.Critical]: 'Critical',
};

export const TICKET_STATUS_BADGES: Record<string, string> = {
  Open: 'badge-status-open',
  Assigned: 'badge-status-assigned',
  InProgress: 'badge-status-in-progress',
  'In Progress': 'badge-status-in-progress',
  OnHold: 'badge-status-on-hold',
  'On Hold': 'badge-status-on-hold',
  Resolved: 'badge-status-resolved',
  Closed: 'badge-status-closed',
  Reopened: 'badge-status-reopened',
};

export const TICKET_PRIORITY_BADGES: Record<string, string> = {
  Low: 'badge-priority-low',
  Medium: 'badge-priority-medium',
  High: 'badge-priority-high',
  Critical: 'badge-priority-critical',
};

export const TICKET_STATUS_TRANSITIONS: Record<TicketStatus, TicketStatus[]> = {
  [TicketStatus.Open]: [TicketStatus.Assigned, TicketStatus.InProgress, TicketStatus.OnHold],
  [TicketStatus.Assigned]: [TicketStatus.InProgress, TicketStatus.OnHold],
  [TicketStatus.InProgress]: [TicketStatus.OnHold, TicketStatus.Resolved],
  [TicketStatus.OnHold]: [TicketStatus.Assigned, TicketStatus.InProgress],
  [TicketStatus.Resolved]: [TicketStatus.Closed, TicketStatus.Reopened],
  [TicketStatus.Closed]: [TicketStatus.Reopened],
  [TicketStatus.Reopened]: [TicketStatus.Assigned, TicketStatus.InProgress, TicketStatus.OnHold],
};

export function normalizeStatusLabel(status: TicketStatus | string): string {
  if (typeof status === 'number') {
    return TICKET_STATUS_LABELS[status] ?? String(status);
  }
  const map: Record<string, string> = {
    InProgress: 'In Progress',
    OnHold: 'On Hold',
  };
  return map[status] ?? status;
}

export function normalizePriorityLabel(priority: TicketPriority | string): string {
  if (typeof priority === 'number') {
    return TICKET_PRIORITY_LABELS[priority] ?? String(priority);
  }
  return priority;
}

export function getStatusBadgeClass(status: TicketStatus | string): string {
  const label = normalizeStatusLabel(status);
  return TICKET_STATUS_BADGES[label] ?? TICKET_STATUS_BADGES[String(status)] ?? 'badge-status-closed';
}

export function getPriorityBadgeClass(priority: TicketPriority | string): string {
  const label = normalizePriorityLabel(priority);
  return TICKET_PRIORITY_BADGES[label] ?? 'badge-priority-low';
}
