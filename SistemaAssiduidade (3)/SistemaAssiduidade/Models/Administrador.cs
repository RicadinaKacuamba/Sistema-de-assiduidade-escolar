using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Administrador
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required]
    public string SenhaHash { get; set; } = string.Empty;
}
