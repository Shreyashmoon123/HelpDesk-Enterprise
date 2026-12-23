using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace HelpDesk.API.Hubs;

[Authorize]
public class NotificationHub : Hub
{
}