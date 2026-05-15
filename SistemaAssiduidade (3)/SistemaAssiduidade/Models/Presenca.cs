using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Presenca
{
    public int Id { get; set; }

    [Required]
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    [Required]
    public int TurmaId { get; set; }
    public Turma? Turma { get; set; }

    [Required]
    public int ProfessorId { get; set; }
    public Professor? Professor { get; set; }

    [Required]
    [Display(Name = "Data")]
    public DateTime Data { get; set; } = DateTime.Today;

    [Display(Name = "Presente")]
    public bool Presente { get; set; } = true;

    [Display(Name = "Observação")]
    public string? Observacao { get; set; }
}
