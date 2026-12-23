using System.Globalization;
using HelpDesk.Application.DTOs.Dashboard;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Enums;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public DashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        return new DashboardSummaryResponse
        {
            TotalTickets = await _context.Tickets.CountAsync(),

            OpenTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.Open),

            AssignedTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.Assigned),

            InProgressTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.InProgress),

            OnHoldTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.OnHold),

            ResolvedTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.Resolved),

            ClosedTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.Closed),

            ReopenedTickets = await _context.Tickets.CountAsync(
                x => x.Status == TicketStatus.Reopened)
        };
    }

    public async Task<List<TicketStatusStatisticsResponse>>
        GetStatusStatisticsAsync()
    {
        var data = await _context.Tickets
            .GroupBy(x => x.Status)
            .Select(group => new
            {
                Status = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        return data.Select(x => new TicketStatusStatisticsResponse
        {
            Status = x.Status.ToString(),
            Count = x.Count
        }).ToList();
    }

    public async Task<List<TicketPriorityStatisticsResponse>>
        GetPriorityStatisticsAsync()
    {
        var data = await _context.Tickets
            .GroupBy(x => x.Priority)
            .Select(group => new
            {
                Priority = group.Key,
                Count = group.Count()
            })
            .ToListAsync();

        return data.Select(x => new TicketPriorityStatisticsResponse
        {
            Priority = x.Priority.ToString(),
            Count = x.Count
        }).ToList();
    }

    public async Task<List<AgentTicketStatisticsResponse>>
        GetAgentStatisticsAsync()
    {
        var data = await _context.Tickets
            .Where(x => x.AssignedToUserId != null)
            .GroupBy(x => new
            {
                UserId = x.AssignedToUserId!.Value,
                x.AssignedToUser!.FirstName,
                x.AssignedToUser.LastName
            })
            .Select(group => new
            {
                group.Key.UserId,
                group.Key.FirstName,
                group.Key.LastName,
                AssignedCount = group.Count(),
                InProgressCount = group.Count(
                    x => x.Status == TicketStatus.InProgress),
                ResolvedCount = group.Count(
                    x => x.Status == TicketStatus.Resolved)
            })
            .OrderByDescending(x => x.AssignedCount)
            .ToListAsync();

        return data.Select(x => new AgentTicketStatisticsResponse
        {
            AgentId = x.UserId,
            AgentName = $"{x.FirstName} {x.LastName}",
            AssignedTicketCount = x.AssignedCount,
            InProgressTicketCount = x.InProgressCount,
            ResolvedTicketCount = x.ResolvedCount
        }).ToList();
    }

    public async Task<List<MonthlyTicketTrendResponse>>
        GetMonthlyTrendsAsync(int months)
    {
        var currentDate = DateTime.UtcNow;
        var startDate = new DateTime(
            currentDate.Year,
            currentDate.Month,
            1).AddMonths(-(months - 1));

        var data = await _context.Tickets
            .Where(x => x.CreatedAt >= startDate)
            .GroupBy(x => new
            {
                x.CreatedAt.Year,
                x.CreatedAt.Month
            })
            .Select(group => new
            {
                group.Key.Year,
                group.Key.Month,
                Count = group.Count()
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

        return data.Select(x => new MonthlyTicketTrendResponse
        {
            Month = CultureInfo.InvariantCulture.DateTimeFormat.GetAbbreviatedMonthName(x.Month),
            Year = x.Year,
            TicketCount = x.Count
        }).ToList();
    }

    public async Task<List<RecentTicketResponse>>
        GetRecentTicketsAsync(int count)
    {
        var data = await _context.Tickets
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .Take(count)
            .Select(x => new
            {
                x.Id,
                x.TicketNumber,
                x.Title,
                x.Status,
                x.Priority,
                CreatedBy = x.CreatedByUser.FirstName + " " +
                            x.CreatedByUser.LastName,
                AssignedTo = x.AssignedToUser == null
                    ? null
                    : x.AssignedToUser.FirstName + " " +
                      x.AssignedToUser.LastName,
                Department = x.Department.Name,
                x.CreatedAt
            })
            .ToListAsync();

        return data.Select(x => new RecentTicketResponse
        {
            Id = x.Id,
            TicketNumber = x.TicketNumber,
            Title = x.Title,
            Status = x.Status.ToString(),
            Priority = x.Priority.ToString(),
            CreatedBy = x.CreatedBy,
            AssignedTo = x.AssignedTo,
            Department = x.Department,
            CreatedAt = x.CreatedAt
        }).ToList();
    }
}