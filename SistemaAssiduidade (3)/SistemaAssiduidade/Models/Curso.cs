using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Curso
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome do Curso")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }

    public ICollection<Turma> Turmas { get; set; } = new List<Turma>();

    public static readonly string[] NomesPredefinidos = new[]
    {
        "Informática",
        "Administração",
        "Enfermagem",
        "Mecânica Industrial",
        "Eletrotécnica",
        "Edificações",
        "Logística",
        "Segurança do Trabalho",
        "Contabilidade",
        "Recursos Humanos"
    };
}
