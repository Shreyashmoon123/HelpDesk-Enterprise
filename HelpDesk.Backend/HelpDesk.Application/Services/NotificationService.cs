using HelpDesk.Application.DTOs.Notifications;
using HelpDesk.Application.Interfaces;
using HelpDesk.Domain.Entities;

namespace HelpDesk.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly INotificationPublisher _publisher;

    public NotificationService(
        INotificationRepository repository,
        INotificationPublisher publisher)
    {
        _repository = repository;
        _publisher = publisher;
    }

    public async Task<NotificationResponse> CreateAsync(
        Guid userId,
        string title,
        string message,
        string type)
    {
        if (userId == Guid.Empty)
            throw new ArgumentException("User ID is required.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Notification title is required.");

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Notification message is required.");

        var notification = new Notification
        {
            UserId = userId,
            Title = title.Trim(),
            Message = message.Trim(),
            Type = type.Trim(),
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.CreateAsync(notification);

        var response = MapToResponse(notification);

        await _publisher.PublishAsync(userId, response);

        return response;
    }

    public async Task<List<NotificationResponse>> GetMyNotificationsAsync(
        Guid userId)
    {
        var notifications = await _repository.GetByUserIdAsync(userId);

        return notifications.Select(MapToResponse).ToList();
    }

    public async Task<bool> MarkAsReadAsync(
        Guid notificationId,
        Guid userId)
    {
        var notification = await _repository.GetByIdAsync(
            notificationId,
            userId);

        if (notification is null)
            return false;

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = DateTime.UtcNow;

            await _repository.SaveChangesAsync();
        }

        return true;
    }

    public async Task MarkAllAsReadAsync(Guid userId)
    {
        await _repository.MarkAllAsReadAsync(userId);
    }

    private static NotificationResponse MapToResponse(
        Notification notification)
    {
        return new NotificationResponse
        {
            Id = notification.Id,
            Title = notification.Title,
            Message = notification.Message,
            Type = notification.Type,
            IsRead = notification.IsRead,
            ReadAt = notification.ReadAt,
            CreatedAt = notification.CreatedAt
        };
    }
}