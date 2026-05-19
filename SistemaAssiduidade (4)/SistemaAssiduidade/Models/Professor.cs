using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Professor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    [Display(Name = "E-mail")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    public string? Email { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    public ICollection<ProfessorTurma> ProfessorTurmas { get; set; } = new List<ProfessorTurma>();
    public ICollection<Presenca> Presencas { get; set; } = new List<Presenca>();
}
