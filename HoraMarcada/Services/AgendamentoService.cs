using HoraMarcada.Data;
using HoraMarcada.Helpers;
using HoraMarcada.Models;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Services
{
    public class AgendamentoService
    {
        private readonly AppDbContext _context;
        private readonly int _antecedenciaMinimaHoras;
        private readonly int _intervaloGradeMinutos;
        private readonly HorarioBrasil _horario;

        public AgendamentoService(AppDbContext context, IConfiguration configuration, HorarioBrasil? horario = null)
        {
            _context = context;
            _horario = horario ?? HorarioBrasil.Padrao;
            _antecedenciaMinimaHoras = configuration.GetValue<int>(
                "Agendamento:AntecedenciaMinimaCancelamentoHoras", 2);
            // De quanto em quanto tempo os horários livres começam (08:00, 08:15, 08:30...)
            _intervaloGradeMinutos = Math.Max(5, configuration.GetValue<int>(
                "Agendamento:IntervaloGradeMinutos", 15));
        }

        /// <summary>Horas de antecedência para cancelar sem pagar a taxa de cancelamento.</summary>
        public int AntecedenciaMinimaHoras => _antecedenciaMinimaHoras;

        /// <summary>
        /// Cancelar agora gera taxa? Sim quando falta menos que a antecedência mínima
        /// e o serviço tem taxa de cancelamento.
        /// </summary>
        public bool CancelamentoGeraTaxa(Agendamento agendamento) =>
            agendamento.TaxaCancelamento > 0 &&
            _horario.Agora > agendamento.DataHora.AddHours(-_antecedenciaMinimaHoras);

        /// <summary>
        /// Valida todas as regras de criação/edição:
        /// - Regra 1: Conflito de horário para o mesmo profissional (ignora cancelados e o próprio ID na edição)
        /// - Regra 2: Data no passado
        /// - Regra 3: Horário de funcionamento (todos os intervalos do dia) e bloqueios
        /// - Regra 5: Status inicial (Pendente)
        /// - Regra 6: Cálculo automático de DataHoraFim
        /// - Validação de vínculo entre Serviço (ativo) e Estabelecimento
        /// - Valores e taxas derivados sempre do Serviço no banco
        /// </summary>
        public async Task<(bool Sucesso, string? Erro)> ValidarEPrepararAsync(Agendamento agendamento)
        {
            // Regra 2: Bloqueia agendamento no passado
            if (agendamento.DataHora <= _horario.Agora)
                return (false, "Não é possível agendar em uma data ou horário no passado.");

            // Valida se estabelecimento e serviço foram informados
            if (!agendamento.EstabelecimentoId.HasValue)
                return (false, "Selecione um estabelecimento válido.");

            if (!agendamento.ServicoId.HasValue)
                return (false, "Selecione um serviço válido.");

            var estabelecimentoId = agendamento.EstabelecimentoId.Value;
            var servicoId = agendamento.ServicoId.Value;

            var estabelecimento = await _context.Estabelecimentos.FindAsync(estabelecimentoId);
            if (estabelecimento == null)
                return (false, "Estabelecimento inválido.");

            // Valida serviço existente, com duração válida, ativo e vinculado ao estabelecimento escolhido
            var servico = await _context.Servicos.FindAsync(servicoId);
            if (servico == null || servico.DuracaoMinutos <= 0)
                return (false, "Serviço inválido ou sem duração configurada.");

            if (!servico.Ativo)
                return (false, "O serviço selecionado está inativo.");

            if (servico.EstabelecimentoId != estabelecimentoId)
                return (false, "O serviço selecionado não pertence ao estabelecimento escolhido.");

            // Profissional: se o estabelecimento tem profissionais ativos, o cliente precisa escolher um deles
            var temProfissionais = await _context.Profissionais
                .AnyAsync(p => p.EstabelecimentoId == estabelecimentoId && p.Ativo);

            if (agendamento.ProfissionalId.HasValue)
            {
                var profissionalEscolhido = await _context.Profissionais.FindAsync(agendamento.ProfissionalId.Value);
                if (profissionalEscolhido == null || profissionalEscolhido.EstabelecimentoId != estabelecimentoId)
                    return (false, "O profissional selecionado não trabalha no estabelecimento escolhido.");

                if (!profissionalEscolhido.Ativo)
                    return (false, "O profissional selecionado não está mais atendendo.");

                agendamento.Profissional = profissionalEscolhido.Nome;
            }
            else if (temProfissionais)
            {
                return (false, "Selecione o profissional.");
            }
            else
            {
                // Estabelecimento sem profissionais cadastrados: a agenda é uma só
                agendamento.Profissional = (agendamento.Profissional ?? string.Empty).Trim();
            }

            // Preenche os snapshots e valores financeiros sempre a partir das entidades no banco
            agendamento.Local = estabelecimento.Nome;
            agendamento.TipoServico = servico.Nome;
            agendamento.ValorServico = servico.Valor;
            agendamento.TaxaReservaPercentual = servico.TaxaReservaPercentual;
            agendamento.TaxaCancelamento = servico.TaxaCancelamento;

            // Regra 6: Calcula DataHoraFim usando a duração do serviço
            agendamento.DataHoraFim = agendamento.DataHora.AddMinutes(servico.DuracaoMinutos);

            // Garante que o atendimento não vire a madrugada para o dia seguinte
            if (agendamento.DataHoraFim.Date != agendamento.DataHora.Date)
                return (false, "O atendimento ultrapassa o limite do dia de funcionamento.");

            // Regra 3a: Carrega TODOS os intervalos de funcionamento do dia (ex.: manhã e tarde)
            var diaSemana = agendamento.DataHora.DayOfWeek;
            var horaInicio = agendamento.DataHora.TimeOfDay;
            var horaFim = agendamento.DataHoraFim.TimeOfDay;

            // (do profissional, se ele tiver horário próprio; senão, do estabelecimento)
            var (intervalos, horarioProprio) = await CarregarIntervalosAsync(
                estabelecimentoId, agendamento.ProfissionalId, diaSemana);

            var dentroDeAlgumIntervalo = intervalos.Any(h =>
                horaInicio >= h.HoraAbertura && horaFim <= h.HoraFechamento);

            if (!dentroDeAlgumIntervalo)
                return (false, horarioProprio
                    ? "O horário escolhido está fora do horário de atendimento deste profissional."
                    : "O horário escolhido está fora do horário de funcionamento do estabelecimento.");

            // Regra 3b: Verifica se há Bloqueio no período (do estabelecimento ou folga do profissional)
            var bloqueio = await _context.Bloqueios
                .AsNoTracking()
                .Where(b => b.EstabelecimentoId == estabelecimentoId &&
                            (b.ProfissionalId == null || b.ProfissionalId == agendamento.ProfissionalId) &&
                            b.DataHoraInicio < agendamento.DataHoraFim &&
                            b.DataHoraFim > agendamento.DataHora)
                .FirstOrDefaultAsync();

            if (bloqueio != null)
                return (false, bloqueio.ProfissionalId == null
                    ? "O estabelecimento possui um bloqueio neste período."
                    : "O profissional está de folga neste período.");

            // Regra 1: Verifica conflito de horário com o MESMO profissional no mesmo
            // estabelecimento (ignorando Cancelados). Profissionais diferentes podem
            // atender no mesmo horário. Sem profissional cadastrado, a agenda do estabelecimento é única.
            var profissionalId = agendamento.ProfissionalId;

            var existeConflito = await _context.Agendamentos.AnyAsync(a =>
                a.Id != agendamento.Id &&
                a.EstabelecimentoId == estabelecimentoId &&
                a.ProfissionalId == profissionalId &&
                a.Status != StatusAgendamento.Cancelado &&
                a.DataHora < agendamento.DataHoraFim &&
                a.DataHoraFim > agendamento.DataHora);

            if (existeConflito)
                return (false, "Este profissional já tem um agendamento ativo que conflita com este horário.");

            // Regra 5: Garante status inicial Pendente em novos agendamentos
            if (agendamento.Id == 0)
                agendamento.Status = StatusAgendamento.Pendente;

            return (true, null);
        }

        /// <summary>
        /// Valida e grava o agendamento de forma atômica: trava a linha do estabelecimento
        /// (SELECT ... FOR UPDATE) até o fim da transação, para que duas pessoas
        /// não consigam reservar o mesmo horário ao mesmo tempo.
        /// Use no lugar de chamar ValidarEPrepararAsync + SaveChanges separados.
        /// </summary>
        public async Task<(bool Sucesso, string? Erro)> SalvarAsync(Agendamento agendamento, bool validar = true)
        {
            var relacional = _context.Database.IsRelational();
            await using var transacao = relacional
                ? await _context.Database.BeginTransactionAsync()
                : null;

            if (relacional && agendamento.EstabelecimentoId.HasValue)
            {
                var estabelecimentoId = agendamento.EstabelecimentoId.Value;
                await _context.Database.ExecuteSqlInterpolatedAsync(
                    $"SELECT Id FROM Estabelecimentos WHERE Id = {estabelecimentoId} FOR UPDATE");
            }

            if (validar)
            {
                var (sucesso, erro) = await ValidarEPrepararAsync(agendamento);
                if (!sucesso)
                {
                    if (transacao != null) await transacao.RollbackAsync();
                    return (false, erro);
                }
            }

            if (agendamento.Id == 0)
                _context.Agendamentos.Add(agendamento);
            else
                _context.Agendamentos.Update(agendamento);

            await _context.SaveChangesAsync();
            if (transacao != null) await transacao.CommitAsync();

            return (true, null);
        }

        /// <summary>
        /// Regra 4: Gera os horários livres de todos os intervalos do dia no passo da duração do serviço,
        /// descontando passado, bloqueios e agendamentos ativos do profissional.
        /// Se o estabelecimento tem profissionais ativos, só devolve horários depois que um for escolhido.
        /// </summary>
        public async Task<List<DateTime>> ObterHorariosLivresAsync(int estabelecimentoId, int servicoId, DateTime data, int? profissionalId = null)
        {
            var horariosLivres = new List<DateTime>();
            var dia = data.Date;

            // Valida serviço ativo, com duração válida e pertencente ao estabelecimento informado
            var servico = await _context.Servicos
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == servicoId);

            if (servico == null || !servico.Ativo || servico.DuracaoMinutos <= 0 || servico.EstabelecimentoId != estabelecimentoId)
                return horariosLivres;

            // Profissional precisa ser ativo e do estabelecimento; sem ele, só vale se o lugar não tem profissionais
            if (profissionalId.HasValue)
            {
                var profissionalValido = await _context.Profissionais.AnyAsync(p =>
                    p.Id == profissionalId.Value && p.EstabelecimentoId == estabelecimentoId && p.Ativo);

                if (!profissionalValido)
                    return horariosLivres;
            }
            else if (await _context.Profissionais.AnyAsync(p => p.EstabelecimentoId == estabelecimentoId && p.Ativo))
            {
                return horariosLivres;
            }

            // Carrega todos os intervalos do dia da semana (do profissional ou do estabelecimento)
            var (intervalos, _) = await CarregarIntervalosAsync(estabelecimentoId, profissionalId, dia.DayOfWeek);

            if (!intervalos.Any())
                return horariosLivres;

            var inicioGeral = dia.Add(intervalos.First().HoraAbertura);
            var fimGeral = dia.Add(intervalos.Max(i => i.HoraFechamento));

            var bloqueios = await _context.Bloqueios
                .AsNoTracking()
                .Where(b => b.EstabelecimentoId == estabelecimentoId
                         && (b.ProfissionalId == null || b.ProfissionalId == profissionalId)
                         && b.DataHoraInicio < fimGeral
                         && b.DataHoraFim > inicioGeral)
                .ToListAsync();

            // Só os agendamentos do mesmo profissional ocupam o horário
            var agendamentosAtivos = await _context.Agendamentos
                .AsNoTracking()
                .Where(a => a.EstabelecimentoId == estabelecimentoId
                         && a.ProfissionalId == profissionalId
                         && a.Status != StatusAgendamento.Cancelado
                         && a.DataHora < fimGeral
                         && a.DataHoraFim > inicioGeral)
                .ToListAsync();

            // Os horários começam numa grade fixa (ex.: a cada 15 min) e cada um dura o tempo do serviço.
            // Assim, depois de um corte de 30 min às 08:00, o próximo pode começar às 08:30 ou às 08:45,
            // sem desperdiçar os intervalos entre atendimentos.
            var grade = TimeSpan.FromMinutes(_intervaloGradeMinutos);
            var duracao = TimeSpan.FromMinutes(servico.DuracaoMinutos);
            var agora = _horario.Agora;
            var slotsAdicionados = new HashSet<DateTime>();

            foreach (var intervalo in intervalos)
            {
                var inicioIntervalo = dia.Add(intervalo.HoraAbertura);
                var fimIntervalo = dia.Add(intervalo.HoraFechamento);

                for (var slotInicio = inicioIntervalo; slotInicio.Add(duracao) <= fimIntervalo; slotInicio = slotInicio.Add(grade))
                {
                    var slotFim = slotInicio.Add(duracao);

                    if (slotInicio <= agora)
                        continue;

                    var temBloqueio = bloqueios.Any(b => b.DataHoraInicio < slotFim && b.DataHoraFim > slotInicio);
                    if (temBloqueio)
                        continue;

                    var temConflito = agendamentosAtivos.Any(a => a.DataHora < slotFim && a.DataHoraFim > slotInicio);
                    if (temConflito)
                        continue;

                    if (slotsAdicionados.Add(slotInicio))
                        horariosLivres.Add(slotInicio);
                }
            }

            horariosLivres.Sort();
            return horariosLivres;
        }

        /// <summary>
        /// Intervalos de atendimento de um dia da semana. Se o profissional tem algum horário
        /// próprio cadastrado, valem só os dele (dia sem horário = folga); senão, vale o
        /// horário geral do estabelecimento.
        /// </summary>
        private async Task<(List<HorarioFuncionamento> Intervalos, bool HorarioProprio)> CarregarIntervalosAsync(
            int estabelecimentoId, int? profissionalId, DayOfWeek diaSemana)
        {
            var horarioProprio = profissionalId.HasValue && await _context.HorariosFuncionamento
                .AnyAsync(h => h.ProfissionalId == profissionalId.Value);

            var donoDoHorario = horarioProprio ? profissionalId : null;

            var intervalos = await _context.HorariosFuncionamento
                .AsNoTracking()
                .Where(h => h.EstabelecimentoId == estabelecimentoId
                         && h.ProfissionalId == donoDoHorario
                         && h.DiaSemana == diaSemana)
                .OrderBy(h => h.HoraAbertura)
                .ToListAsync();

            return (intervalos, horarioProprio);
        }

        /// <summary>
        /// Regra 7: Cancela o agendamento sem excluir o registro.
        /// Com a antecedência mínima configurada, o cancelamento é grátis; depois dela
        /// (e antes do horário), cobra a taxa de cancelamento do serviço.
        /// </summary>
        public async Task<(bool Sucesso, string? Erro)> CancelarAsync(int agendamentoId)
        {
            var agendamento = await _context.Agendamentos.FindAsync(agendamentoId);
            if (agendamento == null)
                return (false, "Agendamento não encontrado.");

            if (agendamento.Status == StatusAgendamento.Cancelado)
                return (false, "Este agendamento já está cancelado.");

            if (agendamento.Status == StatusAgendamento.Concluido)
                return (false, "Não é possível cancelar um agendamento já concluído.");

            if (agendamento.Status == StatusAgendamento.Faltou)
                return (false, "Não é possível cancelar um agendamento marcado como falta.");

            if (_horario.Agora >= agendamento.DataHora)
                return (false, "Não é possível cancelar um agendamento que já começou.");

            // Fora do prazo: cancela, mas registra a taxa de cancelamento
            agendamento.TaxaCancelamentoCobrada = CancelamentoGeraTaxa(agendamento)
                ? agendamento.TaxaCancelamento
                : null;

            agendamento.Status = StatusAgendamento.Cancelado;
            await _context.SaveChangesAsync();

            return (true, null);
        }

        /// <summary>
        /// Regra 8: Permite avaliar apenas quando o status for Concluido.
        /// </summary>
        public async Task<(bool Sucesso, string? Erro)> AvaliarAsync(int agendamentoId, int nota)
        {
            if (nota < 1 || nota > 5)
                return (false, "A avaliação deve ser entre 1 e 5.");

            var agendamento = await _context.Agendamentos.FindAsync(agendamentoId);
            if (agendamento == null)
                return (false, "Agendamento não encontrado.");

            if (agendamento.Status != StatusAgendamento.Concluido)
                return (false, "Só é possível avaliar agendamentos com status Concluído.");

            agendamento.Avaliacao = nota;
            await _context.SaveChangesAsync();

            return (true, null);
        }

        /// <summary>
        /// Método auxiliar para alterar status (Confirmar, Concluir, Marcar Falta).
        /// </summary>
        public async Task<(bool Sucesso, string? Erro)> AlterarStatusAsync(int agendamentoId, StatusAgendamento novoStatus)
        {
            if (novoStatus == StatusAgendamento.Cancelado)
                return await CancelarAsync(agendamentoId);

            var agendamento = await _context.Agendamentos.FindAsync(agendamentoId);
            if (agendamento == null)
                return (false, "Agendamento não encontrado.");

            if (agendamento.Status == StatusAgendamento.Cancelado)
                return (false, "Não é possível alterar o status de um agendamento cancelado.");

            AplicarStatus(agendamento, novoStatus);
            await _context.SaveChangesAsync();

            return (true, null);
        }

        /// <summary>
        /// Status definido pela empresa. Falta do cliente cobra a taxa de cancelamento;
        /// os outros status (inclusive cancelamento feito pela própria empresa) não cobram.
        /// </summary>
        public static void AplicarStatus(Agendamento agendamento, StatusAgendamento novoStatus)
        {
            agendamento.Status = novoStatus;
            agendamento.TaxaCancelamentoCobrada =
                novoStatus == StatusAgendamento.Faltou && agendamento.TaxaCancelamento > 0
                    ? agendamento.TaxaCancelamento
                    : null;
        }
    }
}