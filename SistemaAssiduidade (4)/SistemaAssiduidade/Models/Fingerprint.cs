namespace SistemaAssiduidade.Models;

public class Fingerprint
{
    public int Id { get; set; }
    public long Numero { get; set; }

    public int? AlunoId { get; set; }
    public Aluno? Aluno { get; set; }
}
