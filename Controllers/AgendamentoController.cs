using Atividade_7_MVC.Models;
using Atividade_7_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaAgendamentos.Data;

namespace Atividade_7_MVC.Controllers;

public class AgendamentosController : Controller
{
    private readonly AppDbContext _context;

    public AgendamentosController(AppDbContext context)
    {
        _context = context;
    }

    // GET: Agendamentos (Consulta com Filtro por Data)
    public async Task<IActionResult> Index(DateTime? dataFiltro)
    {
        var query = _context.Agendamentos
            .Include(a => a.Cliente)
            .Include(a => a.Servico)
            .Include(a => a.Profissional)
            .AsQueryable();

        if (dataFiltro.HasValue)
        {
            query = query.Where(a => a.DataHoraInicio.Date == dataFiltro.Value.Date);
        }

        var model = new AgendamentoFiltroViewModel
        {
            DataFiltro = dataFiltro,
            Agendamentos = await query.OrderBy(a => a.DataHoraInicio).ToListAsync()
        };

        return View(model);
    }

    // GET: Agendamentos/Criar
    public async Task<IActionResult> Criar()
    {
        var model = new AgendamentoCriacaoViewModel
        {
            ClientesDisponiveis = await _context.Clientes
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome }).ToListAsync(),
            ServicosDisponiveis = await _context.Servicos
                .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = $"{s.Nome} ({s.DuracaoMinutos} min)" }).ToListAsync(),
            ProfissionaisDisponiveis = await _context.Profissionais
                .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Nome} - {p.Especialidade}" }).ToListAsync()
        };

        return View(model);
    }

    // POST: Agendamentos/Criar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(AgendamentoCriacaoViewModel model)
    {
        var servico = await _context.Servicos.FindAsync(model.ServicoId);

        if (servico == null)
        {
            ModelState.AddModelError("", "Serviço inválido.");
        }
        else
        {
            // Calcula o horário final baseado na duração do serviço
            var inicio = model.DataHoraInicio;
            var fim = inicio.AddMinutes(servico.DuracaoMinutos);

            // VALIDAÇÃO: Impede dois agendamentos no mesmo horário para o mesmo profissional
            bool conflito = await _context.Agendamentos.AnyAsync(a =>
                a.ProfissionalId == model.ProfissionalId &&
                a.DataHoraInicio < fim && 
                a.DataHoraFim > inicio
            );

            if (conflito)
            {
                ModelState.AddModelError("", "O profissional escolhido já possui um agendamento nesse horário.");
            }

            if (ModelState.IsValid)
            {
                var agendamento = new Agendamento
                {
                    ClienteId = model.ClienteId,
                    ServicoId = model.ServicoId,
                    ProfissionalId = model.ProfissionalId,
                    DataHoraInicio = inicio,
                    DataHoraFim = fim
                };

                _context.Agendamentos.Add(agendamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }

        // Recarrega as listas em caso de erro
        model.ClientesDisponiveis = await _context.Clientes
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Nome }).ToListAsync();
        model.ServicosDisponiveis = await _context.Servicos
            .Select(s => new SelectListItem { Value = s.Id.ToString(), Text = $"{s.Nome} ({s.DuracaoMinutos} min)" }).ToListAsync();
        model.ProfissionaisDisponiveis = await _context.Profissionais
            .Select(p => new SelectListItem { Value = p.Id.ToString(), Text = $"{p.Nome} - {p.Especialidade}" }).ToListAsync();

        return View(model);
    }
}