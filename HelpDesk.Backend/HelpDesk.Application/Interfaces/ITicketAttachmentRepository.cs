using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ITicketAttachmentRepository
{
    Task<bool> TicketExistsAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task AddAsync(TicketAttachment attachment, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketAttachment>> GetByTicketIdAsync(Guid ticketId, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}