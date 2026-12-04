using HoraMarcada.Data;
using HoraMarcada.Models;
using HoraMarcada.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    public class EstabelecimentoController : EmpresaBaseController
    {
        private readonly AppDbContext _context;

        public EstabelecimentoController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var lista = await _context.Estabelecimentos
                .AsNoTracking()
                .Include(e => e.Endereco)
                .Where(e => e.EmpresaId == EmpresaId)
                .OrderBy(e => e.Nome)
                .ToListAsync();

            return View(lista);
        }

        public IActionResult Create()
        {
            return View("Form", new EstabelecimentoViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EstabelecimentoViewModel model)
        {
            if (!ModelState.IsValid) return View("Form", model);

            var endereco = new Endereco();
            model.CopiarPara(endereco);

            var estabelecimento = new Estabelecimento
            {
                EmpresaId = EmpresaId,
                Nome = model.Nome.Trim(),
                Ativo = model.Ativo,
                Endereco = endereco
            };
            SalvarContato(estabelecimento, model);

            _context.Estabelecimentos.Add(estabelecimento);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Estabelecimento cadastrado.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var estabelecimento = await BuscarAsync(id);
            if (estabelecimento == null) return NotFound();

            var model = new EstabelecimentoViewModel
            {
                Id = estabelecimento.Id,
                Nome = estabelecimento.Nome,
                Ativo = estabelecimento.Ativo
            };
            if (estabelecimento.Endereco != null) model.CopiarDe(estabelecimento.Endereco);

            var contato = estabelecimento.Contatos.FirstOrDefault();
            if (contato != null)
            {
                model.Celular = contato.Celular;
                model.Whatsapp = contato.Whatsapp;
                model.TelefoneFixo = contato.TelefoneFixo;
            }

            return View("Form", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EstabelecimentoViewModel model)
        {
            if (id != model.Id) return NotFound();
            if (!ModelState.IsValid) return View("Form", model);

            var estabelecimento = await BuscarAsync(id);
            if (estabelecimento == null) return NotFound();

            estabelecimento.Nome = model.Nome.Trim();
            estabelecimento.Ativo = model.Ativo;
            estabelecimento.Endereco ??= new Endereco();
            model.CopiarPara(estabelecimento.Endereco);
            SalvarContato(estabelecimento, model);

            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Estabelecimento atualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var estabelecimento = await BuscarAsync(id);
            if (estabelecimento == null) return NotFound();

            var total = await _context.Estabelecimentos.CountAsync(e => e.EmpresaId == EmpresaId);
            if (total <= 1)
            {
                TempData["Erro"] = "A empresa precisa ter pelo menos um estabelecimento. Desative-o em vez de excluir.";
                return RedirectToAction(nameof(Index));
            }

            // Com agendamentos (direto ou nos serviços dele), o banco recusa a exclusão
            var possuiAgendamentos = await _context.Agendamentos.AnyAsync(a =>
                a.EstabelecimentoId == estabelecimento.Id ||
                (a.Servico != null && a.Servico.EstabelecimentoId == estabelecimento.Id));

            if (possuiAgendamentos)
            {
                TempData["Erro"] = "Este estabelecimento já tem agendamentos e não pode ser excluído. Desative-o (desmarque \"Ativo\") para ele não aparecer mais para os clientes.";
                return RedirectToAction(nameof(Index));
            }

            var endereco = estabelecimento.Endereco;
            _context.Estabelecimentos.Remove(estabelecimento);
            if (endereco != null) _context.Enderecos.Remove(endereco);
            await _context.SaveChangesAsync();

            TempData["Mensagem"] = "Estabelecimento excluído.";
            return RedirectToAction(nameof(Index));
        }

        private Task<Estabelecimento?> BuscarAsync(int id)
        {
            return _context.Estabelecimentos
                .Include(e => e.Endereco)
                .Include(e => e.Contatos)
                .FirstOrDefaultAsync(e => e.Id == id && e.EmpresaId == EmpresaId);
        }

        // Um contato por estabelecimento: cria, atualiza ou remove (se tudo vier em branco)
        private void SalvarContato(Estabelecimento estabelecimento, EstabelecimentoViewModel model)
        {
            static string? Limpo(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();

            var celular = Limpo(model.Celular);
            var whatsapp = Limpo(model.Whatsapp);
            var fixo = Limpo(model.TelefoneFixo);
            var contato = estabelecimento.Contatos.FirstOrDefault();

            if (celular == null && whatsapp == null && fixo == null)
            {
                if (contato != null) _context.Contatos.Remove(contato);
                return;
            }

            if (contato == null)
            {
                contato = new Contato();
                estabelecimento.Contatos.Add(contato);
            }

            contato.Celular = celular ?? string.Empty;
            contato.Whatsapp = whatsapp;
            contato.TelefoneFixo = fixo;
        }
    }
}
