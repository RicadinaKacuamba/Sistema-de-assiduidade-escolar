using System.ComponentModel.DataAnnotations;

namespace SistemaAssiduidade.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}

public class CriarProfessorViewModel
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    [MinLength(4, ErrorMessage = "A senha deve ter ao menos 4 caracteres")]
    public string Senha { get; set; } = string.Empty;

    [Display(Name = "E-mail")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    public string? Email { get; set; }
}

public class EditarProfessorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Display(Name = "Nova Senha (deixe em branco para manter)")]
    [DataType(DataType.Password)]
    [MinLength(4, ErrorMessage = "A senha deve ter ao menos 4 caracteres")]
    public string? NovaSenha { get; set; }

    [Display(Name = "E-mail")]
    [EmailAddress(ErrorMessage = "E-mail inválido")]
    public string? Email { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; }
}

public class CriarAdminViewModel
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome Completo")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Login é obrigatório")]
    [Display(Name = "Login")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [Display(Name = "Senha")]
    [DataType(DataType.Password)]
    [MinLength(4, ErrorMessage = "A senha deve ter ao menos 4 caracteres")]
    public string Senha { get; set; } = string.Empty;
}

public class CriarDisciplinaViewModel
{
    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome da Disciplina")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [MaxLength(255)]
    public string? Descricao { get; set; }

    [Display(Name = "Curso (opcional)")]
    public int? CursoId { get; set; }
}

public class EditarDisciplinaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [Display(Name = "Nome da Disciplina")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Descrição")]
    [MaxLength(255)]
    public string? Descricao { get; set; }

    [Display(Name = "Curso (opcional)")]
    public int? CursoId { get; set; }

    [Display(Name = "Ativa")]
    public bool Ativo { get; set; }
}

public class CriarTurmaViewModel
{
    [Required(ErrorMessage = "Classe é obrigatória")]
    [Display(Name = "Classe")]
    public int ClasseId { get; set; }

    [Display(Name = "Curso")]
    public int? CursoId { get; set; }

    [Required(ErrorMessage = "Nome da turma é obrigatório")]
    [Display(Name = "Turma")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ano letivo é obrigatório")]
    [Display(Name = "Ano Letivo")]
    public int AnoLetivo { get; set; } = DateTime.Now.Year;
}

public class EditarTurmaViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Classe é obrigatória")]
    [Display(Name = "Classe")]
    public int ClasseId { get; set; }

    public int ClasseNumero { get; set; }

    [Display(Name = "Curso")]
    public int? CursoId { get; set; }

    [Required(ErrorMessage = "Nome da turma é obrigatório")]
    [Display(Name = "Turma")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Ano letivo é obrigatório")]
    [Display(Name = "Ano Letivo")]
    public int AnoLetivo { get; set; } = DateTime.Now.Year;
}

public class CriarClasseViewModel
{
    [Required(ErrorMessage = "Número é obrigatório")]
    [Display(Name = "Classe")]
    [Range(1, 13, ErrorMessage = "A classe deve estar entre 1ª e 13ª")]
    public int Numero { get; set; }

    [Display(Name = "Curso (apenas para 10ª a 13ª classe)")]
    public int? CursoId { get; set; }
}

public class EditarClasseViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Número é obrigatório")]
    [Display(Name = "Classe")]
    [Range(1, 13, ErrorMessage = "A classe deve estar entre 1ª e 13ª")]
    public int Numero { get; set; }

    [Display(Name = "Curso (apenas para 10ª a 13ª classe)")]
    public int? CursoId { get; set; }
}

public class SuspenderAlunoViewModel
{
    public int AlunoId { get; set; }
    public string AlunoNome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;

    [Required(ErrorMessage = "O motivo da suspensão é obrigatório")]
    [Display(Name = "Motivo da Suspensão")]
    [MaxLength(500)]
    public string Motivo { get; set; } = string.Empty;
}

public class HistoricoAlunoViewModel
{
    public Aluno Aluno { get; set; } = null!;
    public Fingerprint? Fingerprint { get; set; }
    public List<Presenca> Presencas { get; set; } = new();
    public List<RegistroAcesso> RegistrosAcesso { get; set; } = new();
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int TotalAulas { get; set; }
    public int TotalPresencas { get; set; }
    public int TotalFaltas { get; set; }
    public double PercentualPresenca { get; set; }
}

public class RegistrarAcessoViewModel
{
    [Required(ErrorMessage = "Aluno é obrigatório")]
    [Display(Name = "Aluno")]
    public int AlunoId { get; set; }

    [Required(ErrorMessage = "Nº do fingerprint é obrigatório")]
    [Display(Name = "Nº Fingerprint")]
    public long FingerNumero { get; set; }

    [Required(ErrorMessage = "Hora de entrada é obrigatória")]
    [Display(Name = "Hora de Entrada")]
    public DateTime HoraEntrada { get; set; } = DateTime.Now;
}

public class MarcarPresencaViewModel
{
    public int TurmaId { get; set; }
    public string TurmaNome { get; set; } = string.Empty;
    public string CursoNome { get; set; } = string.Empty;
    public DateTime Data { get; set; }
    public List<PresencaAlunoItem> Alunos { get; set; } = new();
    public bool JaMarcada { get; set; }
}

public class PresencaAlunoItem
{
    public int AlunoId { get; set; }
    public string AlunoNome { get; set; } = string.Empty;
    public string Matricula { get; set; } = string.Empty;
    public bool Presente { get; set; } = true;
    public string? Observacao { get; set; }
    public bool JaMarcada { get; set; }
}

public class AtribuirProfessorTurmaViewModel
{
    [Required(ErrorMessage = "Professor é obrigatório")]
    [Display(Name = "Professor")]
    public int ProfessorId { get; set; }

    [Required(ErrorMessage = "Turma é obrigatória")]
    [Display(Name = "Turma")]
    public int TurmaId { get; set; }

    [Display(Name = "Disciplina (opcional)")]
    public int? DisciplinaId { get; set; }

    [Required(ErrorMessage = "Data é obrigatória")]
    [Display(Name = "Data")]
    [DataType(DataType.Date)]
    public DateTime Data { get; set; } = DateTime.Today;
}

public class DetalhesTurmaViewModel
{
    public Turma Turma { get; set; } = null!;
    public List<ProfessorTurma> AtribuicoesRecentes { get; set; } = new();
    public List<Disciplina> Disciplinas { get; set; } = new();
    public int TotalPresencas { get; set; }
}

public class RelatorioPresencaViewModel
{
    public Aluno? Aluno { get; set; }
    public List<Presenca> Presencas { get; set; } = new();
    public int TotalAulas { get; set; }
    public int TotalPresencas { get; set; }
    public int TotalFaltas { get; set; }
    public double PercentualPresenca { get; set; }
}
