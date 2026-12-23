import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ChartConfiguration, ChartData } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { catchError, forkJoin, of } from 'rxjs';
import { OperationsService } from '../../core/services/operations.service';
import { TicketService } from '../../core/services/ticket.service';
import { EmptyState } from '../../shared/components/empty-state/empty-state.component';
import { PageHeader } from '../../shared/components/page-header/page-header.component';
import { StatusBadge } from '../../shared/components/status-badge/status-badge.component';
import { normalizeStatusLabel } from '../../shared/models/enums';
import {
  AgentTicketStatisticsResponse,
  DashboardSummaryResponse,
  RecentTicketResponse,
} from '../../shared/models/operations.models';
import { isForbiddenError } from '../../shared/utils/error.util';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [DatePipe, RouterLink, BaseChartDirective, PageHeader, StatusBadge, EmptyState],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class Dashboard implements OnInit {
  private readonly operations = inject(OperationsService);
  private readonly ticketService = inject(TicketService);

  protected readonly loading = signal(true);
  protected readonly forbidden = signal(false);
  protected readonly trendMonths = signal(6);

  protected readonly summary = signal<DashboardSummaryResponse | null>(null);
  protected readonly recentTickets = signal<RecentTicketResponse[]>([]);
  protected readonly agentStats = signal<AgentTicketStatisticsResponse[]>([]);
  protected readonly slaBreachedCount = signal(0);
  protected readonly totalFromTickets = signal(0);
  protected readonly openFromTickets = signal(0);
  protected readonly inProgressFromTickets = signal(0);
  protected readonly resolvedFromTickets = signal(0);

  protected readonly trendData = signal<ChartData<'line'>>({ labels: [], datasets: [] });
  protected readonly statusData = signal<ChartData<'doughnut'>>({ labels: [], datasets: [] });
  protected readonly priorityData = signal<ChartData<'bar'>>({ labels: [], datasets: [] });

  protected readonly lineOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: {
      y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#f1f5f9' } },
      x: { grid: { display: false } },
    },
  };

  protected readonly doughnutOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    cutout: '64%',
    plugins: {
      legend: { position: 'bottom', labels: { boxWidth: 10, padding: 12, font: { size: 11 } } },
    },
  };

  protected readonly barOptions: ChartConfiguration<'bar'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: {
      y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#f1f5f9' } },
      x: { grid: { display: false } },
    },
  };

  ngOnInit(): void {
    this.loadData();
  }

  protected onTrendMonthsChange(event: Event): void {
    const months = Number((event.target as HTMLSelectElement).value);
    this.trendMonths.set(months);
    this.operations
      .getMonthlyTrends(months)
      .pipe(catchError(() => of([])))
      .subscribe((trends) => {
        this.trendData.set({
          labels: trends.map((t) => `${t.month} ${t.year}`),
          datasets: [
            {
              data: trends.map((t) => t.ticketCount),
              label: 'Tickets',
              borderColor: '#2563eb',
              backgroundColor: 'rgba(37, 99, 235, 0.1)',
              fill: true,
              tension: 0.35,
              pointRadius: 4,
              pointBackgroundColor: '#2563eb',
            },
          ],
        });
      });
  }

  protected loadData(): void {
    this.loading.set(true);
    this.forbidden.set(false);

    forkJoin({
      tickets: this.ticketService.getAll().pipe(catchError(() => of([]))),
      summary: this.operations.getDashboardSummary().pipe(
        catchError((err) => {
          if (isForbiddenError(err)) this.forbidden.set(true);
          return of(null);
        }),
      ),
      byStatus: this.operations.getTicketsByStatus().pipe(catchError(() => of([]))),
      byPriority: this.operations.getTicketsByPriority().pipe(catchError(() => of([]))),
      agents: this.operations.getAgentStatistics().pipe(catchError(() => of([]))),
      trends: this.operations
        .getMonthlyTrends(this.trendMonths())
        .pipe(catchError(() => of([]))),
      recent: this.operations.getRecentTickets(8).pipe(catchError(() => of([]))),
    }).subscribe(({ tickets, summary, byStatus, byPriority, agents, trends, recent }) => {
      this.totalFromTickets.set(tickets.length);
      this.openFromTickets.set(tickets.filter((t) => t.status === 1).length);
      this.inProgressFromTickets.set(tickets.filter((t) => t.status === 3).length);
      this.resolvedFromTickets.set(tickets.filter((t) => t.status === 5).length);
      this.slaBreachedCount.set(
        tickets.filter((t) => t.isResponseBreached || t.isResolutionBreached).length,
      );

      this.summary.set(summary);
      this.agentStats.set(agents);
      this.recentTickets.set(recent);

      this.trendData.set({
        labels: trends.map((t) => `${t.month} ${t.year}`),
        datasets: [
          {
            data: trends.map((t) => t.ticketCount),
            label: 'Tickets',
            borderColor: '#2563eb',
            backgroundColor: 'rgba(37, 99, 235, 0.1)',
            fill: true,
            tension: 0.35,
            pointRadius: 4,
            pointBackgroundColor: '#2563eb',
          },
        ],
      });

      const statusPalette: Record<string, string> = {
        Open: '#2563eb',
        Assigned: '#4f46e5',
        'In Progress': '#f59e0b',
        'On Hold': '#9ca3af',
        Resolved: '#10b981',
        Closed: '#475569',
        Reopened: '#ef4444',
      };
      this.statusData.set({
        labels: byStatus.map((s) => normalizeStatusLabel(s.status)),
        datasets: [
          {
            data: byStatus.map((s) => s.count),
            backgroundColor: byStatus.map(
              (s) => statusPalette[normalizeStatusLabel(s.status)] ?? '#64748b',
            ),
            borderWidth: 0,
          },
        ],
      });

      const priorityPalette: Record<string, string> = {
        Low: '#94a3b8',
        Medium: '#3b82f6',
        High: '#f97316',
        Critical: '#dc2626',
      };
      this.priorityData.set({
        labels: byPriority.map((p) => p.priority),
        datasets: [
          {
            data: byPriority.map((p) => p.count),
            backgroundColor: byPriority.map((p) => priorityPalette[p.priority] ?? '#64748b'),
            borderRadius: 6,
            maxBarThickness: 42,
          },
        ],
      });

      this.loading.set(false);
    });
  }

  protected initials(name: string): string {
    return name
      .split(/\s+/)
      .slice(0, 2)
      .map((p) => p[0]?.toUpperCase() ?? '')
      .join('');
  }
}
