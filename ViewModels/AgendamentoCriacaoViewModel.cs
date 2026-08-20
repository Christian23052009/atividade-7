using Microsoft.AspNetCore.Mvc.Rendering;

namespace Atividade_7_MVC.ViewModels;

public class AgendamentoCriacaoViewModel
{
    public int ClienteId { get; set; }
    public int ServicoId { get; set; }
    public int ProfissionalId { get; set; }
    public DateTime DataHoraInicio { get; set; } = DateTime.Now;

    public List<SelectListItem> ClientesDisponiveis { get; set; } = new();
    public List<SelectListItem> ServicosDisponiveis { get; set; } = new();
    public List<SelectListItem> ProfissionaisDisponiveis { get; set; } = new();
}