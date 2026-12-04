using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    public class ProfissionalController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public ProfissionalController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Profissional?estabelecimentoId=3 (filtro opcional)
        public async Task<IActionResult> Index(int? estabelecimentoId)
        {
            var consulta = _context.Profissionais
                .AsNoTracking()
                .Include(x => x.Estabelecimento)
                .Include(x => x.Horarios)
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarEstabelecimentosAsync(estabelecimentoId);

            return View(await consulta.OrderBy(x => x.Estabelecimento!.Nome).ThenBy(x => x.Nome).ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId)
        {
            var model = new Profissional();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;

            await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,Nome,Especialidade,Ativo")] Profissional model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Profissionais.Add(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Profissional cadastrado. Se ele tiver um horário diferente do estabelecimento, cadastre em Horários.";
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
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,Nome,Especialidade,Ativo")] Profissional model)
        {
            if (id != model.Id) return NotFound();

            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            await ValidarAsync(model);

            // Os horários próprios ficam presos ao estabelecimento; trocar de unidade os deixaria errados
            if (model.EstabelecimentoId != item.EstabelecimentoId &&
                await _context.HorariosFuncionamento.AnyAsync(h => h.ProfissionalId == item.Id))
            {
                ModelState.AddModelError(nameof(model.EstabelecimentoId),
                    "Este profissional tem horários próprios neste estabelecimento. Exclua esses horários antes de mudar de estabelecimento.");
            }

            if (!ModelState.IsValid)
            {
                await CarregarEstabelecimentosAsync(model.EstabelecimentoId);
                return View("Form", model);
            }

            _context.Entry(item).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Profissional atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var item = await BuscarAsync(id);
            if (item == null) return NotFound();

            // Profissional com agendamentos não pode ser apagado (o banco recusa e daria erro 500)
            if (await _context.Agendamentos.AnyAsync(a => a.ProfissionalId == item.Id))
            {
                TempData["Erro"] = "Este profissional já tem agendamentos e não pode ser excluído. Desative-o (desmarque \"Ativo\") para ele não aparecer mais para os clientes.";
                return RedirectToAction(nameof(Index));
            }

            _context.Profissionais.Remove(item);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Profissional excluído.";
            return RedirectToAction(nameof(Index));
        }

        // ===== Apoio =====

        private Task<Profissional?> BuscarAsync(int id)
        {
            return _context.Profissionais
                .FirstOrDefaultAsync(x => x.Id == id && x.Estabelecimento!.EmpresaId == EmpresaId);
        }

        private async Task ValidarAsync(Profissional model)
        {
            model.Nome = (model.Nome ?? string.Empty).Trim();
            model.Especialidade = string.IsNullOrWhiteSpace(model.Especialidade) ? null : model.Especialidade.Trim();

            // O estabelecimento escolhido precisa ser desta empresa
            var ehDaEmpresa = await _context.Estabelecimentos
                .AnyAsync(e => e.Id == model.EstabelecimentoId && e.EmpresaId == EmpresaId);

            if (!ehDaEmpresa)
                ModelState.AddModelError(nameof(model.EstabelecimentoId), "Escolha um estabelecimento válido.");

            // Dois profissionais com o mesmo nome no mesmo lugar confundem o cliente
            var nomeRepetido = await _context.Profissionais.AnyAsync(p =>
                p.Id != model.Id &&
                p.EstabelecimentoId == model.EstabelecimentoId &&
                p.Nome == model.Nome);

            if (nomeRepetido)
                ModelState.AddModelError(nameof(model.Nome), "Já existe um profissional com este nome neste estabelecimento.");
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
