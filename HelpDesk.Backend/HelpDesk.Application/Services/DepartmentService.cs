using HelpDesk.Application.DTOs.Departments;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<DepartmentResponse> CreateAsync(
        CreateDepartmentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Department name is required.");

        var name = request.Name.Trim();

        if (name.Length > 150)
            throw new ArgumentException("Department name cannot exceed 150 characters.");

        if (!string.IsNullOrWhiteSpace(request.Description) &&
            request.Description.Trim().Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        var existingDepartment = await _departmentRepository.GetByNameAsync(
            name,
            cancellationToken);

        if (existingDepartment is not null)
            throw new ArgumentException("Department already exists.");

        var department = new Department
        {
            Name = name,
            Description = request.Description?.Trim()
        };

        await _departmentRepository.AddAsync(department, cancellationToken);
        await _departmentRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(department);
    }

    public async Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var departments = await _departmentRepository.GetAllAsync(cancellationToken);

        return departments.Select(MapToResponse).ToList();
    }

    private static DepartmentResponse MapToResponse(Department department)
    {
        return new DepartmentResponse
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description,
            IsActive = department.IsActive,
            CreatedAt = department.CreatedAt
        };
    }
}