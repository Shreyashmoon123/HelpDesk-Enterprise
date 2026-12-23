using HelpDesk.API.Hubs;
using HelpDesk.Application.DTOs.Notifications;
using HelpDesk.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace HelpDesk.API.Services;

public class SignalRNotificationPublisher : INotificationPublisher
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationPublisher(
        IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task PublishAsync(
        Guid userId,
        NotificationResponse notification)
    {
        await _hubContext.Clients
            .User(userId.ToString())
            .SendAsync("ReceiveNotification", notification);
    }
}