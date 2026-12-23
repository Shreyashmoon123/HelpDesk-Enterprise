using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Interfaces;

public interface INotificationRepository
{
    Task<Notification> CreateAsync(Notification notification);
    Task<List<Notification>> GetByUserIdAsync(Guid userId);
    Task<Notification?> GetByIdAsync(Guid id, Guid userId);
    Task SaveChangesAsync();
    Task MarkAllAsReadAsync(Guid userId);
}