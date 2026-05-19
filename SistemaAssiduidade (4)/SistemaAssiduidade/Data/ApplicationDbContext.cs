using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Models;

namespace SistemaAssiduidade.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Administrador> Administradores { get; set; }
    public DbSet<Professor> Professores { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Classe> Classes { get; set; }
    public DbSet<Turma> Turmas { get; set; }
    public DbSet<Aluno> Alunos { get; set; }
    public DbSet<Presenca> Presencas { get; set; }
    public DbSet<ProfessorTurma> ProfessorTurmas { get; set; }
    public DbSet<Disciplina> Disciplinas { get; set; }
    public DbSet<Fingerprint> Fingerprints { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Presenca>()
            .HasIndex(p => new { p.AlunoId, p.Data })
            .IsUnique();

        modelBuilder.Entity<ProfessorTurma>()
            .HasIndex(pt => new { pt.ProfessorId, pt.TurmaId, pt.DisciplinaId, pt.Data })
            .IsUnique();

        modelBuilder.Entity<Classe>()
            .HasIndex(c => c.Numero)
            .IsUnique();

        // Presenca relations
        modelBuilder.Entity<Presenca>()
            .HasOne(p => p.Aluno)
            .WithMany(a => a.Presencas)
            .HasForeignKey(p => p.AlunoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Presenca>()
            .HasOne(p => p.Turma)
            .WithMany(t => t.Presencas)
            .HasForeignKey(p => p.TurmaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Presenca>()
            .HasOne(p => p.Professor)
            .WithMany(pr => pr.Presencas)
            .HasForeignKey(p => p.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        // ProfessorTurma relations
        modelBuilder.Entity<ProfessorTurma>()
            .HasOne(pt => pt.Professor)
            .WithMany(p => p.ProfessorTurmas)
            .HasForeignKey(pt => pt.ProfessorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProfessorTurma>()
            .HasOne(pt => pt.Turma)
            .WithMany(t => t.ProfessorTurmas)
            .HasForeignKey(pt => pt.TurmaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ProfessorTurma>()
            .HasOne(pt => pt.Disciplina)
            .WithMany(d => d.ProfessorTurmas)
            .HasForeignKey(pt => pt.DisciplinaId)
            .OnDelete(DeleteBehavior.SetNull);

        // Aluno relations
        modelBuilder.Entity<Aluno>()
            .HasOne(a => a.Turma)
            .WithMany(t => t.Alunos)
            .HasForeignKey(a => a.TurmaId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Aluno>()
            .HasOne(a => a.Classe)
            .WithMany(c => c.Alunos)
            .HasForeignKey(a => a.ClasseId)
            .OnDelete(DeleteBehavior.SetNull);

        // Turma relations
        modelBuilder.Entity<Turma>()
            .HasOne(t => t.Curso)
            .WithMany(c => c.Turmas)
            .HasForeignKey(t => t.CursoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Turma>()
            .HasOne(t => t.Classe)
            .WithMany(c => c.Turmas)
            .HasForeignKey(t => t.ClasseId)
            .OnDelete(DeleteBehavior.SetNull);

        // Classe-Curso relation (only classes 10-13 should link to courses - enforced in business logic)
        modelBuilder.Entity<Classe>()
            .HasOne(c => c.Curso)
            .WithMany()
            .HasForeignKey(c => c.CursoId)
            .OnDelete(DeleteBehavior.SetNull);

        // Disciplina-Curso relation
        modelBuilder.Entity<Disciplina>()
            .HasOne(d => d.Curso)
            .WithMany()
            .HasForeignKey(d => d.CursoId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
