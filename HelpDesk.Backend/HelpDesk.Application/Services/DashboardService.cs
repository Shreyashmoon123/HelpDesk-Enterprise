using HelpDesk.Application.DTOs.Dashboard;
using HelpDesk.Application.Interfaces;

namespace HelpDesk.Application.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repository;

    public DashboardService(IDashboardRepository repository)
    {
        _repository = repository;
    }

    public Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        return _repository.GetSummaryAsync();
    }

    public Task<List<TicketStatusStatisticsResponse>> GetStatusStatisticsAsync()
    {
        return _repository.GetStatusStatisticsAsync();
    }

    public Task<List<TicketPriorityStatisticsResponse>> GetPriorityStatisticsAsync()
    {
        return _repository.GetPriorityStatisticsAsync();
    }

    public Task<List<AgentTicketStatisticsResponse>> GetAgentStatisticsAsync()
    {
        return _repository.GetAgentStatisticsAsync();
    }

    public Task<List<MonthlyTicketTrendResponse>> GetMonthlyTrendsAsync(int months)
    {
        if (months < 1 || months > 24)
            throw new ArgumentException("Months must be between 1 and 24.");

        return _repository.GetMonthlyTrendsAsync(months);
    }

    public Task<List<RecentTicketResponse>> GetRecentTicketsAsync(int count)
    {
        if (count < 1 || count > 50)
            throw new ArgumentException("Count must be between 1 and 50.");

        return _repository.GetRecentTicketsAsync(count);
    }
}