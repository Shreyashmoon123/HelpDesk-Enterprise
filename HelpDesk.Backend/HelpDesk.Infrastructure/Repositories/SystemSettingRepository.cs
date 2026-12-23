using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;
using HelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HelpDesk.Infrastructure.Repositories;

public class SystemSettingRepository : ISystemSettingRepository
{
    private readonly ApplicationDbContext _context;

    public SystemSettingRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<SystemSetting>> GetAllAsync()
    {
        return await _context.SystemSettings
            .AsNoTracking()
            .OrderBy(x => x.Key)
            .ToListAsync();
    }

    public async Task<SystemSetting?> GetByKeyAsync(string key)
    {
        return await _context.SystemSettings
            .FirstOrDefaultAsync(x => x.Key == key);
    }

    public async Task<SystemSetting> SaveAsync(SystemSetting setting)
    {
        if (_context.Entry(setting).State == EntityState.Detached)
        {
            _context.SystemSettings.Add(setting);
        }

        await _context.SaveChangesAsync();

        return setting;
    }
}