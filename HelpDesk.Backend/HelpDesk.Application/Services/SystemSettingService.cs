using HelpDesk.Application.DTOs.SystemSettings;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class SystemSettingService : ISystemSettingService
{
    private readonly ISystemSettingRepository _repository;

    public SystemSettingService(ISystemSettingRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<SystemSettingResponse>> GetAllAsync()
    {
        var settings = await _repository.GetAllAsync();

        return settings.Select(MapResponse).ToList();
    }

    public async Task<SystemSettingResponse?> GetByKeyAsync(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Setting key is required.");

        var setting = await _repository.GetByKeyAsync(key.Trim());

        return setting == null ? null : MapResponse(setting);
    }

    public async Task<SystemSettingResponse> SaveAsync(
        string key,
        UpdateSystemSettingRequest request)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Setting key is required.");

        if (request.Value == null)
            throw new ArgumentException("Setting value is required.");

        if (request.Value.Length > 2000)
            throw new ArgumentException("Setting value cannot exceed 2000 characters.");

        if (request.Description == null)
            throw new ArgumentException("Description is required.");

        if (request.Description.Length > 500)
            throw new ArgumentException("Description cannot exceed 500 characters.");

        key = key.Trim();

        if (key.Length > 100)
            throw new ArgumentException("Setting key cannot exceed 100 characters.");

        var setting = await _repository.GetByKeyAsync(key);

        if (setting == null)
        {
            setting = new SystemSetting
            {
                Key = key,
                Value = request.Value,
                Description = request.Description
            };
        }
        else
        {
            setting.Value = request.Value;
            setting.Description = request.Description;
            setting.UpdatedAt = DateTime.UtcNow;
        }

        var saved = await _repository.SaveAsync(setting);

        return MapResponse(saved);
    }

    private static SystemSettingResponse MapResponse(SystemSetting setting)
    {
        return new SystemSettingResponse
        {
            Id = setting.Id,
            Key = setting.Key,
            Value = setting.Value,
            Description = setting.Description,
            CreatedAt = setting.CreatedAt,
            UpdatedAt = setting.UpdatedAt
        };
    }
}