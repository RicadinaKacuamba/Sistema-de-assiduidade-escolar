using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class ProfessorTurma
{
    public int Id { get; set; }

    [Required]
    public int ProfessorId { get; set; }
    public Professor? Professor { get; set; }

    [Required]
    public int TurmaId { get; set; }
    public Turma? Turma { get; set; }

    public int? DisciplinaId { get; set; }
    public Disciplina? Disciplina { get; set; }

    [Required]
    [Display(Name = "Data")]
    public DateTime Data { get; set; } = DateTime.Today;
}
