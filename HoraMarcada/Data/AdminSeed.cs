using HoraMarcada.Helpers;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Data
{
    // Cria a conta de administrador ao iniciar o site, se ainda não existir nenhuma.
    // E-mail e senha vêm da configuração (Admin:Email e Admin:Senha), de preferência
    // pelo user-secrets, para a senha não ir para o GitHub:
    //   dotnet user-secrets set "Admin:Email" "admin@horamarcada.com"
    //   dotnet user-secrets set "Admin:Senha" "uma-senha-forte"
    public static class AdminSeed
    {
        public static async Task CriarAdminAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
            var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("AdminSeed");

            var email = config["Admin:Email"]?.Trim().ToLowerInvariant();
            var senha = config["Admin:Senha"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(senha))
            {
                logger.LogInformation("Admin:Email/Admin:Senha não configurados; nenhuma conta de admin foi criada.");
                return;
            }

            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            if (await context.Usuarios.AnyAsync(u => u.Tipo == TipoUsuario.Admin))
                return;

            if (await context.Usuarios.AnyAsync(u => u.Email == email))
            {
                logger.LogWarning("O e-mail {Email} já é de outra conta; o admin não foi criado.", email);
                return;
            }

            var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
            var admin = new Usuario
            {
                Email = email,
                DataCriacao = HorarioBrasil.Padrao.Agora,
                Status = "Ativo",
                Tipo = TipoUsuario.Admin
            };
            admin.Senha = hasher.HashPassword(admin, senha);

            context.Usuarios.Add(admin);
            await context.SaveChangesAsync();
            logger.LogInformation("Conta de admin criada: {Email}", email);
        }
    }
}
