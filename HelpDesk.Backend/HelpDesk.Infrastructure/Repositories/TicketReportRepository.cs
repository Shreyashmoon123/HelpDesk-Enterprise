using HelpDesk.Application.DTOs.Reports;
using HelpDesk.Application.Interfaces;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TicketReportRepository : ITicketReportRepository
{
    private readonly ApplicationDbContext _context;

    public TicketReportRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketReportRowResponse>> GetTicketsAsync(
        TicketReportFilterRequest filter)
    {
        var query = _context.Tickets
            .AsNoTracking();

        if (filter.FromDate.HasValue)
        {
            query = query.Where(x =>
                x.CreatedAt >= filter.FromDate.Value.Date);
        }

        if (filter.ToDate.HasValue)
        {
            var endDate = filter.ToDate.Value.Date.AddDays(1);

            query = query.Where(x => x.CreatedAt < endDate);
        }

        if (filter.Status.HasValue)
        {
            query = query.Where(x => x.Status == filter.Status.Value);
        }

        if (filter.Priority.HasValue)
        {
            query = query.Where(x => x.Priority == filter.Priority.Value);
        }

        if (filter.DepartmentId.HasValue)
        {
            query = query.Where(x =>
                x.DepartmentId == filter.DepartmentId.Value);
        }

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new TicketReportRowResponse
            {
                Id = x.Id,
                TicketNumber = x.TicketNumber,
                Title = x.Title,
                Status = x.Status.ToString(),
                Priority = x.Priority.ToString(),
                DepartmentName = x.Department.Name,
                CreatedByName =
                    x.CreatedByUser.FirstName + " " +
                    x.CreatedByUser.LastName,
                AssignedToName = x.AssignedToUser == null
                    ? null
                    : x.AssignedToUser.FirstName + " " +
                      x.AssignedToUser.LastName,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }
}