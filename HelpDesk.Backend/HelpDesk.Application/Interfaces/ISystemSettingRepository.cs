using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface ISystemSettingRepository
{
    Task<List<SystemSetting>> GetAllAsync();
    Task<SystemSetting?> GetByKeyAsync(string key);
    Task<SystemSetting> SaveAsync(SystemSetting setting);
}