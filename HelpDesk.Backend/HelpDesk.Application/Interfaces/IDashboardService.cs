using HelpDesk.Application.DTOs.Dashboard;

namespace HelpDesk.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync();

    Task<List<TicketStatusStatisticsResponse>> GetStatusStatisticsAsync();

    Task<List<TicketPriorityStatisticsResponse>> GetPriorityStatisticsAsync();

    Task<List<AgentTicketStatisticsResponse>> GetAgentStatisticsAsync();

    Task<List<MonthlyTicketTrendResponse>> GetMonthlyTrendsAsync(int months);

    Task<List<RecentTicketResponse>> GetRecentTicketsAsync(int count);
}