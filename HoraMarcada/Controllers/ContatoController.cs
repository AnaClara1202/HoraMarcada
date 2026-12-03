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
    public class ContatoController : Controller
    {
        private readonly AppDbContext _context;

        public ContatoController(AppDbContext context)
        {
            _context = context;
        }

        private int? ObterPessoaIdLogada()
        {
            var valor = User.FindFirstValue("PessoaId");
            return int.TryParse(valor, out var id) ? id : null;
        }

        private bool EhAdmin() => User.IsInRole("Admin");

        private void CarregarPessoasSelectList(int? selecionadoId = null)
        {
            ViewData["PessoaId"] = new SelectList(_context.Pessoas, "Id", "Nome", selecionadoId);
        }

        // GET: Contato
        public async Task<IActionResult> Index()
        {
            var query = _context.Contatos.Include(c => c.Pessoa).AsQueryable();

            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null) return Forbid();
                query = query.Where(c => c.PessoaId == pessoaId.Value);
            }

            return View(await query.ToListAsync());
        }

        // GET: Contato/Create
        public IActionResult Create()
        {
            if (EhAdmin())
            {
                CarregarPessoasSelectList();
            }
            return View();
        }

        // POST: Contato/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TelefoneFixo,Whatsapp,Celular,Comercial,PessoaId")] Contato contato)
        {
            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null) return Forbid();

                // Vincula ao titular autenticado e revalida para satisfazer IValidatableObject
                contato.PessoaId = pessoaId.Value;
                contato.EstabelecimentoId = null;

                ModelState.Clear();
                TryValidateModel(contato);
            }

            if (ModelState.IsValid)
            {
                _context.Add(contato);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (EhAdmin())
            {
                CarregarPessoasSelectList(contato.PessoaId);
            }
            return View(contato);
        }

        // GET: Contato/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null) return NotFound();

            if (!EhAdmin() && contato.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            if (EhAdmin())
            {
                CarregarPessoasSelectList(contato.PessoaId);
            }
            return View(contato);
        }

        // POST: Contato/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,TelefoneFixo,Whatsapp,Celular,Comercial,PessoaId")] Contato contato)
        {
            if (id != contato.Id) return NotFound();

            var existente = await _context.Contatos.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (existente == null) return NotFound();

            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (pessoaId == null || existente.PessoaId != pessoaId.Value)
                    return Forbid();

                // Mantém o vínculo com o titular autenticado e revalida o modelo
                contato.PessoaId = pessoaId.Value;
                contato.EstabelecimentoId = null;

                ModelState.Clear();
                TryValidateModel(contato);
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(contato);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Contatos.Any(e => e.Id == contato.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (EhAdmin())
            {
                CarregarPessoasSelectList(contato.PessoaId);
            }
            return View(contato);
        }

        // GET: Contato/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var contato = await _context.Contatos
                .Include(c => c.Pessoa)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (contato == null) return NotFound();

            if (!EhAdmin() && contato.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            return View(contato);
        }

        // POST: Contato/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var contato = await _context.Contatos.FindAsync(id);
            if (contato == null) return NotFound();

            if (!EhAdmin() && contato.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            _context.Contatos.Remove(contato);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}