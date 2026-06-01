using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class RegistroAcesso
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    [Display(Name = "Nº Fingerprint")]
    public long FingerNumero { get; set; }

    [Display(Name = "Data")]
    public DateTime Data { get; set; }

    [Display(Name = "Hora de Entrada")]
    public DateTime HoraEntrada { get; set; }

    [Display(Name = "Hora de Saída")]
    public DateTime? HoraSaida { get; set; }
}
