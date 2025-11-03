using Backend.Application.Interfaces;

namespace Backend.Application.Services;

public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public async Task NotificarTarefaAtribuidaAsync(string responsavel, string tituloTarefa, int tarefaId)
    {
        // TODO: Implementar notificação em tempo real com SignalR quando o frontend estiver pronto
        // Por enquanto, apenas log para desenvolvimento
        _logger.LogInformation(
            "Notificação: Tarefa '{TituloTarefa}' (ID: {TarefaId}) foi atribuída/reatribuída ao responsável '{Responsavel}'",
            tituloTarefa, tarefaId, responsavel);
        
        // Aqui pode ser integrado com SignalR para notificações em tempo real
        // Exemplo: await _hubContext.Clients.User(responsavel).SendAsync("TarefaAtribuida", new { TarefaId = tarefaId, Titulo = tituloTarefa });
        
        await Task.CompletedTask;
    }
}

