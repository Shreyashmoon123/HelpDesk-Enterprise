using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TicketCommentRepository : ITicketCommentRepository
{
    private readonly ApplicationDbContext _context;

    public TicketCommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> TicketExistsAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .AnyAsync(x => x.Id == ticketId, cancellationToken);
    }

    public async Task<bool> UserExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(x => x.Id == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<TicketComment>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketComments
            .AsNoTracking()
            .Include(x => x.User)
            .Where(x => x.TicketId == ticketId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        TicketComment comment,
        CancellationToken cancellationToken = default)
    {
        await _context.TicketComments.AddAsync(comment, cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}