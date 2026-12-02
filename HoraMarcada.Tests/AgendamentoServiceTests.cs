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
}