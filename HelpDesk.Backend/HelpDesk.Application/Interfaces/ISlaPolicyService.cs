
using HelpDesk.Application.DTOs.Sla;

namespace HelpDesk.Application.Interfaces;

public interface ISlaPolicyService
{
    Task<SlaPolicyResponse> CreateAsync(
        CreateSlaPolicyRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SlaPolicyResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<SlaPolicyResponse?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<SlaPolicyResponse> UpdateAsync(
        Guid id,
        UpdateSlaPolicyRequest request,
        CancellationToken cancellationToken = default);

    Task DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
