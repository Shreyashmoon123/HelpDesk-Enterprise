using HelpDesk.Application.DTOs.TicketCategories;

namespace HelpDesk.Application.Interfaces;

public interface ITicketCategoryService
{
    Task<TicketCategoryResponse> CreateAsync(CreateTicketCategoryRequest request, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TicketCategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TicketCategoryResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TicketCategoryResponse> UpdateAsync(Guid id, UpdateTicketCategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}