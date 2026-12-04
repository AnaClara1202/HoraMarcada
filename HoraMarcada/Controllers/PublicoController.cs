using HoraMarcada.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    // Página pública da empresa (/barbearia-do-ze): qualquer pessoa vê, sem login.
    [AllowAnonymous]
    public class PublicoController : Controller
    {
        private readonly AppDbContext _context;

        public PublicoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /{slug}
        public async Task<IActionResult> Index(string slug)
        {
            if (string.IsNullOrWhiteSpace(slug)) return NotFound();

            var empresa = await _context.Empresas
                .AsNoTracking()
                .AsSplitQuery()
                .Include(e => e.Estabelecimentos.Where(est => est.Ativo))
                    .ThenInclude(est => est.Endereco)
                .Include(e => e.Estabelecimentos.Where(est => est.Ativo))
                    .ThenInclude(est => est.Contatos)
                .Include(e => e.Estabelecimentos.Where(est => est.Ativo))
                    .ThenInclude(est => est.Servicos.Where(s => s.Ativo))
                .Include(e => e.Estabelecimentos.Where(est => est.Ativo))
                    .ThenInclude(est => est.Profissionais.Where(p => p.Ativo))
                .Include(e => e.Estabelecimentos.Where(est => est.Ativo))
                    .ThenInclude(est => est.Horarios.Where(h => h.ProfissionalId == null))
                .FirstOrDefaultAsync(e => e.Slug == slug.ToLower());

            if (empresa == null) return NotFound();

            ViewData["Title"] = empresa.NomeFantasia;
            return View(empresa);
        }
    }
}
