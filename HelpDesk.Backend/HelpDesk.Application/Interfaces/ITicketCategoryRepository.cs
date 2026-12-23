using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ITicketCategoryRepository
{
    Task<TicketCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketCategory>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsByNameAsync(string name, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task AddAsync(TicketCategory category, CancellationToken cancellationToken = default);
    void Update(TicketCategory category);
    void Delete(TicketCategory category);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}