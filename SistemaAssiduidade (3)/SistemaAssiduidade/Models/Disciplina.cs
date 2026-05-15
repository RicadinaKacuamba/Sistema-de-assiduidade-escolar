using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Disciplina
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome da Disciplina")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [MaxLength(255)]
    public string? Descricao { get; set; }

    [Display(Name = "Curso")]
    public int? CursoId { get; set; }
    public Curso? Curso { get; set; }

    [Display(Name = "Ativa")]
    public bool Ativo { get; set; } = true;

    public ICollection<ProfessorTurma> ProfessorTurmas { get; set; } = new List<ProfessorTurma>();
}
