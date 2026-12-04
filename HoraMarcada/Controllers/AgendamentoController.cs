using System.Security.Claims;
using HoraMarcada.Data;
using HoraMarcada.Helpers;
using HoraMarcada.Models;
using HoraMarcada.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    [Authorize]
    public class AgendamentoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly AgendamentoService _agendamentoService;
        private readonly HorarioBrasil _horario;

        public AgendamentoController(AppDbContext context, AgendamentoService agendamentoService, HorarioBrasil horario)
        {
            _horario = horario;
            _context = context;
            _agendamentoService = agendamentoService;
        }

        private int? ObterPessoaIdLogada()
        {
            var valor = User.FindFirstValue("PessoaId");
            return int.TryParse(valor, out var id) ? id : null;
        }

        private bool EhAdmin() => User.IsInRole("Admin");

        private async Task PopularListasAsync(
            int? estabelecimentoId = null,
            int? servicoId = null,
            int? filiadoId = null,
            int? profissionalId = null)
        {
            // Lista apenas estabelecimentos que possuem ao menos um serviço ativo (mantendo o atual em edições)
            var idsComServicoAtivo = await _context.Servicos
                .AsNoTracking()
                .Where(s => s.Ativo)
                .Select(s => s.EstabelecimentoId)
                .Distinct()
                .ToListAsync();

            var estabelecimentos = await _context.Estabelecimentos
                .AsNoTracking()
                .Where(e => idsComServicoAtivo.Contains(e.Id)
                         || (estabelecimentoId.HasValue && e.Id == estabelecimentoId.Value))
                .OrderBy(e => e.Nome)
                .ToListAsync();

            // Serviços ativos apenas do estabelecimento selecionado (cascata)
            var servicosQuery = _context.Servicos
                .AsNoTracking()
                .Where(s => s.Ativo);

            if (estabelecimentoId.HasValue)
            {
                servicosQuery = servicosQuery.Where(s => s.EstabelecimentoId == estabelecimentoId.Value);
            }
            else
            {
                servicosQuery = servicosQuery.Where(s => false);
            }

            var servicos = await servicosQuery
                .OrderBy(s => s.Nome)
                .Select(s => new
                {
                    s.Id,
                    Descricao = $"{s.Nome} ({s.DuracaoMinutos} min — {s.Valor:C})"
                })
                .ToListAsync();

            // Dependentes (Filiados) da pessoa logada (ou todos para Admin)
            var filiadosQuery = _context.Filiados.AsNoTracking().AsQueryable();
            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                filiadosQuery = pessoaId.HasValue
                    ? filiadosQuery.Where(f => f.PessoaId == pessoaId.Value)
                    : filiadosQuery.Where(f => false);
            }

            var filiados = await filiadosQuery
                .OrderBy(f => f.Nome)
                .Select(f => new
                {
                    f.Id,
                    NomeCompleto = (f.Nome + " " + f.Sobrenome).Trim()
                })
                .ToListAsync();

            ViewBag.Estabelecimentos = new SelectList(estabelecimentos, "Id", "Nome", estabelecimentoId);
            ViewBag.Servicos = new SelectList(servicos, "Id", "Descricao", servicoId);
            ViewBag.FiliadoId = new SelectList(filiados, "Id", "NomeCompleto", filiadoId);

            // Profissionais ativos do estabelecimento selecionado (mantendo o atual em edições)
            var profissionais = estabelecimentoId.HasValue
                ? await _context.Profissionais
                    .AsNoTracking()
                    .Where(p => p.EstabelecimentoId == estabelecimentoId.Value
                             && (p.Ativo || (profissionalId.HasValue && p.Id == profissionalId.Value)))
                    .OrderBy(p => p.Nome)
                    .Select(p => new
                    {
                        p.Id,
                        Descricao = p.Especialidade == null ? p.Nome : p.Nome + " — " + p.Especialidade
                    })
                    .ToListAsync()
                : [];

            ViewBag.Profissionais = new SelectList(profissionais, "Id", "Descricao", profissionalId);
            ViewBag.AntecedenciaHoras = _agendamentoService.AntecedenciaMinimaHoras;
        }

        private async Task ValidarFiliadoDoTitularAsync(Agendamento agendamento)
        {
            if (!agendamento.FiliadoId.HasValue)
                return;

            var filiado = await _context.Filiados
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == agendamento.FiliadoId.Value);

            if (filiado == null || (!EhAdmin() && filiado.PessoaId != agendamento.PessoaId))
            {
                ModelState.AddModelError(
                    nameof(agendamento.FiliadoId),
                    "O dependente selecionado é inválido ou não pertence à sua conta.");
            }
        }

        // GET: Agendamento
        public async Task<IActionResult> Index()
        {
            var query = _context.Agendamentos.AsQueryable();

            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null)
                    return Forbid();

                query = query.Where(a => a.PessoaId == pessoaId.Value);
            }

            var agendamentos = await query
                .OrderByDescending(a => a.DataHora)
                .ToListAsync();

            return View(agendamentos);
        }

        // GET: Agendamento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var agendamento = await _context.Agendamentos
                .FirstOrDefaultAsync(m => m.Id == id);

            if (agendamento == null)
                return NotFound();

            if (!EhAdmin() && agendamento.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            return View(agendamento);
        }

        // GET: Agendamento/Create?estabelecimentoId=1 (vindo da página pública da empresa)
        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            // Sem DataHora: o cliente precisa escolher um dos horários livres
            var model = new Agendamento { Status = StatusAgendamento.Pendente };

            if (estabelecimentoId.HasValue &&
                await _context.Estabelecimentos.AnyAsync(e => e.Id == estabelecimentoId.Value && e.Ativo))
            {
                model.EstabelecimentoId = estabelecimentoId;
            }

            await PopularListasAsync(model.EstabelecimentoId);
            return View(model);
        }

        // POST: Agendamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NomeCliente,DataHora,ProfissionalId,FiliadoId,EstabelecimentoId,ServicoId")]
            Agendamento agendamento)
        {
            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null)
                    return Forbid();

                agendamento.PessoaId = pessoaId.Value;
            }

            // Local e TipoServico são preenchidos automaticamente pelo AgendamentoService
            ModelState.Remove(nameof(Agendamento.Local));
            ModelState.Remove(nameof(Agendamento.TipoServico));

            // Regra 5 e Regra 8: Força status inicial Pendente e impede avaliação na criação
            agendamento.Status = StatusAgendamento.Pendente;
            agendamento.Avaliacao = null;

            // O horário precisa vir de um dos botões de horário livre
            if (agendamento.DataHora == default)
            {
                ModelState.Remove(nameof(Agendamento.DataHora));
                ModelState.AddModelError(nameof(Agendamento.DataHora), "Escolha um dos horários livres.");
            }

            // Valida se o dependente (FiliadoId) pertence ao titular autenticado
            await ValidarFiliadoDoTitularAsync(agendamento);

            if (!ModelState.IsValid)
            {
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
                return View(agendamento);
            }

            // Regras 1, 2, 3, 5 e 6 — valida e grava de uma vez (com trava contra dupla reserva)
            var (sucesso, erro) = await _agendamentoService.SalvarAsync(agendamento);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
                return View(agendamento);
            }

            TempData["Sucesso"] = "Agendamento criado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        // GET: Agendamento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null)
                return NotFound();

            if (!EhAdmin() && agendamento.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
            return View(agendamento);
        }

        // POST: Agendamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,NomeCliente,DataHora,ProfissionalId,FiliadoId,EstabelecimentoId,ServicoId")]
            Agendamento agendamento)
        {
            if (id != agendamento.Id)
                return NotFound();

            var existente = await _context.Agendamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (existente == null)
                return NotFound();

            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null || existente.PessoaId != pessoaId.Value)
                    return Forbid();
            }

            // Impede alteração de titularidade via over-posting
            agendamento.PessoaId = existente.PessoaId;

            // Nome do profissional: mantém o gravado (o serviço troca se o profissional mudar)
            agendamento.Profissional = existente.Profissional;

            // Local e TipoServico são mantidos/preenchidos automaticamente pelo serviço
            ModelState.Remove(nameof(Agendamento.Local));
            ModelState.Remove(nameof(Agendamento.TipoServico));

            // Bloqueia edição/reativação de agendamentos cancelados
            if (existente.Status == StatusAgendamento.Cancelado)
            {
                ModelState.AddModelError(string.Empty,
                    "Agendamentos cancelados não podem ser editados ou reativados.");
            }

            // Preserva Status e Avaliacao originais (cliente não altera Status nem avalia via Edit)
            agendamento.Status = existente.Status;
            agendamento.Avaliacao = existente.Avaliacao;

            // Valida se o dependente (FiliadoId) pertence ao titular
            await ValidarFiliadoDoTitularAsync(agendamento);

            if (!ModelState.IsValid)
            {
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
                return View(agendamento);
            }

            // Revalida regras de horário se data, estabelecimento, serviço ou profissional foram alterados
            var alterouHorarioOuServico =
                agendamento.DataHora != existente.DataHora ||
                agendamento.EstabelecimentoId != existente.EstabelecimentoId ||
                agendamento.ServicoId != existente.ServicoId ||
                agendamento.ProfissionalId != existente.ProfissionalId;

            if (!alterouHorarioOuServico)
            {
                var servicoAtual = await _context.Servicos
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == agendamento.ServicoId);

                if (servicoAtual == null)
                {
                    ModelState.AddModelError(string.Empty, "Serviço inválido.");
                    await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
                    return View(agendamento);
                }

                agendamento.DataHoraFim = existente.DataHoraFim;
                agendamento.Local = existente.Local;
                agendamento.TipoServico = servicoAtual.Nome;
                agendamento.ValorServico = servicoAtual.Valor;
                agendamento.TaxaReservaPercentual = servicoAtual.TaxaReservaPercentual;
                agendamento.TaxaCancelamento = servicoAtual.TaxaCancelamento;
            }

            // Valida de novo só se mudou horário, serviço, local ou profissional (com trava contra dupla reserva)
            var (sucesso, erro) = await _agendamentoService.SalvarAsync(agendamento, validar: alterouHorarioOuServico);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId, agendamento.FiliadoId, agendamento.ProfissionalId);
                return View(agendamento);
            }

            TempData["Sucesso"] = "Agendamento atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }

        // POST: Agendamento/Cancelar/5 (Regra 7: cancela sem excluir do banco)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var agendamento = await _context.Agendamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamento == null)
                return NotFound();

            if (!EhAdmin() && agendamento.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            var (sucesso, erro) = await _agendamentoService.CancelarAsync(id);
            if (!sucesso)
            {
                TempData["Erro"] = erro;
            }
            else
            {
                var taxa = await _context.Agendamentos
                    .Where(a => a.Id == id)
                    .Select(a => a.TaxaCancelamentoCobrada)
                    .FirstOrDefaultAsync();

                TempData["Sucesso"] = taxa.HasValue
                    ? $"Agendamento cancelado. Como faltavam menos de {_agendamentoService.AntecedenciaMinimaHoras} hora(s), foi registrada a taxa de cancelamento de {taxa.Value:C}."
                    : "Agendamento cancelado com sucesso, sem taxa.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Agendamento/Avaliar/5 (Regra 8: avaliação isolada)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Avaliar(int id, int nota)
        {
            var agendamento = await _context.Agendamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamento == null)
                return NotFound();

            if (!EhAdmin() && agendamento.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            var (sucesso, erro) = await _agendamentoService.AvaliarAsync(id, nota);
            if (!sucesso)
                TempData["Erro"] = erro;
            else
                TempData["Sucesso"] = "Avaliação registrada com sucesso.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Agendamento/ServicosPorEstabelecimento?estabelecimentoId=1 (Cascata de serviços ativos)
        [HttpGet]
        public async Task<IActionResult> ServicosPorEstabelecimento(int estabelecimentoId)
        {
            var servicos = await _context.Servicos
                .AsNoTracking()
                .Where(s => s.EstabelecimentoId == estabelecimentoId && s.Ativo)
                .OrderBy(s => s.Nome)
                .Select(s => new
                {
                    id = s.Id,
                    nome = s.Nome,
                    duracaoMinutos = s.DuracaoMinutos,
                    valor = s.Valor,
                    taxaReservaPercentual = s.TaxaReservaPercentual,
                    taxaCancelamento = s.TaxaCancelamento,
                    descricao = $"{s.Nome} ({s.DuracaoMinutos} min — {s.Valor:C})"
                })
                .ToListAsync();

            return Json(servicos);
        }

        // GET: Agendamento/ProfissionaisPorEstabelecimento?estabelecimentoId=1 (Cascata de profissionais ativos)
        [HttpGet]
        public async Task<IActionResult> ProfissionaisPorEstabelecimento(int estabelecimentoId)
        {
            var profissionais = await _context.Profissionais
                .AsNoTracking()
                .Where(p => p.EstabelecimentoId == estabelecimentoId && p.Ativo)
                .OrderBy(p => p.Nome)
                .Select(p => new
                {
                    id = p.Id,
                    descricao = p.Especialidade == null ? p.Nome : p.Nome + " — " + p.Especialidade
                })
                .ToListAsync();

            return Json(profissionais);
        }

        // GET: Agendamento/HorariosLivres?estabelecimentoId=1&servicoId=1&data=2026-12-05&profissionalId=2 (Regra 4)
        [HttpGet]
        public async Task<IActionResult> HorariosLivres(int estabelecimentoId, int servicoId, DateTime data, int? profissionalId = null)
        {
            var slots = await _agendamentoService.ObterHorariosLivresAsync(estabelecimentoId, servicoId, data, profissionalId);

            var resultado = slots.Select(s => new
            {
                valor = s.ToString("yyyy-MM-ddTHH:mm"),
                texto = s.ToString("HH:mm")
            });

            return Json(resultado);
        }
    }
}