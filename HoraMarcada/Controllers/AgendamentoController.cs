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

        private async Task PopularListasAsync(int? estabelecimentoId = null, int? servicoId = null)
        {
            var estabelecimentos = await _context.Estabelecimentos
                .OrderBy(e => e.Nome)
                .ToListAsync();

            var servicos = await _context.Servicos
                .OrderBy(s => s.Nome)
                .Select(s => new
                {
                    s.Id,
                    Descricao = $"{s.Nome} ({s.DuracaoMinutos} min — {s.Valor:C})"
                })
                .ToListAsync();

            ViewBag.Estabelecimentos = new SelectList(estabelecimentos, "Id", "Nome", estabelecimentoId);
            ViewBag.Servicos = new SelectList(servicos, "Id", "Descricao", servicoId);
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

        // GET: Agendamento/Create
        public async Task<IActionResult> Create()
        {
            await PopularListasAsync();

            return View(new Agendamento
            {
                DataHora = _horario.Agora.AddHours(1),
                Status = StatusAgendamento.Pendente
            });
        }

        // POST: Agendamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Agendamento agendamento)
        {
            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null)
                    return Forbid();

                agendamento.PessoaId = pessoaId.Value;
            }

            // Regra 8: Não permite avaliar na criação
            agendamento.Avaliacao = null;

            if (!ModelState.IsValid)
            {
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
                return View(agendamento);
            }

            // Regras 1, 2, 3, 5 e 6 — valida e grava de uma vez (com trava contra dupla reserva)
            var (sucesso, erro) = await _agendamentoService.SalvarAsync(agendamento);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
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

            await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
            return View(agendamento);
        }

        // POST: Agendamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Agendamento agendamento)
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

                // Impede alteração de titularidade via over-posting
                agendamento.PessoaId = existente.PessoaId;
            }

            // Regra 8: Só permite avaliar se o status for Concluido
            if (agendamento.Avaliacao.HasValue && agendamento.Status != StatusAgendamento.Concluido)
            {
                ModelState.AddModelError(nameof(agendamento.Avaliacao),
                    "Só é possível avaliar agendamentos com status Concluído.");
            }

            if (!ModelState.IsValid)
            {
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
                return View(agendamento);
            }

            // Se o usuário mudou o status para Cancelado pela tela de edição, aplica a Regra 7
            if (agendamento.Status == StatusAgendamento.Cancelado && existente.Status != StatusAgendamento.Cancelado)
            {
                var (cancelado, erroCancelamento) = await _agendamentoService.CancelarAsync(id);
                if (!cancelado)
                {
                    ModelState.AddModelError(string.Empty, erroCancelamento!);
                    await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
                    return View(agendamento);
                }

                TempData["Sucesso"] = "Agendamento cancelado com sucesso.";
                return RedirectToAction(nameof(Index));
            }

            // Revalida regras de horário se data, estabelecimento ou serviço foram alterados
            var alterouHorarioOuServico =
                agendamento.DataHora != existente.DataHora ||
                agendamento.EstabelecimentoId != existente.EstabelecimentoId ||
                agendamento.ServicoId != existente.ServicoId ||
                (agendamento.Profissional ?? string.Empty).Trim() != existente.Profissional;

            if (!alterouHorarioOuServico)
                agendamento.DataHoraFim = existente.DataHoraFim;

            // Valida de novo só se mudou horário, serviço, local ou profissional
            var (sucesso, erro) = await _agendamentoService.SalvarAsync(agendamento, validar: alterouHorarioOuServico);
            if (!sucesso)
            {
                ModelState.AddModelError(string.Empty, erro!);
                await PopularListasAsync(agendamento.EstabelecimentoId, agendamento.ServicoId);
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
                TempData["Erro"] = erro;
            else
                TempData["Sucesso"] = "Agendamento cancelado com sucesso.";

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

        // GET: Agendamento/HorariosLivres?estabelecimentoId=1&servicoId=1&data=2026-12-05 (Regra 4)
        [HttpGet]
        public async Task<IActionResult> HorariosLivres(int estabelecimentoId, int servicoId, DateTime data, string? profissional = null)
        {
            var slots = await _agendamentoService.ObterHorariosLivresAsync(estabelecimentoId, servicoId, data, profissional);

            var resultado = slots.Select(s => new
            {
                valor = s.ToString("yyyy-MM-ddTHH:mm"),
                texto = s.ToString("HH:mm")
            });

            return Json(resultado);
        }
    }
}