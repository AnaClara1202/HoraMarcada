using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HoraMarcada.Data;
using HoraMarcada.Helpers;
using HoraMarcada.Models;

namespace HoraMarcada.Controllers
{
    [Authorize]
    public class FiliadoController : Controller
    {
        private readonly AppDbContext _context;

        public FiliadoController(AppDbContext context)
        {
            _context = context;
        }

        private bool EhAdmin() => User.IsInRole("Admin");

        private int? ObterPessoaIdLogada()
        {
            var claim = User.FindFirstValue("PessoaId");
            return int.TryParse(claim, out var pessoaId) ? pessoaId : null;
        }

        private async Task CarregarResponsaveisAsync(int? selecionadoId = null)
        {
            var pessoas = await _context.Pessoas
                .OrderBy(p => p.Nome)
                .ThenBy(p => p.Sobrenome)
                .Select(p => new
                {
                    p.Id,
                    NomeCompleto = p.Nome + " " + p.Sobrenome
                })
                .ToListAsync();

            ViewData["PessoaId"] = new SelectList(pessoas, "Id", "NomeCompleto", selecionadoId);
        }

        // GET: Filiado
        public async Task<IActionResult> Index()
        {
            var query = _context.Filiados
                .Include(f => f.Pessoa)
                .AsQueryable();

            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (!pessoaId.HasValue)
                    return Forbid();

                query = query.Where(f => f.PessoaId == pessoaId.Value);
            }

            var lista = await query
                .OrderBy(f => f.Nome)
                .ThenBy(f => f.Sobrenome)
                .ToListAsync();

            return View(lista);
        }

        // GET: Filiado/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var filiado = await _context.Filiados
                .Include(f => f.Pessoa)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (filiado == null)
                return NotFound();

            if (!EhAdmin() && filiado.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            return View(filiado);
        }

        // GET: Filiado/Create
        public async Task<IActionResult> Create()
        {
            if (EhAdmin())
            {
                await CarregarResponsaveisAsync();
                return View();
            }

            var pessoaId = ObterPessoaIdLogada();
            if (!pessoaId.HasValue)
                return Forbid();

            return View(new Filiado { PessoaId = pessoaId.Value });
        }

        // POST: Filiado/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nome,Sobrenome,DataNascimento,CPF,PessoaId")] Filiado filiado)
        {
            if (!EhAdmin())
            {
                var pessoaId = ObterPessoaIdLogada();
                if (!pessoaId.HasValue)
                    return Forbid();

                filiado.PessoaId = pessoaId.Value;
            }
            else if (!await _context.Pessoas.AnyAsync(p => p.Id == filiado.PessoaId))
            {
                ModelState.AddModelError("PessoaId", "Selecione um titular responsável válido.");
            }

            // CPF sempre só com números, para o índice único funcionar
            filiado.CPF = Documento.NormalizarCpf(filiado.CPF);

            if (filiado.CPF != null && await _context.Filiados.AnyAsync(f => f.CPF == filiado.CPF))
                ModelState.AddModelError("CPF", "Este CPF já está cadastrado como dependente.");

            if (!ModelState.IsValid)
            {
                if (EhAdmin())
                    await CarregarResponsaveisAsync(filiado.PessoaId);
                return View(filiado);
            }

            filiado.Nome = filiado.Nome.Trim();
            filiado.Sobrenome = filiado.Sobrenome.Trim();

            _context.Filiados.Add(filiado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Filiado/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var filiado = await _context.Filiados.FindAsync(id);
            if (filiado == null)
                return NotFound();

            if (!EhAdmin() && filiado.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            if (EhAdmin())
                await CarregarResponsaveisAsync(filiado.PessoaId);

            return View(filiado);
        }

        // POST: Filiado/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Sobrenome,DataNascimento,CPF,PessoaId")] Filiado filiado)
        {
            if (id != filiado.Id)
                return NotFound();

            var existente = await _context.Filiados.AsNoTracking().FirstOrDefaultAsync(f => f.Id == id);
            if (existente == null)
                return NotFound();

            if (!EhAdmin() && existente.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            // Usuário comum não pode transferir dependente para outra Pessoa
            filiado.PessoaId = EhAdmin() ? filiado.PessoaId : existente.PessoaId;

            if (EhAdmin() && !await _context.Pessoas.AnyAsync(p => p.Id == filiado.PessoaId))
            {
                ModelState.AddModelError("PessoaId", "Selecione um titular responsável válido.");
            }

            filiado.CPF = Documento.NormalizarCpf(filiado.CPF);

            if (filiado.CPF != null && await _context.Filiados.AnyAsync(f => f.CPF == filiado.CPF && f.Id != filiado.Id))
                ModelState.AddModelError("CPF", "Este CPF já está cadastrado como dependente.");

            if (!ModelState.IsValid)
            {
                if (EhAdmin())
                    await CarregarResponsaveisAsync(filiado.PessoaId);
                return View(filiado);
            }

            filiado.Nome = filiado.Nome.Trim();
            filiado.Sobrenome = filiado.Sobrenome.Trim();

            _context.Update(filiado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Filiado/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var filiado = await _context.Filiados
                .Include(f => f.Pessoa)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (filiado == null)
                return NotFound();

            if (!EhAdmin() && filiado.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            return View(filiado);
        }

        // POST: Filiado/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var filiado = await _context.Filiados.FindAsync(id);
            if (filiado == null)
                return NotFound();

            if (!EhAdmin() && filiado.PessoaId != ObterPessoaIdLogada())
                return Forbid();

            // Dependente com agendamentos não pode ser apagado (o banco recusa e daria erro 500)
            if (await _context.Agendamentos.AnyAsync(a => a.FiliadoId == filiado.Id))
            {
                TempData["Erro"] = "Não é possível excluir um dependente que possui agendamentos.";
                return RedirectToAction(nameof(Index));
            }

            _context.Filiados.Remove(filiado);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}