using HelpDesk.Application.DTOs.Departments;

namespace HelpDesk.Application.Interfaces;

public interface IDepartmentService
{
    Task<DepartmentResponse> CreateAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default);
}