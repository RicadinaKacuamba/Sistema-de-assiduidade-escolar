using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class HorarioSemanal
{
    public int Id { get; set; }

    [Required]
    public int TurmaId { get; set; }
    public Turma? Turma { get; set; }

    [Required]
    public int DisciplinaId { get; set; }
    public Disciplina? Disciplina { get; set; }

    public int? ProfessorId { get; set; }
    public Professor? Professor { get; set; }

    [Required]
    [Range(1, 6, ErrorMessage = "O dia da semana deve ser de Segunda a Sábado")]
    public int DiaSemana { get; set; } // 1 = Segunda, 2 = Terça, 3 = Quarta, 4 = Quinta, 5 = Sexta, 6 = Sábado

    [Required]
    public TimeSpan HoraInicio { get; set; }

    [Required]
    public TimeSpan HoraFim { get; set; }
}
