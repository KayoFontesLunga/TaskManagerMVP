using TaskManagerMVP.Models;

namespace TaskManagerMVP.Presenters
{
    public class TarefaPresenter
    {
        private readonly ITarefaView _view;
        private readonly ITarefaRepositorio _repositorio;

        public TarefaPresenter(ITarefaView view, ITarefaRepositorio repositorio)
        {
            _view = view;
            _repositorio = repositorio;
        }

        public void CarregarTarefas()
        {
            _view.Tarefas = _repositorio.Listar();
        }

        public void AdicionarTarefa()
        {
            if (string.IsNullOrWhiteSpace(_view.NovaDescricao))
            {
                _view.Mensagem = "Digite uma descrição para a tarefa.";
                CarregarTarefas();
                return;
            }

            _repositorio.Adicionar(_view.NovaDescricao);
            _view.Mensagem = "Tarefa adicionada com sucesso.";
            CarregarTarefas();
        }

        public void ConcluirTarefa(int id)
        {
            _repositorio.Concluir(id);
            _view.Mensagem = "Tarefa concluída.";
            CarregarTarefas();
        }

        public void RemoverTarefa(int id)
        {
            _repositorio.Remover(id);
            _view.Mensagem = "Tarefa removida.";
            CarregarTarefas();
        }
    }
}
