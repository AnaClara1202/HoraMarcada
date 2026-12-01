using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    public class HorarioController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public HorarioController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Horario?estabelecimentoId=3 (filtro opcional)
        public async Task<IActionResult> Index(int? estabelecimentoId)
        {
            var consulta = _context.HorariosFuncionamento
                .AsNoTracking()
                .Include(x => x.Estabelecimento)
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarEstabelecimentosAsync(estabelecimentoId);

            return View(await consulta.OrderBy(x => x.Estabelecimento!.Nome).ThenBy(x => x.DiaSemana).ThenBy(x => x.HoraAbertura).ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            var model = new HorarioFuncionamento();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;

            await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,DiaSemana,HoraAbertura,HoraFechamento")] HorarioFuncionamento model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.HorariosFuncionamento.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Horário cadastrado.";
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,DiaSemana,HoraAbertura,HoraFechamento")] HorarioFuncionamento model)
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

            TempData["Mensagem"] = "Horário atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            _context.HorariosFuncionamento.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Horário excluído.";
            return RedirectToAction(nameof(Index));
        }

        // ===== Apoio =====

        private Task<HorarioFuncionamento?> BuscarAsync(int id)
        {
            return _context.HorariosFuncionamento
                .FirstOrDefaultAsync(x => x.Id == id && x.Estabelecimento!.EmpresaId == EmpresaId);
        }

        private async Task ValidarAsync(HorarioFuncionamento model)
        {
            // O estabelecimento escolhido precisa ser desta empresa
            var ehDaEmpresa = await _context.Estabelecimentos
                .AnyAsync(e => e.Id == model.EstabelecimentoId && e.EmpresaId == EmpresaId);

            if (!ehDaEmpresa)
                ModelState.AddModelError(nameof(model.EstabelecimentoId), "Escolha um estabelecimento válido.");

            if (model.HoraFechamento <= model.HoraAbertura)
                ModelState.AddModelError(nameof(model.HoraFechamento), "A hora de fim precisa ser depois da hora de início.");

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
