using Microsoft.EntityFrameworkCore;
using HoraMarcada.Models;

namespace HoraMarcada.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Essa é a tabela que nascerá no MySQL
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Contato> Contatos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Filiado> Filiados { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pessoa>(entity =>
            {
                entity.Property(p => p.Nome)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(p => p.Sobrenome)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(p => p.CPF)
                    .HasMaxLength(14)
                    .IsRequired();

                entity.HasIndex(p => p.CPF)
                    .IsUnique();

                entity.HasOne(p => p.Usuario)
                    .WithOne(u => u.Pessoa)
                    .HasForeignKey<Pessoa>(p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);

            });
        }

    }
}

