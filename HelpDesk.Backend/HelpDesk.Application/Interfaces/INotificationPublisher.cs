using HelpDesk.Application.DTOs.Notifications;

namespace HelpDesk.Application.Interfaces;

public interface INotificationPublisher
{
    Task PublishAsync(Guid userId, NotificationResponse notification);
}