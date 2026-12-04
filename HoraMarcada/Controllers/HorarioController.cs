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
                .Include(x => x.Profissional)
                .Where(x => x.Estabelecimento!.EmpresaId == EmpresaId);

            if (estabelecimentoId.HasValue)
                consulta = consulta.Where(x => x.EstabelecimentoId == estabelecimentoId.Value);

            ViewBag.EstabelecimentoId = estabelecimentoId;
            await CarregarListasAsync(estabelecimentoId);

            // Horário geral do estabelecimento primeiro, depois o de cada profissional
            return View(await consulta
                .OrderBy(x => x.Estabelecimento!.Nome)
                .ThenBy(x => x.ProfissionalId.HasValue)
                .ThenBy(x => x.Profissional!.Nome)
                .ThenBy(x => x.DiaSemana)
                .ThenBy(x => x.HoraAbertura)
                .ToListAsync());
        }

        public async Task<IActionResult> Create(int? estabelecimentoId, int? profissionalId)
        {
            var model = new HorarioFuncionamento();
            if (estabelecimentoId.HasValue) model.EstabelecimentoId = estabelecimentoId.Value;
            model.ProfissionalId = profissionalId;

            await CarregarListasAsync(model.EstabelecimentoId);
            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstabelecimentoId,ProfissionalId,DiaSemana,HoraAbertura,HoraFechamento")] HorarioFuncionamento model)
        {
            await ValidarAsync(model);
            if (!ModelState.IsValid)
            {
                await CarregarListasAsync(model.EstabelecimentoId);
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

            await CarregarListasAsync(item.EstabelecimentoId);
            return View("Form", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EstabelecimentoId,ProfissionalId,DiaSemana,HoraAbertura,HoraFechamento")] HorarioFuncionamento model)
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

            // O profissional (se escolhido) precisa trabalhar nesse estabelecimento
            if (model.ProfissionalId.HasValue)
            {
                var profissionalValido = await _context.Profissionais.AnyAsync(p =>
                    p.Id == model.ProfissionalId.Value &&
                    p.EstabelecimentoId == model.EstabelecimentoId);

                if (!profissionalValido)
                    ModelState.AddModelError(nameof(model.ProfissionalId), "Este profissional não trabalha no estabelecimento escolhido.");
            }

            if (model.HoraFechamento <= model.HoraAbertura)
            {
                ModelState.AddModelError(nameof(model.HoraFechamento), "A hora de fim precisa ser depois da hora de início.");
                return;
            }

            // Não deixa cadastrar dois horários que se sobrepõem para a mesma agenda no mesmo dia
            var sobrepoe = await _context.HorariosFuncionamento.AnyAsync(h =>
                h.Id != model.Id &&
                h.EstabelecimentoId == model.EstabelecimentoId &&
                h.ProfissionalId == model.ProfissionalId &&
                h.DiaSemana == model.DiaSemana &&
                h.HoraAbertura < model.HoraFechamento &&
                h.HoraFechamento > model.HoraAbertura);

            if (sobrepoe)
                ModelState.AddModelError(string.Empty, "Já existe um horário cadastrado que se sobrepõe a este no mesmo dia.");
        }

        private async Task CarregarListasAsync(int? estabelecimentoSelecionado)
        {
            var estabelecimentos = await _context.Estabelecimentos
                .AsNoTracking()
                .Where(e => e.EmpresaId == EmpresaId)
                .OrderBy(e => e.Nome)
                .ToListAsync();

            ViewBag.Estabelecimentos = new SelectList(estabelecimentos, "Id", "Nome", estabelecimentoSelecionado);

            // Todos os profissionais da empresa; a tela mostra só os do estabelecimento escolhido
            ViewBag.Profissionais = await _context.Profissionais
                .AsNoTracking()
                .Where(p => p.Estabelecimento!.EmpresaId == EmpresaId)
                .OrderBy(p => p.Nome)
                .ToListAsync();
        }
    }
}
