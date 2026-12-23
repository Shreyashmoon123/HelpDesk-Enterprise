using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ITicketCommentRepository
{
    Task<bool> TicketExistsAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketComment>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task AddAsync(TicketComment comment, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}