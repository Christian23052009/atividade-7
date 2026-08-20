using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_7_MVC.Models;

public class Agendamento
{
    public int Id { get; set; }
    
    public DateTime DataHoraInicio { get; set; }
    public DateTime DataHoraFim { get; set; }

    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public int ServicoId { get; set; }
    public Servico Servico { get; set; } = null!;

    public int ProfissionalId { get; set; }
    public Profissional Profissional { get; set; } = null!;
}