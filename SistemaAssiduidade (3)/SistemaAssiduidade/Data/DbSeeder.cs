using Microsoft.EntityFrameworkCore;
using SistemaAssiduidade.Models;

namespace SistemaAssiduidade.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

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
