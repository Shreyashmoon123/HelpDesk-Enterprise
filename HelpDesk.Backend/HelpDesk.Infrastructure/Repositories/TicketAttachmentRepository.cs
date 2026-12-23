using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class TicketAttachmentRepository : ITicketAttachmentRepository
{
    private readonly ApplicationDbContext _context;

    public TicketAttachmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> TicketExistsAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Tickets.AnyAsync(
            x => x.Id == ticketId,
            cancellationToken);
    }

    public async Task<bool> UserExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(
            x => x.Id == userId,
            cancellationToken);
    }

    public async Task AddAsync(
        TicketAttachment attachment,
        CancellationToken cancellationToken = default)
    {
        await _context.TicketAttachments.AddAsync(attachment, cancellationToken);
    }

    public async Task<IReadOnlyList<TicketAttachment>> GetByTicketIdAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        return await _context.TicketAttachments
            .AsNoTracking()
            .Where(x => x.TicketId == ticketId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }
}