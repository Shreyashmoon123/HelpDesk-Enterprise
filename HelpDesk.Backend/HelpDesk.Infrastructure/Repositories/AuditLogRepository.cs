using HelpDesk.Application.DTOs.AuditLogs;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly ApplicationDbContext _context;

    public AuditLogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<AuditLog> CreateAsync(AuditLog auditLog)
    {
        _context.AuditLogs.Add(auditLog);
        await _context.SaveChangesAsync();

        return auditLog;
    }

    public async Task<AuditLog?> GetByIdAsync(Guid id)
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<AuditLog>> GetAllAsync(
        AuditLogFilterRequest filter)
    {
        var query = _context.AuditLogs
            .AsNoTracking();

        if (filter.UserId.HasValue)
        {
            query = query.Where(x => x.UserId == filter.UserId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Action))
        {
            query = query.Where(x =>
                x.Action == filter.Action);
        }

        if (!string.IsNullOrWhiteSpace(filter.EntityName))
        {
            query = query.Where(x =>
                x.EntityName == filter.EntityName);
        }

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

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Take(1000)
            .ToListAsync();
    }
}