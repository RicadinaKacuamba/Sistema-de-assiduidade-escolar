using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Turma
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Turma")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ano letivo é obrigatório")]
    [Display(Name = "Ano Letivo")]
    public int AnoLetivo { get; set; } = DateTime.Now.Year;

    [Required(ErrorMessage = "Curso é obrigatório")]
    [Display(Name = "Curso")]
    public int CursoId { get; set; }
    public Curso? Curso { get; set; }

    [Display(Name = "Classe")]
    public int? ClasseId { get; set; }
    public Classe? Classe { get; set; }

    public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
    public ICollection<ProfessorTurma> ProfessorTurmas { get; set; } = new List<ProfessorTurma>();
    public ICollection<Presenca> Presencas { get; set; } = new List<Presenca>();

    public static readonly string[] NomesPredefinidos = new[]
    {
        "1A", "1B", "1C",
        "2A", "2B", "2C",
        "3A", "3B", "3C"
    };
}
