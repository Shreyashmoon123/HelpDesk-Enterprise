import { Component, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  section?: string;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.scss',
})
export class Sidebar {
  readonly collapsed = input<boolean>(false);
  readonly mobileOpen = input<boolean>(false);
  readonly closeMobile = output<void>();

  protected readonly navGroups: { title: string; items: NavItem[] }[] = [
    {
      title: 'Workspace',
      items: [
        { label: 'Dashboard', icon: 'bi-grid-1x2', route: '/dashboard' },
        { label: 'Tickets', icon: 'bi-ticket-perforated', route: '/tickets' },
        { label: 'Notifications', icon: 'bi-bell', route: '/notifications' },
      ],
    },
    {
      title: 'Organization',
      items: [
        { label: 'Users', icon: 'bi-people', route: '/users' },
        { label: 'Departments', icon: 'bi-building', route: '/departments' },
        { label: 'Teams', icon: 'bi-diagram-3', route: '/teams' },
      ],
    },
    {
      title: 'Service Desk',
      items: [
        { label: 'SLA Policies', icon: 'bi-shield-check', route: '/sla' },
        { label: 'Knowledge Base', icon: 'bi-book', route: '/knowledge-base' },
        { label: 'Reports', icon: 'bi-bar-chart-line', route: '/reports' },
      ],
    },
    {
      title: 'Administration',
      items: [
        { label: 'Audit Logs', icon: 'bi-journal-text', route: '/audit-logs' },
        { label: 'Settings', icon: 'bi-gear', route: '/settings' },
      ],
    },
  ];
}
