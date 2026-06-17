using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Data;
using SistemaAssiduidade.Models;

namespace SistemaAssiduidade.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Dashboard()
    {
        ViewBag.TotalProfessores = await _context.Professores.CountAsync(p => p.Ativo);
        ViewBag.TotalAlunos = await _context.Alunos.CountAsync(a => a.Ativo);
        ViewBag.TotalTurmas = await _context.Turmas.CountAsync();
        ViewBag.TotalCursos = await _context.Cursos.CountAsync();
        ViewBag.TotalDisciplinas = await _context.Disciplinas.CountAsync(d => d.Ativo);
        ViewBag.TotalClasses = await _context.Classes.CountAsync();
        ViewBag.TotalSuspensos = await _context.Alunos.CountAsync(a => a.Ativo && a.Suspenso);
        ViewBag.PresencasHoje = await _context.Presencas
            .Where(p => p.Data.Date == DateTime.Today)
            .Select(p => p.TurmaId)
            .Distinct()
            .CountAsync();
        return View();
    }

    // ==================== PROFESSORES ====================
    public async Task<IActionResult> Professores()
    {
        var professores = await _context.Professores.OrderBy(p => p.Nome).ToListAsync();
        return View(professores);
    }

    public IActionResult CriarProfessor() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarProfessor(CriarProfessorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (await _context.Professores.AnyAsync(p => p.Login == model.Login))
        {
            ModelState.AddModelError("Login", "Este login já está em uso.");
            return View(model);
        }

        _context.Professores.Add(new Professor
        {
            Nome = model.Nome,
            Login = model.Login,
            Email = model.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha),
            Ativo = true
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Professor '{model.Nome}' criado com sucesso!";
        return RedirectToAction(nameof(Professores));
    }

    public async Task<IActionResult> EditarProfessor(int id)
    {
        var prof = await _context.Professores.FindAsync(id);
        if (prof == null) return NotFound();
        return View(new EditarProfessorViewModel
        {
            Id = prof.Id, Nome = prof.Nome, Login = prof.Login,
            Email = prof.Email, Ativo = prof.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarProfessor(EditarProfessorViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var prof = await _context.Professores.FindAsync(model.Id);
        if (prof == null) return NotFound();

        if (await _context.Professores.AnyAsync(p => p.Login == model.Login && p.Id != model.Id))
        {
            ModelState.AddModelError("Login", "Este login já está em uso.");
            return View(model);
        }

        prof.Nome = model.Nome;
        prof.Login = model.Login;
        prof.Email = model.Email;
        prof.Ativo = model.Ativo;
        if (!string.IsNullOrWhiteSpace(model.NovaSenha))
            prof.SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.NovaSenha);

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Professor atualizado com sucesso!";
        return RedirectToAction(nameof(Professores));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirProfessor(int id)
    {
        var prof = await _context.Professores.FindAsync(id);
        if (prof == null) return NotFound();
        prof.Ativo = false;
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Professor desativado com sucesso!";
        return RedirectToAction(nameof(Professores));
    }

    // ==================== ALUNOS ====================
    public async Task<IActionResult> Alunos(string? busca, bool incluirSuspensos = true)
    {
        var query = _context.Alunos
            .Include(a => a.Turma).ThenInclude(t => t!.Curso)
            .Include(a => a.Classe).ThenInclude(c => c!.Curso)
            .Include(a => a.Fingerprint)
            .Where(a => a.Ativo)
            .AsQueryable();

        if (!incluirSuspensos)
            query = query.Where(a => !a.Suspenso);

        if (!string.IsNullOrWhiteSpace(busca))
            query = query.Where(a => a.Nome.Contains(busca) || a.Matricula.Contains(busca));

        ViewBag.Busca = busca;
        ViewBag.IncluirSuspensos = incluirSuspensos;
        return View(await query.OrderBy(a => a.Nome).ToListAsync());
    }

    private async Task<SelectList> GetClassesSelectList(int? selectedId = null)
    {
        var classes = await _context.Classes.Include(c => c.Curso).OrderBy(c => c.Numero).ToListAsync();
        var listaFormatada = classes.Select(c => new
        {
            Id = c.Id,
            Nome = c.Curso != null ? $"{c.Nome} — {c.Curso.Nome}" : c.Nome
        }).ToList();
        return new SelectList(listaFormatada, "Id", "Nome", selectedId);
    }

    public async Task<IActionResult> CriarAluno()
    {
        ViewBag.Turmas = new SelectList(
            await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Classes = await GetClassesSelectList();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarAluno(Aluno model)
    {
        ModelState.Remove("Turma");
        ModelState.Remove("Presencas");
        ModelState.Remove("Classe");
        ModelState.Remove("RegistrosAcesso");
        ModelState.Remove("Fingerprint");
        if (!ModelState.IsValid)
        {
            ViewBag.Turmas = new SelectList(
                await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Nome).ToListAsync(),
                "Id", "Nome", model.TurmaId);
            ViewBag.Classes = await GetClassesSelectList(model.ClasseId);
            return View(model);
        }

        if (await _context.Alunos.AnyAsync(a => a.Matricula == model.Matricula))
        {
            ModelState.AddModelError("Matricula", "Esta matrícula já está em uso.");
            ViewBag.Turmas = new SelectList(
                await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Nome).ToListAsync(),
                "Id", "Nome", model.TurmaId);
            ViewBag.Classes = await GetClassesSelectList(model.ClasseId);
            return View(model);
        }

        model.Ativo = true;
        _context.Alunos.Add(model);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Aluno '{model.Nome}' cadastrado com sucesso!";
        return RedirectToAction(nameof(Alunos));
    }

    public async Task<IActionResult> EditarAluno(int id)
    {
        var aluno = await _context.Alunos
            .Include(a => a.Fingerprint)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (aluno == null) return NotFound();

        ViewBag.Turmas = new SelectList(
            await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Nome).ToListAsync(),
            "Id", "Nome", aluno.TurmaId);
        ViewBag.Classes = await GetClassesSelectList(aluno.ClasseId);
        ViewBag.FingerprintNumero = aluno.Fingerprint?.Numero;
        return View(aluno);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarAluno(Aluno model, long? fingerprintNumero)
    {
        ModelState.Remove("Turma");
        ModelState.Remove("Presencas");
        ModelState.Remove("Classe");
        ModelState.Remove("RegistrosAcesso");
        ModelState.Remove("Fingerprint");
        if (!ModelState.IsValid)
        {
            ViewBag.Turmas = new SelectList(
                await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Nome).ToListAsync(),
                "Id", "Nome", model.TurmaId);
            ViewBag.Classes = await GetClassesSelectList(model.ClasseId);
            ViewBag.FingerprintNumero = fingerprintNumero;
            return View(model);
        }

        var aluno = await _context.Alunos
            .Include(a => a.Fingerprint)
            .FirstOrDefaultAsync(a => a.Id == model.Id);
        if (aluno == null) return NotFound();

        aluno.Nome = model.Nome;
        aluno.Matricula = model.Matricula;
        aluno.TurmaId = model.TurmaId;
        aluno.ClasseId = model.ClasseId;
        aluno.Ativo = model.Ativo;

        // Handle fingerprint
        if (fingerprintNumero.HasValue)
        {
            if (aluno.Fingerprint == null)
            {
                // Check if that fingerprint number already exists and is unlinked
                var existing = await _context.Fingerprints
                    .FirstOrDefaultAsync(f => f.Numero == fingerprintNumero.Value);
                if (existing != null)
                {
                    existing.AlunoId = aluno.Id;
                }
                else
                {
                    _context.Fingerprints.Add(new Fingerprint
                    {
                        Numero = fingerprintNumero.Value,
                        AlunoId = aluno.Id
                    });
                }
            }
            else
            {
                aluno.Fingerprint.Numero = fingerprintNumero.Value;
            }
        }

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Aluno atualizado com sucesso!";
        return RedirectToAction(nameof(Alunos));
    }

    // ==================== SUSPENSÃO ====================
    public async Task<IActionResult> SuspenderAluno(int id)
    {
        var aluno = await _context.Alunos.FindAsync(id);
        if (aluno == null || !aluno.Ativo) return NotFound();

        return View(new SuspenderAlunoViewModel
        {
            AlunoId = aluno.Id,
            AlunoNome = aluno.Nome,
            Matricula = aluno.Matricula
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SuspenderAluno(SuspenderAlunoViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var aluno = await _context.Alunos.FindAsync(model.AlunoId);
        if (aluno == null) return NotFound();

        aluno.Suspenso = true;
        aluno.DataSuspensao = DateTime.Now;
        aluno.MotivoSuspensao = model.Motivo;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Aluno '{aluno.Nome}' suspenso com sucesso.";
        return RedirectToAction(nameof(Alunos));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelarSuspensao(int id)
    {
        var aluno = await _context.Alunos.FindAsync(id);
        if (aluno == null) return NotFound();

        aluno.Suspenso = false;
        aluno.DataSuspensao = null;
        aluno.MotivoSuspensao = null;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Suspensão do aluno '{aluno.Nome}' cancelada com sucesso.";
        return RedirectToAction(nameof(Alunos));
    }

    // ==================== HISTÓRICO DO ALUNO ====================
    public async Task<IActionResult> HistoricoAluno(int id, DateTime? dataInicio, DateTime? dataFim)
    {
        var aluno = await _context.Alunos
            .Include(a => a.Turma).ThenInclude(t => t!.Curso)
            .Include(a => a.Classe)
            .Include(a => a.Fingerprint)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null) return NotFound();

        var inicio = dataInicio ?? DateTime.Today.AddDays(-30);
        var fim = dataFim ?? DateTime.Today;

        var presencas = await _context.Presencas
            .Include(p => p.Turma).ThenInclude(t => t!.Curso)
            .Include(p => p.Professor)
            .Where(p => p.AlunoId == id && p.Data.Date >= inicio.Date && p.Data.Date <= fim.Date)
            .OrderByDescending(p => p.Data)
            .ToListAsync();

        var registros = await _context.RegistrosAcesso
            .Where(r => r.AlunoId == id && r.Data.Date >= inicio.Date && r.Data.Date <= fim.Date)
            .OrderByDescending(r => r.HoraEntrada)
            .ToListAsync();

        var totalPresencas = presencas.Count(p => p.Presente);
        var totalFaltas = presencas.Count(p => !p.Presente);
        var totalAulas = presencas.Count;
        var percentual = totalAulas > 0 ? Math.Round((double)totalPresencas / totalAulas * 100, 1) : 0;

        return View(new HistoricoAlunoViewModel
        {
            Aluno = aluno,
            Fingerprint = aluno.Fingerprint,
            Presencas = presencas,
            RegistrosAcesso = registros,
            DataInicio = inicio,
            DataFim = fim,
            TotalAulas = totalAulas,
            TotalPresencas = totalPresencas,
            TotalFaltas = totalFaltas,
            PercentualPresenca = percentual
        });
    }

    // ==================== RELATÓRIO PDF ====================
    public async Task<IActionResult> RelatorioAlunoPdf(int id, DateTime? dataInicio, DateTime? dataFim)
    {
        var aluno = await _context.Alunos
            .Include(a => a.Turma).ThenInclude(t => t!.Curso)
            .Include(a => a.Classe)
            .Include(a => a.Fingerprint)
            .FirstOrDefaultAsync(a => a.Id == id);

        if (aluno == null) return NotFound();

        var inicio = dataInicio ?? DateTime.Today.AddDays(-30);
        var fim = dataFim ?? DateTime.Today;

        var presencas = await _context.Presencas
            .Include(p => p.Turma).ThenInclude(t => t!.Curso)
            .Include(p => p.Professor)
            .Where(p => p.AlunoId == id && p.Data.Date >= inicio.Date && p.Data.Date <= fim.Date)
            .OrderByDescending(p => p.Data)
            .ToListAsync();

        var registros = await _context.RegistrosAcesso
            .Where(r => r.AlunoId == id && r.Data.Date >= inicio.Date && r.Data.Date <= fim.Date)
            .OrderByDescending(r => r.HoraEntrada)
            .ToListAsync();

        var totalPresencas = presencas.Count(p => p.Presente);
        var totalFaltas = presencas.Count(p => !p.Presente);
        var totalAulas = presencas.Count;
        var percentual = totalAulas > 0 ? Math.Round((double)totalPresencas / totalAulas * 100, 1) : 0;

        var vm = new HistoricoAlunoViewModel
        {
            Aluno = aluno,
            Fingerprint = aluno.Fingerprint,
            Presencas = presencas,
            RegistrosAcesso = registros,
            DataInicio = inicio,
            DataFim = fim,
            TotalAulas = totalAulas,
            TotalPresencas = totalPresencas,
            TotalFaltas = totalFaltas,
            PercentualPresenca = percentual
        };

        return View(vm);
    }

    // ==================== REGISTROS DE ACESSO ====================
    public async Task<IActionResult> RegistrosAcesso(DateTime? data, int? alunoId)
    {
        var dataFiltro = data ?? DateTime.Today;

        var query = _context.RegistrosAcesso
            .Include(r => r.Aluno)
            .AsQueryable();

        query = query.Where(r => r.Data.Date == dataFiltro.Date);

        if (alunoId.HasValue)
            query = query.Where(r => r.AlunoId == alunoId.Value);

        var registros = await query.OrderByDescending(r => r.HoraEntrada).ToListAsync();

        ViewBag.Data = dataFiltro;
        ViewBag.AlunoId = alunoId;
        ViewBag.Alunos = new SelectList(
            await _context.Alunos.Where(a => a.Ativo).OrderBy(a => a.Nome).ToListAsync(),
            "Id", "Nome", alunoId);

        return View(registros);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarAcesso(RegistrarAcessoViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Erro"] = "Dados inválidos para registrar o acesso.";
            return RedirectToAction(nameof(RegistrosAcesso));
        }

        var aluno = await _context.Alunos.FindAsync(model.AlunoId);
        if (aluno == null)
        {
            TempData["Erro"] = "Aluno não encontrado.";
            return RedirectToAction(nameof(RegistrosAcesso));
        }

        _context.RegistrosAcesso.Add(new RegistroAcesso
        {
            AlunoId = model.AlunoId,
            FingerNumero = model.FingerNumero,
            HoraEntrada = model.HoraEntrada,
            Data = model.HoraEntrada.Date
        });
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = $"Entrada registrada para '{aluno.Nome}'.";
        return RedirectToAction(nameof(RegistrosAcesso));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RegistrarSaida(int id)
    {
        var registro = await _context.RegistrosAcesso.FindAsync(id);
        if (registro == null) return NotFound();

        registro.HoraSaida = DateTime.Now;
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Horário de saída registrado.";
        return RedirectToAction(nameof(RegistrosAcesso), new { data = registro.Data.ToString("yyyy-MM-dd") });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirRegistroAcesso(int id)
    {
        var registro = await _context.RegistrosAcesso.Include(r => r.Aluno).FirstOrDefaultAsync(r => r.Id == id);
        if (registro == null) return NotFound();

        _context.RegistrosAcesso.Remove(registro);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Registro de acesso removido.";
        return RedirectToAction(nameof(RegistrosAcesso), new { data = registro.Data.ToString("yyyy-MM-dd") });
    }

    // ==================== CLASSES ====================
    public async Task<IActionResult> Classes()
    {
        var classes = await _context.Classes
            .Include(c => c.Curso)
            .Include(c => c.Alunos)
            .Include(c => c.Turmas)
            .OrderBy(c => c.Numero)
            .ToListAsync();
        return View(classes);
    }

    public async Task<IActionResult> CriarClasse()
    {
        var numerosExistentesBasicos = await _context.Classes
            .Where(c => c.Numero <= 9)
            .Select(c => c.Numero)
            .ToListAsync();
        
        var disponiveis = Enumerable.Range(1, 9)
            .Where(n => !numerosExistentesBasicos.Contains(n))
            .ToList();

        disponiveis.AddRange(new[] { 10, 11, 12, 13 });

        ViewBag.ClassesDisponiveis = disponiveis.OrderBy(n => n).ToList();
        ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");
        return View(new CriarClasseViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarClasse(CriarClasseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var numsExistentes = await _context.Classes.Where(c => c.Numero <= 9).Select(c => c.Numero).ToListAsync();
            var disponiveis = Enumerable.Range(1, 9).Where(n => !numsExistentes.Contains(n)).ToList();
            disponiveis.AddRange(new[] { 10, 11, 12, 13 });
            ViewBag.ClassesDisponiveis = disponiveis.OrderBy(n => n).ToList();
            ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
            return View(model);
        }

        if (model.Numero < 10)
        {
            if (await _context.Classes.AnyAsync(c => c.Numero == model.Numero))
            {
                ModelState.AddModelError("Numero", $"A {Classe.GetNome(model.Numero)} já foi cadastrada.");
                var numsExistentes = await _context.Classes.Where(c => c.Numero <= 9).Select(c => c.Numero).ToListAsync();
                var disponiveis = Enumerable.Range(1, 9).Where(n => !numsExistentes.Contains(n)).ToList();
                disponiveis.AddRange(new[] { 10, 11, 12, 13 });
                ViewBag.ClassesDisponiveis = disponiveis.OrderBy(n => n).ToList();
                ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
                return View(model);
            }
        }
        else
        {
            if (await _context.Classes.AnyAsync(c => c.Numero == model.Numero && c.CursoId == model.CursoId))
            {
                ModelState.AddModelError("CursoId", $"A {Classe.GetNome(model.Numero)} para o curso selecionado já foi cadastrada.");
                var numsExistentes = await _context.Classes.Where(c => c.Numero <= 9).Select(c => c.Numero).ToListAsync();
                var disponiveis = Enumerable.Range(1, 9).Where(n => !numsExistentes.Contains(n)).ToList();
                disponiveis.AddRange(new[] { 10, 11, 12, 13 });
                ViewBag.ClassesDisponiveis = disponiveis.OrderBy(n => n).ToList();
                ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
                return View(model);
            }
        }

        _context.Classes.Add(new Classe
        {
            Numero = model.Numero,
            Nome = Classe.GetNome(model.Numero),
            CursoId = model.Numero >= 10 ? model.CursoId : null
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"{Classe.GetNome(model.Numero)} criada com sucesso!";
        return RedirectToAction(nameof(Classes));
    }

    public async Task<IActionResult> EditarClasse(int id)
    {
        var classe = await _context.Classes.FindAsync(id);
        if (classe == null) return NotFound();
        ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", classe.CursoId);
        return View(new EditarClasseViewModel { Id = classe.Id, Numero = classe.Numero, CursoId = classe.CursoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarClasse(EditarClasseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
            return View(model);
        }

        var classe = await _context.Classes.FindAsync(model.Id);
        if (classe == null) return NotFound();

        if (model.Numero < 10)
        {
            if (await _context.Classes.AnyAsync(c => c.Numero == model.Numero && c.Id != model.Id))
            {
                ModelState.AddModelError("Numero", $"A {Classe.GetNome(model.Numero)} já foi cadastrada.");
                ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
                return View(model);
            }
        }
        else
        {
            if (await _context.Classes.AnyAsync(c => c.Numero == model.Numero && c.CursoId == model.CursoId && c.Id != model.Id))
            {
                ModelState.AddModelError("CursoId", $"A {Classe.GetNome(model.Numero)} para o curso selecionado já foi cadastrada.");
                ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
                return View(model);
            }
        }

        classe.CursoId = model.Numero >= 10 ? model.CursoId : null;
        classe.Nome = Classe.GetNome(model.Numero);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"{classe.Nome} atualizada com sucesso!";
        return RedirectToAction(nameof(Classes));
    }

    // ==================== TURMAS ====================
    public async Task<IActionResult> Turmas()
    {
        var turmas = await _context.Turmas
            .Include(t => t.Curso)
            .Include(t => t.Classe)
            .Include(t => t.Alunos)
            .Include(t => t.ProfessorTurmas)
            .OrderBy(t => t.Classe != null ? t.Classe.Numero : 99)
            .ThenBy(t => t.Curso != null ? t.Curso.Nome : "")
            .ThenBy(t => t.Nome)
            .ToListAsync();
        return View(turmas);
    }

    private async Task LoadTurmaViewData(int? selectedClasseId = null, int? selectedCursoId = null)
    {
        var classes = await _context.Classes.Include(c => c.Curso).OrderBy(c => c.Numero).ToListAsync();
        var cursos = await _context.Cursos.OrderBy(c => c.Nome).ToListAsync();

        var classesFormatadas = classes.Select(c => new
        {
            Id = c.Id,
            Nome = c.Curso != null ? $"{c.Nome} — {c.Curso.Nome}" : c.Nome
        }).ToList();

        ViewBag.Classes = new SelectList(classesFormatadas, "Id", "Nome", selectedClasseId);
        ViewBag.Cursos = new SelectList(cursos, "Id", "Nome", selectedCursoId);

        ViewBag.ClassesJson = JsonSerializer.Serialize(
            classes.Select(c => new { c.Id, c.Numero, c.Nome, c.CursoId }));
        ViewBag.CursosJson = JsonSerializer.Serialize(
            cursos.Select(c => new { c.Id, c.Nome, Abreviacao = Curso.GetAbreviacao(c.Nome) }));
    }

    public async Task<IActionResult> DetalhesTurma(int id)
    {
        var turma = await _context.Turmas
            .Include(t => t.Curso)
            .Include(t => t.Classe)
            .Include(t => t.Alunos)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (turma == null) return NotFound();

        var atribuicoes = await _context.ProfessorTurmas
            .Include(pt => pt.Professor)
            .Include(pt => pt.Disciplina)
            .Where(pt => pt.TurmaId == id && pt.Data >= DateTime.Today.AddDays(-30))
            .OrderByDescending(pt => pt.Data)
            .ToListAsync();

        var disciplinas = await _context.Disciplinas
            .Include(d => d.Curso)
            .Where(d => d.Ativo && (d.CursoId == null || d.CursoId == turma.CursoId))
            .OrderBy(d => d.Nome)
            .ToListAsync();

        var totalPresencas = await _context.Presencas
            .Where(p => p.TurmaId == id)
            .Select(p => p.Data.Date)
            .Distinct()
            .CountAsync();

        return View(new DetalhesTurmaViewModel
        {
            Turma = turma,
            AtribuicoesRecentes = atribuicoes,
            Disciplinas = disciplinas,
            TotalPresencas = totalPresencas
        });
    }

    public async Task<IActionResult> CriarTurma()
    {
        await LoadTurmaViewData();
        return View(new CriarTurmaViewModel { AnoLetivo = DateTime.Now.Year });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarTurma(CriarTurmaViewModel model)
    {
        // Resolve the selected classe to check its number
        var classe = model.ClasseId > 0
            ? await _context.Classes.FindAsync(model.ClasseId)
            : null;

        if (classe == null)
            ModelState.AddModelError("ClasseId", "Classe inválida.");

        // For technical classes (10–13) the course is mandatory
        if (classe != null && classe.Numero >= 10 && !model.CursoId.HasValue)
            ModelState.AddModelError("CursoId", "Selecione o curso para classes de 10ª a 13ª.");

        if (!ModelState.IsValid)
        {
            await LoadTurmaViewData(model.ClasseId, model.CursoId);
            return View(model);
        }

        _context.Turmas.Add(new Turma
        {
            Nome = model.Nome,
            AnoLetivo = model.AnoLetivo,
            ClasseId = model.ClasseId,
            CursoId = classe!.Numero >= 10 ? model.CursoId : null
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Turma '{model.Nome}' criada com sucesso!";
        return RedirectToAction(nameof(Turmas));
    }

    public async Task<IActionResult> EditarTurma(int id)
    {
        var turma = await _context.Turmas
            .Include(t => t.Classe)
            .FirstOrDefaultAsync(t => t.Id == id);
        if (turma == null) return NotFound();

        await LoadTurmaViewData(turma.ClasseId, turma.CursoId);
        return View(new EditarTurmaViewModel
        {
            Id = turma.Id,
            ClasseId = turma.ClasseId ?? 0,
            ClasseNumero = turma.Classe?.Numero ?? 0,
            CursoId = turma.CursoId,
            Nome = turma.Nome,
            AnoLetivo = turma.AnoLetivo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarTurma(EditarTurmaViewModel model)
    {
        var classe = model.ClasseId > 0
            ? await _context.Classes.FindAsync(model.ClasseId)
            : null;

        if (classe == null)
            ModelState.AddModelError("ClasseId", "Classe inválida.");

        if (classe != null && classe.Numero >= 10 && !model.CursoId.HasValue)
            ModelState.AddModelError("CursoId", "Selecione o curso para classes de 10ª a 13ª.");

        if (!ModelState.IsValid)
        {
            await LoadTurmaViewData(model.ClasseId, model.CursoId);
            model.ClasseNumero = classe?.Numero ?? 0;
            return View(model);
        }

        var turma = await _context.Turmas.FindAsync(model.Id);
        if (turma == null) return NotFound();

        turma.Nome = model.Nome;
        turma.ClasseId = model.ClasseId;
        turma.CursoId = classe!.Numero >= 10 ? model.CursoId : null;
        turma.AnoLetivo = model.AnoLetivo;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Turma atualizada com sucesso!";
        return RedirectToAction(nameof(Turmas));
    }

    // ==================== DISCIPLINAS ====================
    public async Task<IActionResult> Disciplinas()
    {
        var disciplinas = await _context.Disciplinas
            .Include(d => d.Curso)
            .OrderBy(d => d.Nome)
            .ToListAsync();
        return View(disciplinas);
    }

    public async Task<IActionResult> CriarDisciplina()
    {
        ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarDisciplina(CriarDisciplinaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
            return View(model);
        }

        if (await _context.Disciplinas.AnyAsync(d => d.Nome == model.Nome && d.CursoId == model.CursoId))
        {
            ModelState.AddModelError("Nome", "Já existe uma disciplina com este nome para o curso selecionado.");
            ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
            return View(model);
        }

        _context.Disciplinas.Add(new Disciplina
        {
            Nome = model.Nome, Descricao = model.Descricao,
            CursoId = model.CursoId, Ativo = true
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Disciplina '{model.Nome}' criada com sucesso!";
        return RedirectToAction(nameof(Disciplinas));
    }

    public async Task<IActionResult> EditarDisciplina(int id)
    {
        var disc = await _context.Disciplinas.FindAsync(id);
        if (disc == null) return NotFound();
        ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", disc.CursoId);
        return View(new EditarDisciplinaViewModel
        {
            Id = disc.Id, Nome = disc.Nome, Descricao = disc.Descricao,
            CursoId = disc.CursoId, Ativo = disc.Ativo
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarDisciplina(EditarDisciplinaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Cursos = new SelectList(await _context.Cursos.OrderBy(c => c.Nome).ToListAsync(), "Id", "Nome", model.CursoId);
            return View(model);
        }

        var disc = await _context.Disciplinas.FindAsync(model.Id);
        if (disc == null) return NotFound();

        disc.Nome = model.Nome;
        disc.Descricao = model.Descricao;
        disc.CursoId = model.CursoId;
        disc.Ativo = model.Ativo;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Disciplina atualizada com sucesso!";
        return RedirectToAction(nameof(Disciplinas));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirDisciplina(int id)
    {
        var disc = await _context.Disciplinas.FindAsync(id);
        if (disc == null) return NotFound();
        disc.Ativo = false;
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Disciplina desativada com sucesso!";
        return RedirectToAction(nameof(Disciplinas));
    }

    // ==================== CURSOS ====================
    public async Task<IActionResult> Cursos()
    {
        var cursos = await _context.Cursos
            .Include(c => c.Turmas)
            .OrderBy(c => c.Nome)
            .ToListAsync();
        return View(cursos);
    }

    public IActionResult CriarCurso()
    {
        ViewBag.NomesDisponiveis = Curso.NomesPredefinidos;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarCurso(Curso model)
    {
        ModelState.Remove("Turmas");
        if (!ModelState.IsValid)
        {
            ViewBag.NomesDisponiveis = Curso.NomesPredefinidos;
            return View(model);
        }

        if (await _context.Cursos.AnyAsync(c => c.Nome == model.Nome))
        {
            ModelState.AddModelError("Nome", "Já existe um curso com este nome.");
            ViewBag.NomesDisponiveis = Curso.NomesPredefinidos;
            return View(model);
        }

        _context.Cursos.Add(model);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Curso '{model.Nome}' criado com sucesso!";
        return RedirectToAction(nameof(Cursos));
    }

    public async Task<IActionResult> EditarCurso(int id)
    {
        var curso = await _context.Cursos.FindAsync(id);
        if (curso == null) return NotFound();
        ViewBag.NomesDisponiveis = Curso.NomesPredefinidos;
        return View(curso);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditarCurso(Curso model)
    {
        ModelState.Remove("Turmas");
        if (!ModelState.IsValid)
        {
            ViewBag.NomesDisponiveis = Curso.NomesPredefinidos;
            return View(model);
        }

        var curso = await _context.Cursos.FindAsync(model.Id);
        if (curso == null) return NotFound();

        curso.Nome = model.Nome;
        curso.Descricao = model.Descricao;
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Curso atualizado com sucesso!";
        return RedirectToAction(nameof(Cursos));
    }

    // ==================== ADMINISTRADORES ====================
    public async Task<IActionResult> Administradores()
    {
        var admins = await _context.Administradores.OrderBy(a => a.Nome).ToListAsync();
        return View(admins);
    }

    public IActionResult CriarAdmin() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarAdmin(CriarAdminViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        if (await _context.Administradores.AnyAsync(a => a.Login == model.Login))
        {
            ModelState.AddModelError("Login", "Este login já está em uso.");
            return View(model);
        }

        _context.Administradores.Add(new Administrador
        {
            Nome = model.Nome,
            Login = model.Login,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(model.Senha)
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = $"Administrador '{model.Nome}' criado com sucesso!";
        return RedirectToAction(nameof(Administradores));
    }

    // ==================== ATRIBUIÇÃO PROFESSOR/TURMA ====================
    public async Task<IActionResult> AtribuirProfessor()
    {
        ViewBag.Professores = new SelectList(
            await _context.Professores.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Turmas = new SelectList(
            await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Curso!.Nome).ThenBy(t => t.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Disciplinas = new SelectList(
            await _context.Disciplinas.Where(d => d.Ativo).OrderBy(d => d.Nome).ToListAsync(), "Id", "Nome");
        ViewBag.Atribuicoes = await _context.ProfessorTurmas
            .Include(pt => pt.Professor)
            .Include(pt => pt.Turma).ThenInclude(t => t!.Curso)
            .Include(pt => pt.Disciplina)
            .Where(pt => pt.Data >= DateTime.Today.AddDays(-7))
            .OrderByDescending(pt => pt.Data)
            .ToListAsync();
        return View(new AtribuirProfessorTurmaViewModel { Data = DateTime.Today });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AtribuirProfessor(AtribuirProfessorTurmaViewModel model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Professores = new SelectList(
                await _context.Professores.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync(), "Id", "Nome", model.ProfessorId);
            ViewBag.Turmas = new SelectList(
                await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Curso!.Nome).ThenBy(t => t.Nome).ToListAsync(), "Id", "Nome", model.TurmaId);
            ViewBag.Disciplinas = new SelectList(
                await _context.Disciplinas.Where(d => d.Ativo).OrderBy(d => d.Nome).ToListAsync(), "Id", "Nome", model.DisciplinaId);
            ViewBag.Atribuicoes = await _context.ProfessorTurmas
                .Include(pt => pt.Professor)
                .Include(pt => pt.Turma).ThenInclude(t => t!.Curso)
                .Include(pt => pt.Disciplina)
                .Where(pt => pt.Data >= DateTime.Today.AddDays(-7))
                .OrderByDescending(pt => pt.Data)
                .ToListAsync();
            return View(model);
        }

        var existente = await _context.ProfessorTurmas
            .AnyAsync(pt => pt.ProfessorId == model.ProfessorId
                         && pt.TurmaId == model.TurmaId
                         && pt.DisciplinaId == model.DisciplinaId
                         && pt.Data.Date == model.Data.Date);

        if (existente)
        {
            TempData["Erro"] = "Esta atribuição já existe para a data selecionada.";
            return RedirectToAction(nameof(AtribuirProfessor));
        }

        _context.ProfessorTurmas.Add(new ProfessorTurma
        {
            ProfessorId = model.ProfessorId,
            TurmaId = model.TurmaId,
            DisciplinaId = model.DisciplinaId,
            Data = model.Data
        });
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Atribuição realizada com sucesso!";
        return RedirectToAction(nameof(AtribuirProfessor));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverAtribuicao(int id)
    {
        var pt = await _context.ProfessorTurmas.FindAsync(id);
        if (pt == null) return NotFound();

        if (pt.Data.Date < DateTime.Today)
        {
            TempData["Erro"] = "Não é possível remover atribuições de datas passadas.";
            return RedirectToAction(nameof(AtribuirProfessor));
        }

        _context.ProfessorTurmas.Remove(pt);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Atribuição removida com sucesso!";
        return RedirectToAction(nameof(AtribuirProfessor));
    }

    // ==================== RELATÓRIOS ====================
    public async Task<IActionResult> Relatorios()
    {
        var turmas = await _context.Turmas.Include(t => t.Curso).OrderBy(t => t.Curso!.Nome).ThenBy(t => t.Nome).ToListAsync();
        ViewBag.Turmas = new SelectList(turmas, "Id", "Nome");
        return View();
    }

    public async Task<IActionResult> RelatorioTurma(int turmaId, DateTime? dataInicio, DateTime? dataFim)
    {
        var inicio = dataInicio ?? DateTime.Today.AddDays(-30);
        var fim = dataFim ?? DateTime.Today;

        var presencas = await _context.Presencas
            .Include(p => p.Aluno)
            .Include(p => p.Professor)
            .Include(p => p.Turma).ThenInclude(t => t!.Curso)
            .Where(p => p.TurmaId == turmaId && p.Data.Date >= inicio.Date && p.Data.Date <= fim.Date)
            .OrderBy(p => p.Data).ThenBy(p => p.Aluno!.Nome)
            .ToListAsync();

        var turma = await _context.Turmas.Include(t => t.Curso).FirstOrDefaultAsync(t => t.Id == turmaId);
        ViewBag.Turma = turma;
        ViewBag.DataInicio = inicio;
        ViewBag.DataFim = fim;

        return View(presencas);
    }

    // ==================== HORÁRIOS SEMANAIS ====================
    public async Task<IActionResult> Horarios(int? turmaId)
    {
        var turmas = await _context.Turmas
            .Include(t => t.Curso)
            .Include(t => t.Classe)
            .OrderBy(t => t.Classe != null ? t.Classe.Numero : 99)
            .ThenBy(t => t.Nome)
            .ToListAsync();

        var listaFormatada = turmas.Select(t => new
        {
            Id = t.Id,
            Nome = t.Curso != null ? $"{t.Classe?.Nome} — {t.Curso.Nome} ({t.Nome})" : $"{t.Classe?.Nome} ({t.Nome})"
        }).ToList();

        ViewBag.Turmas = new SelectList(listaFormatada, "Id", "Nome", turmaId);

        List<HorarioSemanal> horarios = new List<HorarioSemanal>();

        if (turmaId.HasValue)
        {
            var queryResult = await _context.HorariosSemanais
                .Include(h => h.Disciplina)
                .Include(h => h.Professor)
                .Where(h => h.TurmaId == turmaId.Value)
                .ToListAsync();

            horarios = queryResult
                .OrderBy(h => h.DiaSemana)
                .ThenBy(h => h.HoraInicio)
                .ToList();

            ViewBag.SelectedTurma = await _context.Turmas
                .Include(t => t.Curso)
                .Include(t => t.Classe)
                .FirstOrDefaultAsync(t => t.Id == turmaId.Value);

            var turma = ViewBag.SelectedTurma as Turma;
            ViewBag.Disciplinas = new SelectList(
                await _context.Disciplinas
                    .Where(d => d.Ativo && (d.CursoId == null || d.CursoId == turma!.CursoId))
                    .OrderBy(d => d.Nome)
                    .ToListAsync(),
                "Id", "Nome");

            ViewBag.Professores = new SelectList(
                await _context.Professores.Where(p => p.Ativo).OrderBy(p => p.Nome).ToListAsync(),
                "Id", "Nome");
        }

        ViewBag.TurmaId = turmaId;
        return View(horarios);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CriarHorario(int turmaId, int disciplinaId, int? professorId, int diaSemana, string horaInicio, string horaFim)
    {
        if (!TimeSpan.TryParse(horaInicio, out var tInicio) || !TimeSpan.TryParse(horaFim, out var tFim))
        {
            TempData["Erro"] = "Horários inválidos.";
            return RedirectToAction(nameof(Horarios), new { turmaId });
        }

        if (tFim <= tInicio)
        {
            TempData["Erro"] = "A hora de fim deve ser após a hora de início.";
            return RedirectToAction(nameof(Horarios), new { turmaId });
        }

        // Verificar conflitos de horário na própria turma
        var conflito = await _context.HorariosSemanais
            .AnyAsync(h => h.TurmaId == turmaId && h.DiaSemana == diaSemana
                        && ((tInicio >= h.HoraInicio && tInicio < h.HoraFim)
                         || (tFim > h.HoraInicio && tFim <= h.HoraFim)
                         || (tInicio <= h.HoraInicio && tFim >= h.HoraFim)));

        if (conflito)
        {
            TempData["Erro"] = "Existe um conflito de horário para esta turma no dia selecionado.";
            return RedirectToAction(nameof(Horarios), new { turmaId });
        }

        // Verificar conflitos de horário do professor
        if (professorId.HasValue)
        {
            var conflitoProfessor = await _context.HorariosSemanais
                .AnyAsync(h => h.ProfessorId == professorId.Value && h.DiaSemana == diaSemana
                            && ((tInicio >= h.HoraInicio && tInicio < h.HoraFim)
                             || (tFim > h.HoraInicio && tFim <= h.HoraFim)
                             || (tInicio <= h.HoraInicio && tFim >= h.HoraFim)));

            if (conflitoProfessor)
            {
                TempData["Erro"] = "O professor selecionado já tem outra aula agendada neste mesmo horário.";
                return RedirectToAction(nameof(Horarios), new { turmaId });
            }
        }

        var novoHorario = new HorarioSemanal
        {
            TurmaId = turmaId,
            DisciplinaId = disciplinaId,
            ProfessorId = professorId,
            DiaSemana = diaSemana,
            HoraInicio = tInicio,
            HoraFim = tFim
        };

        _context.HorariosSemanais.Add(novoHorario);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Horário agendado com sucesso!";
        return RedirectToAction(nameof(Horarios), new { turmaId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ExcluirHorario(int id, int turmaId)
    {
        var horario = await _context.HorariosSemanais.FindAsync(id);
        if (horario != null)
        {
            _context.HorariosSemanais.Remove(horario);
            await _context.SaveChangesAsync();
            TempData["Sucesso"] = "Horário removido com sucesso!";
        }
        return RedirectToAction(nameof(Horarios), new { turmaId });
    }
}
