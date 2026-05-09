namespace TaskManagerMVP.Models
{
    public class TarefaRepositorioMemoria : ITarefaRepositorio
    {
        private readonly List<Tarefa> _tarefas = new();
        private int _proximoId = 1;

        public List<Tarefa> Listar()
        {
            return _tarefas;
        }

        public void Adicionar(string descricao)
        {
            _tarefas.Add(new Tarefa
            {
                Id = _proximoId++,
                Descricao = descricao,
                Concluida = false
            });
        }

        public void Concluir(int id)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa != null)
                tarefa.Concluida = true;
        }

        public void Remover(int id)
        {
            var tarefa = _tarefas.FirstOrDefault(t => t.Id == id);

            if (tarefa != null)
                _tarefas.Remove(tarefa);
        }
    }
}
