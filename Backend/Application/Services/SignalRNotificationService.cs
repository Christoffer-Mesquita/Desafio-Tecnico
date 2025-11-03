using Backend.Application.Interfaces;
using Backend.Hubs;
using Microsoft.AspNetCore.SignalR;
using Serilog;

namespace Backend.Application.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly Serilog.ILogger _logger;

    public SignalRNotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
        _logger = Log.ForContext<SignalRNotificationService>();
    }

    public async Task NotificarTarefaAtribuidaAsync(string responsavel, string tituloTarefa, int tarefaId)
    {
        try
        {
            var notification = new
            {
                Type = "TarefaAtribuida",
                Message = $"Você foi atribuído à tarefa: {tituloTarefa}",
                TarefaId = tarefaId,
                Titulo = tituloTarefa,
                Responsavel = responsavel,
                Timestamp = DateTime.UtcNow
            };

            // Enviar para o grupo do responsável ou para todos os clientes conectados
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", notification);

            _logger.Information(
                "Notificação enviada via SignalR: Tarefa {TarefaId} atribuída a {Responsavel}",
                tarefaId,
                responsavel);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Erro ao enviar notificação via SignalR");
        }
    }
}

