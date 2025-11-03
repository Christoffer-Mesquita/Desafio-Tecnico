using Microsoft.AspNetCore.SignalR;
using Serilog;

namespace Backend.Hubs;

public class NotificationHub : Hub
{
    private readonly Serilog.ILogger _logger;

    public NotificationHub()
    {
        _logger = Log.ForContext<NotificationHub>();
    }

    public override async Task OnConnectedAsync()
    {
        _logger.Information("Cliente conectado: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.Information("Cliente desconectado: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }

    public async Task JoinGroup(string groupName)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        _logger.Information("Cliente {ConnectionId} entrou no grupo {GroupName}", Context.ConnectionId, groupName);
    }

    public async Task LeaveGroup(string groupName)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        _logger.Information("Cliente {ConnectionId} saiu do grupo {GroupName}", Context.ConnectionId, groupName);
    }
}

