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
        "Recursos Humanos",
        "Ciências Económicas e Jurídicas",
        "Química Industrial",
        "Construção Civil",
        "Electrónica"
    };

    /// <summary>
    /// Gera abreviação do curso para nomenclatura de turmas.
    /// Uma palavra: 3 primeiras letras (Informática → INF).
    /// Várias palavras: inicial de cada palavra significativa (Mecânica Industrial → MI, Ciências Económicas e Jurídicas → CEJ).
    /// </summary>
    public static string GetAbreviacao(string nome)
    {
        var stopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "de", "do", "da", "dos", "das", "e", "em", "a", "o", "as", "os",
            "por", "para", "no", "na", "nos", "nas", "ao", "aos"
        };

        var words = nome
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(w => !stopWords.Contains(w))
            .ToArray();

        if (words.Length == 0)
            return nome.Substring(0, Math.Min(3, nome.Length)).ToUpper();

        if (words.Length == 1)
            return words[0].Length >= 3 ? words[0][..3].ToUpper() : words[0].ToUpper();

        return string.Concat(words.Select(w => char.ToUpper(w[0])));
    }
}
