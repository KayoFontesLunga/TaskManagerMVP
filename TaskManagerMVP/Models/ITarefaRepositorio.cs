namespace TaskManagerMVP.Models
{
    public interface ITarefaRepositorio
    {
        List<Tarefa> Listar();
        void Adicionar(string descricao);
        void Concluir(int id);
        void Remover(int id);
    }
}
