using HelpDesk.Domain.Entities;
using HelpDesk.Domain.Enums;

namespace HelpDesk.Application.Interfaces;

public interface ISlaPolicyRepository
{
    Task<SlaPolicy?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<SlaPolicy?> GetActiveByPriorityAsync(
        TicketPriority priority,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SlaPolicy>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByNameAsync(
        string name,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        SlaPolicy policy,
        CancellationToken cancellationToken = default);

    void Update(SlaPolicy policy);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}