using HelpDesk.Application.DTOs.Notifications;

namespace HelpDesk.Application.Interfaces;

public interface INotificationService
{
    Task<NotificationResponse> CreateAsync(
        Guid userId,
        string title,
        string message,
        string type);

    Task<List<NotificationResponse>> GetMyNotificationsAsync(Guid userId);

    Task<bool> MarkAsReadAsync(Guid notificationId, Guid userId);

    Task MarkAllAsReadAsync(Guid userId);
}