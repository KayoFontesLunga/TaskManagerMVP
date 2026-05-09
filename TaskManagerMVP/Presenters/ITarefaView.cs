using TaskManagerMVP.Models;

namespace TaskManagerMVP.Presenters
{
    public interface ITarefaView
    {
        string NovaDescricao { get; }
        string Mensagem { get; set; }
        List<Tarefa> Tarefas { get; set; }
    }
}
