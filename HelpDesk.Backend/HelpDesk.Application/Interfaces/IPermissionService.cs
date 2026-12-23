
using HelpDesk.Application.DTOs.Permissions;

namespace HelpDesk.Application.Interfaces;

public interface IPermissionService
{
    Task<List<PermissionResponse>> GetAllAsync();
    Task<PermissionResponse> GetByIdAsync(Guid id);
}
