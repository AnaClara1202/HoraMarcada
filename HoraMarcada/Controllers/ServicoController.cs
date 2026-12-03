using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    public class ServicoController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public ServicoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Servico?estabelecimentoId=3 (filtro opcional)
        public async Task<IActionResult> Index(int? estabelecimentoId)
        {
            var consulta = _context.Servicos
                .AsNoTracking()
                .Include(x => x.Estabelecimento)
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarEstabelecimentosAsync(estabelecimentoId);

            return View(await consulta.OrderBy(x => x.Estabelecimento!.Nome).ThenBy(x => x.Nome).ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            var model = new Servico();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;

            await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,Nome,DuracaoMinutos,Valor,TaxaReservaPercentual,TaxaCancelamento,Ativo")] Servico model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Servicos.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Serviço cadastrado.";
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,Nome,DuracaoMinutos,Valor,TaxaReservaPercentual,TaxaCancelamento,Ativo")] Servico model)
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

            TempData["Mensagem"] = "Serviço atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            // Serviço com agendamentos não pode ser apagado (o banco recusa e daria erro 500)
            if (await _context.Agendamentos.AnyAsync(a => a.ServicoId == item.Id))
            {
                TempData["Erro"] = "Este serviço já tem agendamentos e não pode ser excluído. Desative-o (desmarque \"Ativo\") para ele não aparecer mais para os clientes.";
                return RedirectToAction(nameof(Index));
            }

            _context.Servicos.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Serviço excluído.";
            return RedirectToAction(nameof(Index));
        }

        // ===== Apoio =====

        private Task<Servico?> BuscarAsync(int id)
        {
            return _context.Servicos
                .FirstOrDefaultAsync(x => x.Id == id && x.Estabelecimento!.EmpresaId == EmpresaId);
        }

        private async Task ValidarAsync(Servico model)
        {
            // O estabelecimento escolhido precisa ser desta empresa
            var ehDaEmpresa = await _context.Estabelecimentos
                .AnyAsync(e => e.Id == model.EstabelecimentoId && e.EmpresaId == EmpresaId);

            if (!ehDaEmpresa)
                ModelState.AddModelError(nameof(model.EstabelecimentoId), "Escolha um estabelecimento válido.");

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
