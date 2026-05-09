using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using TaskManagerMVP.Models;
using TaskManagerMVP.Presenters;

namespace TaskManagerMVP.Pages;

public class IndexModel : PageModel, ITarefaView
{
    private readonly ITarefaRepositorio _repositorio;

    public IndexModel(ITarefaRepositorio repositorio)
    {
        _repositorio = repositorio;
    }

    [BindProperty]
    public string NovaDescricao { get; set; } = string.Empty;

    public string Mensagem { get; set; } = string.Empty;

    public List<Tarefa> Tarefas { get; set; } = new();

    public void OnGet()
    {
        var presenter = new TarefaPresenter(this, _repositorio);
        presenter.CarregarTarefas();
    }

    public void OnPostAdicionar()
    {
        var presenter = new TarefaPresenter(this, _repositorio);
        presenter.AdicionarTarefa();
    }

    public void OnPostConcluir(int id)
    {
        var presenter = new TarefaPresenter(this, _repositorio);
        presenter.ConcluirTarefa(id);
    }

    public void OnPostRemover(int id)
    {
        var presenter = new TarefaPresenter(this, _repositorio);
        presenter.RemoverTarefa(id);
    }
}
