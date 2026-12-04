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
        public DbSet<Empresa> Empresas { get; set; }
        public DbSet<Estabelecimento> Estabelecimentos { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Profissional> Profissionais { get; set; }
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

                // Usuários que já existem no banco viram "Cliente"
                entity.Property(static u => u.Tipo)
                    .HasDefaultValue(TipoUsuario.Cliente)
                    .HasSentinel((TipoUsuario)0);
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
                entity.Property(static a => a.TaxaCancelamentoCobrada).HasPrecision(18, 2);

                entity.HasOne(static a => a.Estabelecimento)
                    .WithMany()
                    .HasForeignKey(static a => a.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(static a => a.Servico)
                    .WithMany(static sv => sv.Agendamentos)
                    .HasForeignKey(static a => a.ServicoId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(static a => a.ProfissionalCadastrado)
                    .WithMany()
                    .HasForeignKey(static a => a.ProfissionalId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(static a => a.Pessoa)
                    .WithMany(static p => p.Agendamentos)
                    .HasForeignKey(static a => a.PessoaId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // ===== Lado da Empresa =====

            modelBuilder.Entity<Empresa>(static entity =>
            {
                entity.Property(static e => e.NomeFantasia).HasMaxLength(150).IsRequired();
                entity.Property(static e => e.RazaoSocial).HasMaxLength(200).IsRequired();
                entity.Property(static e => e.CNPJ).HasMaxLength(18).IsRequired();
                entity.Property(static e => e.Slug).HasMaxLength(160).IsRequired();

                entity.HasIndex(static e => e.CNPJ).IsUnique();
                entity.HasIndex(static e => e.Slug).IsUnique();

                // 1:1 com Usuario
                entity.HasOne(static e => e.Usuario)
                    .WithOne(static u => u.Empresa)
                    .HasForeignKey<Empresa>(static e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Estabelecimento>(static entity =>
            {
                entity.Property(static e => e.Nome).HasMaxLength(150).IsRequired();

                entity.HasOne(static e => e.Empresa)
                    .WithMany(static emp => emp.Estabelecimentos)
                    .HasForeignKey(static e => e.EmpresaId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(static e => e.Endereco)
                    .WithMany()
                    .HasForeignKey(static e => e.EnderecoId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Servico>(static entity =>
            {
                entity.Property(static sv => sv.Nome).HasMaxLength(150).IsRequired();
                entity.Property(static sv => sv.Valor).HasPrecision(18, 2);
                entity.Property(static sv => sv.TaxaReservaPercentual).HasPrecision(5, 2);
                entity.Property(static sv => sv.TaxaCancelamento).HasPrecision(18, 2);

                entity.HasOne(static sv => sv.Estabelecimento)
                    .WithMany(static e => e.Servicos)
                    .HasForeignKey(static sv => sv.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Profissional>(static entity =>
            {
                entity.Property(static p => p.Nome).HasMaxLength(150).IsRequired();
                entity.Property(static p => p.Especialidade).HasMaxLength(100);

                entity.HasOne(static p => p.Estabelecimento)
                    .WithMany(static e => e.Profissionais)
                    .HasForeignKey(static p => p.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<HorarioFuncionamento>(static entity =>
            {
                entity.ToTable("HorariosFuncionamento");

                entity.HasOne(static h => h.Estabelecimento)
                    .WithMany(static e => e.Horarios)
                    .HasForeignKey(static h => h.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Excluir o profissional apaga também os horários próprios dele
                entity.HasOne(static h => h.Profissional)
                    .WithMany(static p => p.Horarios)
                    .HasForeignKey(static h => h.ProfissionalId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Bloqueio>(static entity =>
            {
                entity.Property(static b => b.Motivo).HasMaxLength(200);

                entity.HasOne(static b => b.Estabelecimento)
                    .WithMany(static e => e.Bloqueios)
                    .HasForeignKey(static b => b.EstabelecimentoId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Excluir o profissional apaga também as folgas dele
                entity.HasOne(static b => b.Profissional)
                    .WithMany()
                    .HasForeignKey(static b => b.ProfissionalId)
                    .IsRequired(false)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}