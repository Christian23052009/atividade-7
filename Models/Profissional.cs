using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_7_MVC.Models;

public class Profissional
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Especialidade { get; set; } = string.Empty;
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
}