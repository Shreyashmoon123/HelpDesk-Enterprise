using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TicketCategoryRepository : ITicketCategoryRepository
{
    private readonly ApplicationDbContext _context;

    public TicketCategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TicketCategory?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketCategories
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<TicketCategory>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketCategories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketCategories
            .AnyAsync(
                x => x.Name.ToLower() == name.ToLower()
                     && (!excludeId.HasValue || x.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task AddAsync(
        TicketCategory category,
        CancellationToken cancellationToken = default)
    {
        await _context.TicketCategories.AddAsync(category, cancellationToken);
    }

    public void Update(TicketCategory category)
    {
        _context.TicketCategories.Update(category);
    }

    public void Delete(TicketCategory category)
    {
        _context.TicketCategories.Remove(category);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}