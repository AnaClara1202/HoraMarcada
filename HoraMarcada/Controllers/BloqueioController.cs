using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    public class BloqueioController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public BloqueioController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Bloqueio?estabelecimentoId=3 (filtro opcional)
        public async Task<IActionResult> Index(int? estabelecimentoId)
        {
            var consulta = _context.Bloqueios
                .AsNoTracking()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Profissional)
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarListasAsync(estabelecimentoId);

            return View(await consulta.OrderByDescending(x => x.DataHoraInicio).ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            var model = new Bloqueio();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;

            await CarregarListasAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,ProfissionalId,DataHoraInicio,DataHoraFim,Motivo")] Bloqueio model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Bloqueios.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Bloqueio cadastrado.";
            await AvisarAgendamentosNoPeriodoAsync(model);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            await CarregarListasAsync(item.EstabelecimentoId);
            return View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,ProfissionalId,DataHoraInicio,DataHoraFim,Motivo")] Bloqueio model)
        {
            if (id != model.Id) return NotFound();

            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Entry(item).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Bloqueio atualizado.";
            await AvisarAgendamentosNoPeriodoAsync(model);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            _context.Bloqueios.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Bloqueio excluído.";
            return RedirectToAction(nameof(Index));
        }

        // ===== Apoio =====

        private Task<Bloqueio?> BuscarAsync(int id)
        {
            return _context.Bloqueios
                .FirstOrDefaultAsync(x => x.Id == id && x.Estabelecimento!.EmpresaId == EmpresaId);
        }

        private async Task ValidarAsync(Bloqueio model)
        {
            // O estabelecimento escolhido precisa ser desta empresa
            var ehDaEmpresa = await _context.Estabelecimentos
                .AnyAsync(e => e.Id == model.EstabelecimentoId && e.EmpresaId == EmpresaId);

            if (!ehDaEmpresa)
                ModelState.AddModelError(nameof(model.EstabelecimentoId), "Escolha um estabelecimento válido.");

            // O profissional (se escolhido) precisa trabalhar nesse estabelecimento
            if (model.ProfissionalId.HasValue)
            {
                var profissionalValido = await _context.Profissionais.AnyAsync(p =>
                    p.Id == model.ProfissionalId.Value &&
                    p.EstabelecimentoId == model.EstabelecimentoId);

                if (!profissionalValido)
                    ModelState.AddModelError(nameof(model.ProfissionalId), "Este profissional não trabalha no estabelecimento escolhido.");
            }

            if (model.DataHoraFim <= model.DataHoraInicio)
                ModelState.AddModelError(nameof(model.DataHoraFim), "O fim precisa ser depois do início.");
        }

        // O bloqueio não cancela nada sozinho: avisa a empresa dos agendamentos ativos
        // que caem no período, para ela remarcar ou cancelar com o cliente.
        private async Task AvisarAgendamentosNoPeriodoAsync(Bloqueio bloqueio)
        {
            var afetados = await _context.Agendamentos
                .AsNoTracking()
                .Where(a => a.EstabelecimentoId == bloqueio.EstabelecimentoId
                         && (bloqueio.ProfissionalId == null || a.ProfissionalId == bloqueio.ProfissionalId)
                         && a.Status != StatusAgendamento.Cancelado
                         && a.Status != StatusAgendamento.Concluido
                         && a.Status != StatusAgendamento.Faltou
                         && a.DataHora < bloqueio.DataHoraFim
                         && a.DataHoraFim > bloqueio.DataHoraInicio)
                .OrderBy(a => a.DataHora)
                .ToListAsync();

            if (afetados.Count == 0) return;

            var lista = string.Join("; ", afetados.Take(5).Select(a =>
                $"{a.DataHora:dd/MM HH:mm} – {a.NomeCliente}" + (string.IsNullOrEmpty(a.Profissional) ? "" : $" ({a.Profissional})")));
            if (afetados.Count > 5) lista += $"; e mais {afetados.Count - 5}";

            TempData["Aviso"] = $"Atenção: {afetados.Count} agendamento(s) já marcado(s) neste período continuam ativos. " +
                                $"Fale com os clientes e cancele ou remarque na Agenda: {lista}.";
        }

        private async Task CarregarListasAsync(int? selecionado)
        {
            var estabelecimentos = await _context.Estabelecimentos
                .AsNoTracking()
                .Where(e => e.EmpresaId == EmpresaId)
                .OrderBy(e => e.Nome)
                .ToListAsync();

            ViewBag.Estabelecimentos = new SelectList(estabelecimentos, "Id", "Nome", selecionado);

            ViewBag.Profissionais = await _context.Profissionais
                .AsNoTracking()
                .Where(p => p.Estabelecimento!.EmpresaId == EmpresaId)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }
    }
}
