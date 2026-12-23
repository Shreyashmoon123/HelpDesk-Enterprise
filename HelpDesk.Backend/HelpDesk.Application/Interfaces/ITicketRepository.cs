using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Ticket>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TicketHistory>> GetHistoryAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<bool> UserExistsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default);

    Task<bool> CategoryExistsAsync(
        Guid categoryId,
        CancellationToken cancellationToken = default);

    void Update(Ticket ticket);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}