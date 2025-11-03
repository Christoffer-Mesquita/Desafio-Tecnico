namespace Backend.Application.Interfaces;

public interface INotificationService
{
    Task NotificarTarefaAtribuidaAsync(string responsavel, string tituloTarefa, int tarefaId);
}

