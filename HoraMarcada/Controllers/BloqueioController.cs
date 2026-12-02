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
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarEstabelecimentosAsync(estabelecimentoId);

            return View(await consulta.OrderByDescending(x => x.DataHoraInicio).ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            var model = new Bloqueio();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;

            await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,DataHoraInicio,DataHoraFim,Motivo")] Bloqueio model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Bloqueios.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Bloqueio cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            await CarregarEstabelecimentosAsync(item.EstabelecimentoId);
            return View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,DataHoraInicio,DataHoraFim,Motivo")] Bloqueio model)
        {
            if (id != model.Id) return NotFound();

            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Entry(item).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Bloqueio atualizado.";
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

            if (model.DataHoraFim <= model.DataHoraInicio)
                ModelState.AddModelError(nameof(model.DataHoraFim), "O fim precisa ser depois do início.");

        }

        private async Task CarregarEstabelecimentosAsync(int? selecionado)
        {
            var estabelecimentos = await _context.Estabelecimentos
                .AsNoTracking()
                .Where(e => e.EmpresaId == EmpresaId)
                .OrderBy(e => e.Nome)
                .ToListAsync();

            ViewBag.Estabelecimentos = new SelectList(estabelecimentos, "Id", "Nome", selecionado);
        }
    }
}
