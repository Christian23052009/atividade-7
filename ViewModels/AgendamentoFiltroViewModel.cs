using Atividade_7_MVC.Models;

namespace Atividade_7_MVC.ViewModels;

public class AgendamentoFiltroViewModel
{
    public DateTime? DataFiltro { get; set; }
    public List<Agendamento> Agendamentos { get; set; } = new();
}