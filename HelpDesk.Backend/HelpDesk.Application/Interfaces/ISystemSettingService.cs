using HelpDesk.Application.DTOs.SystemSettings;

namespace HelpDesk.Application.Interfaces;

public interface ISystemSettingService
{
    Task<List<SystemSettingResponse>> GetAllAsync();
    Task<SystemSettingResponse?> GetByKeyAsync(string key);

    Task<SystemSettingResponse> SaveAsync(
        string key,
        UpdateSystemSettingRequest request);
}