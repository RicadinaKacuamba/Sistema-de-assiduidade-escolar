using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Models;

namespace SistemaAssiduidade.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        // Garantir atualização do índice de unicidade da classe em bases de dados existentes
        await context.Database.ExecuteSqlRawAsync("DROP INDEX IF EXISTS IX_Classes_Numero;");
        await context.Database.ExecuteSqlRawAsync("CREATE UNIQUE INDEX IF NOT EXISTS IX_Classes_Numero_CursoId ON Classes (Numero, CursoId);");

        // Criar tabela de horários semanais se não existir
        await context.Database.ExecuteSqlRawAsync(@"
            CREATE TABLE IF NOT EXISTS ""HorariosSemanais"" (
                ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                ""TurmaId"" INTEGER NOT NULL,
                ""DisciplinaId"" INTEGER NOT NULL,
                ""ProfessorId"" INTEGER NULL,
                ""DiaSemana"" INTEGER NOT NULL,
                ""HoraInicio"" TEXT NOT NULL,
                ""HoraFim"" TEXT NOT NULL,
                CONSTRAINT ""FK_HorariosSemanais_Turmas_TurmaId"" FOREIGN KEY (""TurmaId"") REFERENCES ""Turmas"" (""Id"") ON DELETE CASCADE,
                CONSTRAINT ""FK_HorariosSemanais_Disciplinas_DisciplinaId"" FOREIGN KEY (""DisciplinaId"") REFERENCES ""Disciplinas"" (""Id"") ON DELETE CASCADE,
                CONSTRAINT ""FK_HorariosSemanais_Professores_ProfessorId"" FOREIGN KEY (""ProfessorId"") REFERENCES ""Professores"" (""Id"") ON DELETE SET NULL
            );
        ");

        await context.Database.ExecuteSqlRawAsync(@"
            CREATE INDEX IF NOT EXISTS ""IX_HorariosSemanais_TurmaId"" ON ""HorariosSemanais"" (""TurmaId"");
        ");
        await context.Database.ExecuteSqlRawAsync(@"
            CREATE INDEX IF NOT EXISTS ""IX_HorariosSemanais_DisciplinaId"" ON ""HorariosSemanais"" (""DisciplinaId"");
        ");
        await context.Database.ExecuteSqlRawAsync(@"
            CREATE INDEX IF NOT EXISTS ""IX_HorariosSemanais_ProfessorId"" ON ""HorariosSemanais"" (""ProfessorId"");
        ");

        if (!await context.Administradores.AnyAsync())
        {
            context.Administradores.Add(new Administrador
            {
                Nome = "Administrador",
                Login = "admin",
                SenhaHash = BCrypt.Net.BCrypt.HashPassword("1234")
            });
            await context.SaveChangesAsync();
        }
    }
}
