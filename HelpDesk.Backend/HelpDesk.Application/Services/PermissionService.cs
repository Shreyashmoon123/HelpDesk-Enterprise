
using HelpDesk.Application.DTOs.Permissions;
using HelpDesk.Application.Interfaces;

namespace HelpDesk.Application.Services;

public class PermissionService : IPermissionService
{
    private readonly IRoleRepository _repository;

    public PermissionService(IRoleRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PermissionResponse>> GetAllAsync()
    {
        var permissions = await _repository.GetAllPermissionsAsync();

        return permissions.Select(x => new PermissionResponse
        {
            Id = x.Id,
            Name = x.Name,
            Module = x.Module,
            Description = x.Description
        }).ToList();
    }

    public async Task<PermissionResponse> GetByIdAsync(Guid id)
    {
        var permission = await _repository.GetPermissionByIdAsync(id);

        if (permission == null)
            throw new KeyNotFoundException("Permission not found.");

        return new PermissionResponse
        {
            Id = permission.Id,
            Name = permission.Name,
            Module = permission.Module,
            Description = permission.Description
        };
    }
}
