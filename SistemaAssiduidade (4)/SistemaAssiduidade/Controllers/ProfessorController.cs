using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Data;
using SistemaAssiduidade.Models;
using System.Security.Claims;

namespace SistemaAssiduidade.Controllers;

[Authorize(Roles = "Professor")]
public class ProfessorController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProfessorController(ApplicationDbContext context)
    {
        _context = context;
    }

    private int GetProfessorId()
    {
        return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    }

    public async Task<IActionResult> Dashboard()
    {
        var professorId = GetProfessorId();
        var hoje = DateTime.Today;

        var turmasHoje = await _context.ProfessorTurmas
            .Include(pt => pt.Turma).ThenInclude(t => t!.Curso)
            .Include(pt => pt.Turma).ThenInclude(t => t!.Classe)
            .Where(pt => pt.ProfessorId == professorId && pt.Data.Date == hoje)
            .ToListAsync();

        var turmasComPresenca = new List<(ProfessorTurma pt, bool jaMarcada, int totalAlunos)>();
        foreach (var pt in turmasHoje)
        {
            var jaMarcada = await _context.Presencas
                .AnyAsync(p => p.TurmaId == pt.TurmaId && p.Data.Date == hoje && p.ProfessorId == professorId);

            var totalAlunos = await _context.Alunos
                .CountAsync(a => a.TurmaId == pt.TurmaId && a.Ativo);

            turmasComPresenca.Add((pt, jaMarcada, totalAlunos));
        }

        ViewBag.TurmasHoje = turmasComPresenca;

        var totalFaltasRegistradas = await _context.Presencas
            .Where(p => p.ProfessorId == professorId && p.Data.Date == hoje && !p.Presente)
            .CountAsync();
        ViewBag.FaltasHoje = totalFaltasRegistradas;

        return View();
    }

    public async Task<IActionResult> MarcarPresenca(int turmaId)
    {
        var professorId = GetProfessorId();
        var hoje = DateTime.Today;

        var atribuicao = await _context.ProfessorTurmas
            .Include(pt => pt.Turma).ThenInclude(t => t!.Curso)
            .FirstOrDefaultAsync(pt => pt.ProfessorId == professorId
                                    && pt.TurmaId == turmaId
                                    && pt.Data.Date == hoje);

        if (atribuicao == null)
        {
            TempData["Erro"] = "Você não está atribuído a esta turma hoje.";
            return RedirectToAction(nameof(Dashboard));
        }

        var alunos = await _context.Alunos
            .Where(a => a.TurmaId == turmaId && a.Ativo)
            .OrderBy(a => a.Nome)
            .ToListAsync();

        var presencasExistentes = await _context.Presencas
            .Where(p => p.TurmaId == turmaId && p.Data.Date == hoje)
            .ToListAsync();

        var jaMarcada = presencasExistentes.Any();

        var model = new MarcarPresencaViewModel
        {
            TurmaId = turmaId,
            TurmaNome = atribuicao.Turma!.Nome,
            CursoNome = atribuicao.Turma.Curso?.Nome ?? "",
            Data = hoje,
            JaMarcada = jaMarcada,
            Alunos = alunos.Select(a =>
            {
                var p = presencasExistentes.FirstOrDefault(pr => pr.AlunoId == a.Id);
                return new PresencaAlunoItem
                {
                    AlunoId = a.Id,
                    AlunoNome = a.Nome,
                    Matricula = a.Matricula,
                    Presente = p?.Presente ?? true,
                    Observacao = p?.Observacao,
                    JaMarcada = p != null
                };
            }).ToList()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SalvarPresenca(int turmaId, List<int> presentesIds, List<string?> observacoes)
    {
        var professorId = GetProfessorId();
        var hoje = DateTime.Today;

        var atribuicao = await _context.ProfessorTurmas
            .FirstOrDefaultAsync(pt => pt.ProfessorId == professorId
                                    && pt.TurmaId == turmaId
                                    && pt.Data.Date == hoje);

        if (atribuicao == null)
        {
            TempData["Erro"] = "Você não está atribuído a esta turma hoje.";
            return RedirectToAction(nameof(Dashboard));
        }

        var jaMarcada = await _context.Presencas
            .AnyAsync(p => p.TurmaId == turmaId && p.Data.Date == hoje);

        if (jaMarcada)
        {
            TempData["Erro"] = "A presença desta turma já foi marcada hoje e não pode ser alterada.";
            return RedirectToAction(nameof(Dashboard));
        }

        var alunos = await _context.Alunos
            .Where(a => a.TurmaId == turmaId && a.Ativo)
            .OrderBy(a => a.Nome)
            .ToListAsync();

        var novasPresencas = alunos.Select((aluno, i) => new Presenca
        {
            AlunoId = aluno.Id,
            TurmaId = turmaId,
            ProfessorId = professorId,
            Data = hoje,
            Presente = presentesIds.Contains(aluno.Id),
            Observacao = i < observacoes.Count ? observacoes[i] : null
        }).ToList();

        _context.Presencas.AddRange(novasPresencas);
        await _context.SaveChangesAsync();

        var faltas = novasPresencas.Count(p => !p.Presente);
        TempData["Sucesso"] = $"Presença marcada! {novasPresencas.Count} alunos registrados, {faltas} falta(s).";
        return RedirectToAction(nameof(Dashboard));
    }

    public async Task<IActionResult> Historico(int? mes, int? ano)
    {
        var professorId = GetProfessorId();
        var mesRef = mes ?? DateTime.Today.Month;
        var anoRef = ano ?? DateTime.Today.Year;

        var presencas = await _context.Presencas
            .Include(p => p.Aluno)
            .Include(p => p.Turma).ThenInclude(t => t!.Curso)
            .Include(p => p.Turma).ThenInclude(t => t!.Classe)
            .Where(p => p.ProfessorId == professorId
                     && p.Data.Month == mesRef
                     && p.Data.Year == anoRef)
            .OrderByDescending(p => p.Data)
            .ThenBy(p => p.Aluno!.Nome)
            .ToListAsync();

        ViewBag.Mes = mesRef;
        ViewBag.Ano = anoRef;
        return View(presencas);
    }
}
