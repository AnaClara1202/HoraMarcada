using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HoraMarcada.Data;

namespace HoraMarcada.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PessoaController : Controller
    {
        private readonly AppDbContext _context;

        public PessoaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _context.Pessoas
                .Include(static p => p.Usuario)
                .ToListAsync();

            return View(lista);
        }
    }
}