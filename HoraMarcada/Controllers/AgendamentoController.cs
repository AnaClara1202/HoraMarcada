using System.Security.Claims;
using HoraMarcada.Data;
using HoraMarcada.Models;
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

        public AgendamentoController(AppDbContext context)
        {
            _context = context;
        }

        private int? ObterPessoaIdLogada()
        {
            var valorClaim = User.FindFirstValue("PessoaId");
            return int.TryParse(valorClaim, out var pessoaId) ? pessoaId : null;
        }

        private async Task CarregarFiliadosSelectListAsync(int pessoaId, int? filiadoSelecionadoId = null)
        {
            var filiados = await _context.Filiados
                .Where(f => f.PessoaId == pessoaId)
                .OrderBy(f => f.Nome)
                .ThenBy(f => f.Sobrenome)
                .Select(f => new
                {
                    f.Id,
                    NomeCompleto = f.Nome + " " + f.Sobrenome
                })
                .ToListAsync();

            ViewBag.FiliadoId = new SelectList(filiados, "Id", "NomeCompleto", filiadoSelecionadoId);
        }

        // GET: Agendamento (1.2 - Apenas agendamentos da pessoa logada)
        public async Task<IActionResult> Index()
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamentos = await _context.Agendamentos
                .Include(a => a.Pessoa)
                .Include(a => a.Filiado)
                .Where(a => a.PessoaId == pessoaId.Value)
                .OrderBy(static a => a.DataHora)
                .ToListAsync();

            return View(agendamentos);
        }

        // GET: Agendamento/Details/5 (1.3 - Só do próprio dono)
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Pessoa)
                .Include(a => a.Filiado)
                .FirstOrDefaultAsync(a => a.Id == id && a.PessoaId == pessoaId.Value);

            if (agendamento == null) return NotFound();

            return View(agendamento);
        }

        // GET: Agendamento/Create
        public async Task<IActionResult> Create()
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            await CarregarFiliadosSelectListAsync(pessoaId.Value);
            return View();
        }

        // POST: Agendamento/Create (2.1 e 2.3)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NomeCliente,DataHora,Ativo,Local,Profissional,TipoServico,ValorServico,TaxaReservaPercentual,TaxaCancelamento,Avaliacao,FiliadoId")]
            Agendamento agendamento)
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            agendamento.PessoaId = pessoaId.Value;

            if (agendamento.FiliadoId.HasValue)
            {
                var filiadoValido = await _context.Filiados
                    .AnyAsync(f => f.Id == agendamento.FiliadoId.Value && f.PessoaId == pessoaId.Value);

                if (!filiadoValido)
                {
                    ModelState.AddModelError(nameof(Agendamento.FiliadoId), "O dependente selecionado não pertence ao usuário logado.");
                }
            }

            if (ModelState.IsValid)
            {
                _context.Add(agendamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await CarregarFiliadosSelectListAsync(pessoaId.Value, agendamento.FiliadoId);
            return View(agendamento);
        }

        // GET: Agendamento/Edit/5 (1.3 - Só do próprio dono)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamento = await _context.Agendamentos
                .FirstOrDefaultAsync(a => a.Id == id && a.PessoaId == pessoaId.Value);

            if (agendamento == null) return NotFound();

            await CarregarFiliadosSelectListAsync(pessoaId.Value, agendamento.FiliadoId);
            return View(agendamento);
        }

        // POST: Agendamento/Edit/5 (1.3, 2.1 e 2.3)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,NomeCliente,DataHora,Ativo,Local,Profissional,TipoServico,ValorServico,TaxaReservaPercentual,TaxaCancelamento,Avaliacao,FiliadoId")]
            Agendamento agendamento)
        {
            if (id != agendamento.Id) return NotFound();

            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamentoExistente = await _context.Agendamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id && a.PessoaId == pessoaId.Value);

            if (agendamentoExistente == null) return NotFound();

            agendamento.PessoaId = agendamentoExistente.PessoaId ?? pessoaId.Value;

            if (agendamento.FiliadoId.HasValue)
            {
                var filiadoValido = await _context.Filiados
                    .AnyAsync(f => f.Id == agendamento.FiliadoId.Value && f.PessoaId == pessoaId.Value);

                if (!filiadoValido)
                {
                    ModelState.AddModelError(nameof(Agendamento.FiliadoId), "O dependente selecionado não pertence ao usuário logado.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(agendamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await AgendamentoPertenceAoUsuarioAsync(agendamento.Id, pessoaId.Value))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await CarregarFiliadosSelectListAsync(pessoaId.Value, agendamento.FiliadoId);
            return View(agendamento);
        }

        // GET: Agendamento/Delete/5 (1.3 - Só do próprio dono)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Pessoa)
                .Include(a => a.Filiado)
                .FirstOrDefaultAsync(a => a.Id == id && a.PessoaId == pessoaId.Value);

            if (agendamento == null) return NotFound();

            return View(agendamento);
        }

        // POST: Agendamento/Delete/5 (1.3 - Só do próprio dono)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var agendamento = await _context.Agendamentos
                .FirstOrDefaultAsync(a => a.Id == id && a.PessoaId == pessoaId.Value);

            if (agendamento != null)
            {
                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private Task<bool> AgendamentoPertenceAoUsuarioAsync(int id, int pessoaId)
        {
            return _context.Agendamentos.AnyAsync(e => e.Id == id && e.PessoaId == pessoaId);
        }
    }
}