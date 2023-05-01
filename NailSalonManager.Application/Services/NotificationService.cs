using Microsoft.AspNetCore.SignalR;
using NailSalonManager.ApiService.Hubs;

namespace NailSalonManager.Application.Services;

public interface INotificationService
{
    Task SendAppointmentNotificationAsync(string message);
    Task SendDashboardUpdateAsync(object stats);
    Task SendUserNotificationAsync(string userId, string message, string type);
}

public class NotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendAppointmentNotificationAsync(string message)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveAppointmentUpdate", message);
    }

    public async Task SendDashboardUpdateAsync(object stats)
    {
        await _hubContext.Clients.All.SendAsync("ReceiveDashboardUpdate", stats);
    }

    public async Task SendUserNotificationAsync(string userId, string message, string type)
    {
        await _hubContext.Clients.User(userId).SendAsync("ReceiveNotification", new
        {
            message,
            type,
            timestamp = DateTime.UtcNow
        });
    }
}
