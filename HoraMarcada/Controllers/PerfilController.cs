using System.Security.Claims;
using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly AppDbContext _context;

        public PerfilController(AppDbContext context)
        {
            _context = context;
        }

        private int? ObterPessoaIdLogada()
        {
            var valorClaim = User.FindFirstValue("PessoaId");
            return int.TryParse(valorClaim, out var pessoaId) ? pessoaId : null;
        }

        // GET: /Perfil
        public async Task<IActionResult> Index()
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var pessoa = await _context.Pessoas
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == pessoaId.Value);

            if (pessoa == null) return NotFound();

            var dependentes = await _context.Filiados
                .Where(f => f.PessoaId == pessoaId.Value)
                .OrderBy(f => f.Nome)
                .ThenBy(f => f.Sobrenome)
                .ToListAsync();

            ViewBag.Dependentes = dependentes;
            ViewBag.NovoDependente = new Filiado
            {
                PessoaId = pessoa.Id,
                Pessoa = pessoa,
                DataNascimento = HoraMarcada.Helpers.HorarioBrasil.Padrao.Hoje.AddYears(-10)
            };

            return View(pessoa);
        }

        // POST: /Perfil/AdicionarDependente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdicionarDependente(
            [Bind("Nome,Sobrenome,DataNascimento,CPF")] Filiado novoDependente)
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var pessoa = await _context.Pessoas
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(p => p.Id == pessoaId.Value);

            if (pessoa == null) return NotFound();

            novoDependente.PessoaId = pessoaId.Value;
            novoDependente.Pessoa = pessoa;

            // CPF sempre só com números, para o índice único funcionar
            novoDependente.CPF = HoraMarcada.Helpers.Documento.NormalizarCpf(novoDependente.CPF);

            if (novoDependente.CPF != null &&
                await _context.Filiados.AnyAsync(f => f.CPF == novoDependente.CPF))
            {
                ModelState.AddModelError("CPF", "Este CPF já está cadastrado como dependente.");
            }

            if (ModelState.IsValid)
            {
                _context.Filiados.Add(novoDependente);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Dependente adicionado ao seu perfil.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Dependentes = await _context.Filiados
                .Where(f => f.PessoaId == pessoaId.Value)
                .OrderBy(f => f.Nome)
                .ThenBy(f => f.Sobrenome)
                .ToListAsync();

            ViewBag.NovoDependente = novoDependente;
            TempData["ErroDependente"] = "Verifique os campos do dependente antes de salvar.";

            return View("Index", pessoa);
        }

        // POST: /Perfil/RemoverDependente/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoverDependente(int id)
        {
            var pessoaId = ObterPessoaIdLogada();
            if (pessoaId == null) return Forbid();

            var dependente = await _context.Filiados
                .FirstOrDefaultAsync(f => f.Id == id && f.PessoaId == pessoaId.Value);

            if (dependente != null)
            {
                var possuiAgendamento = await _context.Agendamentos
                    .AnyAsync(a => a.FiliadoId == dependente.Id && a.PessoaId == pessoaId.Value);

                if (possuiAgendamento)
                {
                    TempData["ErroDependente"] = "Não é possível remover um dependente que possui agendamentos.";
                    return RedirectToAction(nameof(Index));
                }

                _context.Filiados.Remove(dependente);
                await _context.SaveChangesAsync();
                TempData["Sucesso"] = "Dependente removido.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}