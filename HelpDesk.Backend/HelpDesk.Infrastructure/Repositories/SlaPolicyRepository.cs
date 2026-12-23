using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class SlaPolicyRepository : ISlaPolicyRepository
{
    private readonly ApplicationDbContext _context;

    public SlaPolicyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<SlaPolicy?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.SlaPolicies
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<SlaPolicy?> GetActiveByPriorityAsync(
        TicketPriority priority,
        CancellationToken cancellationToken = default)
    {
        return await _context.SlaPolicies
            .Where(x => x.IsActive && x.Priority == priority)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SlaPolicy>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.SlaPolicies
            .AsNoTracking()
            .OrderBy(x => x.Priority)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        var normalizedName = name.ToLower();

        return await _context.SlaPolicies.AnyAsync(
            x => x.Name.ToLower() == normalizedName &&
                 (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task AddAsync(
        SlaPolicy policy,
        CancellationToken cancellationToken = default)
    {
        await _context.SlaPolicies.AddAsync(
            policy,
            cancellationToken);
    }

    public void Update(SlaPolicy policy)
    {
        _context.SlaPolicies.Update(policy);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}