using Microsoft.AspNetCore.SignalR;

namespace NailSalonManager.ApiService.Hubs;

public class NotificationHub : Hub
{
    public async Task SendAppointmentUpdate(string message)
    {
        await Clients.All.SendAsync("ReceiveAppointmentUpdate", message);
    }

    public async Task SendDashboardUpdate(object stats)
    {
        await Clients.All.SendAsync("ReceiveDashboardUpdate", stats);
    }

    public async Task SendNotification(string userId, string message, string type)
    {
        await Clients.User(userId).SendAsync("ReceiveNotification", message, type);
    }

    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
    }

    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
    }

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
