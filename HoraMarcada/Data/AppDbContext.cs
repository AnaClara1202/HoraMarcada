using Microsoft.EntityFrameworkCore;
using HoraMarcada.Models;

namespace HoraMarcada.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<Contato> Contatos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pessoa> Pessoas { get; set; }
        public DbSet<Filiado> Filiados { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Estabelecimento> Estabelecimentos { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<HorarioFuncionamento> HorariosFuncionamento { get; set; }
        public DbSet<Bloqueio> Bloqueios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(static entity =>
            {
                entity.Property(static u => u.Email)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasIndex(static u => u.Email)
                    .IsUnique();

                entity.Property(static u => u.Senha)
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(static u => u.Status)
                    .HasMaxLength(30)
                    .IsRequired();
            });

            modelBuilder.Entity<Pessoa>(static entity =>
            {
                entity.Property(static p => p.Nome)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(static p => p.Sobrenome)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(static p => p.CPF)
                    .HasMaxLength(14)
                    .IsRequired();

                entity.HasIndex(static p => p.CPF)
                    .IsUnique();

                entity.HasOne(static p => p.Usuario)
                    .WithOne(static u => u.Pessoa)
                    .HasForeignKey<Pessoa>(static p => p.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(static p => p.Endereco)
                    .WithMany()
                    .HasForeignKey(static p => p.EnderecoId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Estabelecimento>(static entity =>
            {
                entity.Property(static e => e.Nome)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.HasOne(static e => e.Endereco)
                    .WithMany()
                    .HasForeignKey(static e => e.EnderecoId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Contato>(static entity =>
            {
                entity.Property(static c => c.Celular)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(static c => c.TelefoneFixo).HasMaxLength(20);
                entity.Property(static c => c.Whatsapp).HasMaxLength(20);
                entity.Property(static c => c.Comercial).HasMaxLength(20);

                entity.HasOne(static c => c.Pessoa)
                    .WithMany(static p => p.Contatos)
                    .HasForeignKey(static c => c.PessoaId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(static c => c.Estabelecimento)
                    .WithMany(static e => e.Contatos)
                    .HasForeignKey(static c => c.EstabelecimentoId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Filiado>(static entity =>
            {
                entity.Property(static f => f.Nome)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(static f => f.Sobrenome)
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(static f => f.CPF)
                    .HasMaxLength(14)
                    .IsRequired(false);

                // No MySQL/MariaDB, índice UNIQUE em coluna NULL permite múltiplos NULLs
                entity.HasIndex(static f => f.CPF)
                    .IsUnique();

                entity.HasOne(static f => f.Pessoa)
                    .WithMany(static p => p.Filiados)
                    .HasForeignKey(static f => f.PessoaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Agendamento>(static entity =>
            {
                entity.Property(static a => a.NomeCliente).HasMaxLength(150).IsRequired();
                entity.Property(static a => a.Local).HasMaxLength(150).IsRequired();
                entity.Property(static a => a.Profissional).HasMaxLength(150).IsRequired();
                entity.Property(static a => a.TipoServico).HasMaxLength(150).IsRequired();

                entity.Property(static a => a.ValorServico).HasPrecision(18, 2);
                entity.Property(static a => a.TaxaReservaPercentual).HasPrecision(5, 2);
                entity.Property(static a => a.TaxaCancelamento).HasPrecision(18, 2);

                entity.HasOne(static a => a.Pessoa)
                    .WithMany(static p => p.Agendamentos)
                    .HasForeignKey(static a => a.PessoaId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(static a => a.Estabelecimento)
                    .WithMany()
                    .HasForeignKey(static a => a.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(static a => a.Servico)
                    .WithMany()
                    .HasForeignKey(static a => a.ServicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}