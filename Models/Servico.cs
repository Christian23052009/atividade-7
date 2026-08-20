using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_7_MVC.Models;

public class Servico
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; } // Necessário para calcular fim do agendamento
    public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
}