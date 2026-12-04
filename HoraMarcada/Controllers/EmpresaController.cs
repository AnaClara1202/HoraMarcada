using HoraMarcada.Data;
using HoraMarcada.Models;
using HoraMarcada.Services;
using HoraMarcada.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    // Painel da empresa: resumo + agenda do dia/semana + ações nos agendamentos.
    public class EmpresaController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public EmpresaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Empresa?visao=dia&data=2026-12-01
        public async Task<IActionResult> Index(string visao = "dia", DateTime? data = null)
        {
            var empresa = await _context.Empresas
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == EmpresaId);

            if (empresa == null) return Forbid();

            visao = visao == "semana" ? "semana" : "dia";
            var referencia = (data ?? HoraMarcada.Helpers.HorarioBrasil.Padrao.Hoje).Date;

            DateTime inicio;
            DateTime fim;
            if (visao == "semana")
            {
                // Semana de segunda a domingo
                var diasDesdeSegunda = ((int)referencia.DayOfWeek + 6) % 7;
                inicio = referencia.AddDays(-diasDesdeSegunda);
                fim = inicio.AddDays(7);
            }
            else
            {
                inicio = referencia;
                fim = referencia.AddDays(1);
            }

            var agendamentos = await _context.Agendamentos
                .AsNoTracking()
                .Include(a => a.Servico)
                    .ThenInclude(s => s!.Estabelecimento)
                .Where(a => a.Servico != null
                         && a.Servico.Estabelecimento!.EmpresaId == EmpresaId
                         && a.DataHora >= inicio
                         && a.DataHora < fim)
                .OrderBy(a => a.DataHora)
                .ToListAsync();

            var model = new PainelEmpresaViewModel
            {
                NomeEmpresa = empresa.NomeFantasia,
                Slug = empresa.Slug,
                Visao = visao,
                Inicio = inicio,
                Fim = fim,
                Agendamentos = agendamentos,
                TotalEstabelecimentos = await _context.Estabelecimentos
                    .CountAsync(e => e.EmpresaId == EmpresaId && e.Ativo),
                TotalServicos = await _context.Servicos
                    .CountAsync(s => s.Estabelecimento!.EmpresaId == EmpresaId && s.Ativo),
                TotalPendentes = await _context.Agendamentos
                    .CountAsync(a => a.Servico != null
                                  && a.Servico.Estabelecimento!.EmpresaId == EmpresaId
                                  && a.Status == StatusAgendamento.Pendente
                                  && a.DataHora >= HoraMarcada.Helpers.HorarioBrasil.Padrao.Hoje)
            };

            return View(model);
        }

        // ===== Ações nos agendamentos =====

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Confirmar(int id, string? visao, DateTime? data)
            => MudarStatus(id, StatusAgendamento.Confirmado, visao, data);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Cancelar(int id, string? visao, DateTime? data)
            => MudarStatus(id, StatusAgendamento.Cancelado, visao, data);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> Concluir(int id, string? visao, DateTime? data)
            => MudarStatus(id, StatusAgendamento.Concluido, visao, data);

        [HttpPost]
        [ValidateAntiForgeryToken]
        public Task<IActionResult> MarcarFalta(int id, string? visao, DateTime? data)
            => MudarStatus(id, StatusAgendamento.Faltou, visao, data);

        private async Task<IActionResult> MudarStatus(int id, StatusAgendamento novoStatus, string? visao, DateTime? data)
        {
            // Só mexe em agendamentos dos estabelecimentos desta empresa
            var agendamento = await _context.Agendamentos
                .Include(a => a.Servico)
                    .ThenInclude(s => s!.Estabelecimento)
                .FirstOrDefaultAsync(a => a.Id == id
                                       && a.Servico != null
                                       && a.Servico.Estabelecimento!.EmpresaId == EmpresaId);

            if (agendamento == null) return NotFound();

            AgendamentoService.AplicarStatus(agendamento, novoStatus);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = $"Agendamento de {agendamento.NomeCliente} marcado como {novoStatus.Nome().ToLower()}."
                + (agendamento.TaxaCancelamentoCobrada is decimal taxa ? $" Taxa de falta registrada: {taxa:C}." : "");
            return RedirectToAction(nameof(Index), new { visao, data = data?.ToString("yyyy-MM-dd") });
        }
    }
}
