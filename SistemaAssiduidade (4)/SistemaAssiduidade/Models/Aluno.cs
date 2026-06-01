using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Aluno
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Matrícula é obrigatória")]
    [Display(Name = "Matrícula")]
    public string Matricula { get; set; } = string.Empty;

    [Display(Name = "Turma")]
    public int? TurmaId { get; set; }
    public Turma? Turma { get; set; }

    [Display(Name = "Classe")]
    public int? ClasseId { get; set; }
    public Classe? Classe { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Suspenso")]
    public bool Suspenso { get; set; } = false;

    [Display(Name = "Data da Suspensão")]
    public DateTime? DataSuspensao { get; set; }

    [Display(Name = "Motivo da Suspensão")]
    [MaxLength(500)]
    public string? MotivoSuspensao { get; set; }

    public ICollection<Presenca> Presencas { get; set; } = new List<Presenca>();
    public ICollection<RegistroAcesso> RegistrosAcesso { get; set; } = new List<RegistroAcesso>();
    public Fingerprint? Fingerprint { get; set; }
}
