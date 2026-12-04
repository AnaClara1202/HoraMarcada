using HoraMarcada.Data;
using HoraMarcada.Models;
using HoraMarcada.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace HoraMarcada.Tests;

public class AgendamentoServiceTests
{
    private static IConfiguration CriarConfiguracao()
    {
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>())
            .Build();
    }

    private static AppDbContext CriarContexto()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);

        db.Estabelecimentos.Add(new Estabelecimento { Id = 1, Nome = "Unidade Centro" });
        db.Servicos.Add(new Servico
        {
            Id = 1,
            EstabelecimentoId = 1,
            Nome = "Corte Masculino",
            DuracaoMinutos = 30
        });

        for (int dia = 1; dia <= 6; dia++)
        {
            db.HorariosFuncionamento.Add(new HorarioFuncionamento
            {
                EstabelecimentoId = 1,
                DiaSemana = (DayOfWeek)dia,
                HoraAbertura = new TimeSpan(8, 0, 0),
                HoraFechamento = new TimeSpan(18, 0, 0)
            });
        }

        db.SaveChanges();
        return db;
    }

    private static DateTime ProximaSegundaAs(int hora, int minuto = 0)
    {
        var data = DateTime.Today.AddDays(1);
        while (data.DayOfWeek != DayOfWeek.Monday)
            data = data.AddDays(1);

        return data.AddHours(hora).AddMinutes(minuto);
    }

    [Fact]
    public async Task DeveBloquearConflitoDeHorarioNoMesmoEstabelecimento()
    {
        using var db = CriarContexto();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var inicio = ProximaSegundaAs(10, 0);

        var primeiro = new Agendamento
        {
            EstabelecimentoId = 1,
            ServicoId = 1,
            NomeCliente = "Cliente A",
            Local = "Unidade Centro",
            Profissional = "João",
            TipoServico = "Corte Masculino",
            DataHora = inicio
        };

        var r1 = await service.ValidarEPrepararAsync(primeiro);
        Assert.True(r1.Sucesso);
        db.Agendamentos.Add(primeiro);
        await db.SaveChangesAsync();

        var sobreposto = new Agendamento
        {
            EstabelecimentoId = 1,
            ServicoId = 1,
            NomeCliente = "Cliente B",
            Local = "Unidade Centro",
            Profissional = "João",
            TipoServico = "Corte Masculino",
            DataHora = inicio.AddMinutes(15)
        };

        var r2 = await service.ValidarEPrepararAsync(sobreposto);
        Assert.False(r2.Sucesso);
    }

    [Fact]
    public async Task DeveLiberarHorarioQuandoAgendamentoAnteriorForCancelado()
    {
        using var db = CriarContexto();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var inicio = ProximaSegundaAs(11, 0);

        var primeiro = new Agendamento
        {
            EstabelecimentoId = 1,
            ServicoId = 1,
            NomeCliente = "Cliente A",
            Local = "Unidade Centro",
            Profissional = "João",
            TipoServico = "Corte Masculino",
            DataHora = inicio
        };

        await service.ValidarEPrepararAsync(primeiro);
        db.Agendamentos.Add(primeiro);
        await db.SaveChangesAsync();

        var cancelamento = await service.CancelarAsync(primeiro.Id);
        Assert.True(cancelamento.Sucesso);

        var segundo = new Agendamento
        {
            EstabelecimentoId = 1,
            ServicoId = 1,
            NomeCliente = "Cliente B",
            Local = "Unidade Centro",
            Profissional = "João",
            TipoServico = "Corte Masculino",
            DataHora = inicio
        };

        var r2 = await service.ValidarEPrepararAsync(segundo);
        Assert.True(r2.Sucesso);
    }

    [Fact]
    public async Task HorariosLivresNaoDeveIncluirSlotJaOcupado()
    {
        using var db = CriarContexto();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var inicio = ProximaSegundaAs(9, 0);

        var agendamento = new Agendamento
        {
            EstabelecimentoId = 1,
            ServicoId = 1,
            NomeCliente = "Cliente A",
            Local = "Unidade Centro",
            Profissional = "João",
            TipoServico = "Corte Masculino",
            DataHora = inicio
        };

        await service.ValidarEPrepararAsync(agendamento);
        db.Agendamentos.Add(agendamento);
        await db.SaveChangesAsync();

        var livres = await service.ObterHorariosLivresAsync(1, 1, inicio.Date);

        Assert.DoesNotContain(inicio, livres);
        Assert.Contains(inicio.AddMinutes(30), livres);
    }

    // ===== Profissionais =====

    // Ana segue o horário do estabelecimento (08-18); Bruno só atende segunda das 13 às 17.
    private static AppDbContext CriarContextoComProfissionais()
    {
        var db = CriarContexto();

        db.Profissionais.Add(new Profissional { Id = 1, EstabelecimentoId = 1, Nome = "Ana" });
        db.Profissionais.Add(new Profissional { Id = 2, EstabelecimentoId = 1, Nome = "Bruno" });
        db.HorariosFuncionamento.Add(new HorarioFuncionamento
        {
            EstabelecimentoId = 1,
            ProfissionalId = 2,
            DiaSemana = DayOfWeek.Monday,
            HoraAbertura = new TimeSpan(13, 0, 0),
            HoraFechamento = new TimeSpan(17, 0, 0)
        });

        db.SaveChanges();
        return db;
    }

    private static Agendamento NovoAgendamento(int? profissionalId, DateTime inicio) => new()
    {
        EstabelecimentoId = 1,
        ServicoId = 1,
        ProfissionalId = profissionalId,
        NomeCliente = "Cliente",
        DataHora = inicio
    };

    [Fact]
    public async Task DeveExigirProfissionalQuandoEstabelecimentoTemProfissionais()
    {
        using var db = CriarContextoComProfissionais();
        var service = new AgendamentoService(db, CriarConfiguracao());

        var r = await service.ValidarEPrepararAsync(NovoAgendamento(null, ProximaSegundaAs(10)));

        Assert.False(r.Sucesso);
    }

    [Fact]
    public async Task DevePreencherNomeDoProfissionalCadastrado()
    {
        using var db = CriarContextoComProfissionais();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var agendamento = NovoAgendamento(1, ProximaSegundaAs(10));

        var r = await service.ValidarEPrepararAsync(agendamento);

        Assert.True(r.Sucesso);
        Assert.Equal("Ana", agendamento.Profissional);
    }

    [Fact]
    public async Task ProfissionalComHorarioProprioSoAtendeNoHorarioDele()
    {
        using var db = CriarContextoComProfissionais();
        var service = new AgendamentoService(db, CriarConfiguracao());

        // 10h está dentro do horário do estabelecimento, mas fora do horário do Bruno
        var foraDoHorario = await service.ValidarEPrepararAsync(NovoAgendamento(2, ProximaSegundaAs(10)));
        var dentroDoHorario = await service.ValidarEPrepararAsync(NovoAgendamento(2, ProximaSegundaAs(14)));

        Assert.False(foraDoHorario.Sucesso);
        Assert.True(dentroDoHorario.Sucesso);
    }

    [Fact]
    public async Task ProfissionaisDiferentesPodemAtenderNoMesmoHorario()
    {
        using var db = CriarContextoComProfissionais();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var inicio = ProximaSegundaAs(14);

        var daAna = NovoAgendamento(1, inicio);
        Assert.True((await service.SalvarAsync(daAna)).Sucesso);

        var doBruno = await service.ValidarEPrepararAsync(NovoAgendamento(2, inicio));
        var outroDaAna = await service.ValidarEPrepararAsync(NovoAgendamento(1, inicio.AddMinutes(15)));

        Assert.True(doBruno.Sucesso);
        Assert.False(outroDaAna.Sucesso);
    }

    [Fact]
    public async Task HorariosLivresUsaOHorarioDoProfissional()
    {
        using var db = CriarContextoComProfissionais();
        var service = new AgendamentoService(db, CriarConfiguracao());
        var dia = ProximaSegundaAs(0);

        var livresBruno = await service.ObterHorariosLivresAsync(1, 1, dia, profissionalId: 2);
        var livresAna = await service.ObterHorariosLivresAsync(1, 1, dia, profissionalId: 1);
        var semProfissional = await service.ObterHorariosLivresAsync(1, 1, dia);

        Assert.Equal(dia.AddHours(13), livresBruno.First());
        Assert.Equal(dia.AddHours(16).AddMinutes(30), livresBruno.Last());
        Assert.Equal(dia.AddHours(8), livresAna.First());
        Assert.Empty(semProfissional);
    }
}