using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class Classe
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Número da Classe")]
    [Range(1, 13, ErrorMessage = "A classe deve estar entre 1ª e 13ª")]
    public int Numero { get; set; }

    [Required]
    [Display(Name = "Classe")]
    [MaxLength(20)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Curso")]
    public int? CursoId { get; set; }
    public Curso? Curso { get; set; }

    public ICollection<Aluno> Alunos { get; set; } = new List<Aluno>();
    public ICollection<Turma> Turmas { get; set; } = new List<Turma>();

    public static string GetNome(int numero) =>
        numero switch
        {
            1 => "1ª Classe",
            2 => "2ª Classe",
            3 => "3ª Classe",
            4 => "4ª Classe",
            5 => "5ª Classe",
            6 => "6ª Classe",
            7 => "7ª Classe",
            8 => "8ª Classe",
            9 => "9ª Classe",
            10 => "10ª Classe",
            11 => "11ª Classe",
            12 => "12ª Classe",
            13 => "13ª Classe",
            _ => $"{numero}ª Classe"
        };

    public bool PodeVincularCurso => Numero >= 10;
}
