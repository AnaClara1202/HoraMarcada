using HoraMarcada.Data;
using HoraMarcada.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Controllers
{
    // Área do cliente ("Meus agendamentos")
    [Authorize(Roles = "Cliente")]
    public class AgendamentoController : Controller
    {
        private readonly AppDbContext _context;

        public AgendamentoController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Agendamento
        public async Task<IActionResult> Index()
        {
            var agendamentos = await _context.Agendamentos
                .OrderBy(static a => a.DataHora)
                .ToListAsync();

            return View(agendamentos);
        }

        // GET: Agendamento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .Include(a => a.Servico)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamento == null) return NotFound();

            return View(agendamento);
        }

        // GET: Agendamento/Create
        public async Task<IActionResult> Create()
        {
            await CarregarServicosAsync(null);
            return View();
        }

        // POST: Agendamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("NomeCliente,DataHora,Ativo,Local,Profissional,TipoServico,ValorServico,Avaliacao,ServicoId")]
            Agendamento agendamento)
        {
            await PreencherComServicoAsync(agendamento);

            if (ModelState.IsValid)
            {
                if (int.TryParse(User.FindFirst("PessoaId")?.Value, out var pessoaId))
                    agendamento.PessoaId = pessoaId;

                agendamento.Status = StatusAgendamento.Pendente;
                _context.Add(agendamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await CarregarServicosAsync(agendamento.ServicoId);
            return View(agendamento);
        }

        // GET: Agendamento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento == null) return NotFound();

            await CarregarServicosAsync(agendamento.ServicoId);
            return View(agendamento);
        }

        // POST: Agendamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,NomeCliente,DataHora,Ativo,Local,Profissional,TipoServico,ValorServico,Avaliacao,ServicoId")]
            Agendamento agendamento)
        {
            if (id != agendamento.Id) return NotFound();

            var original = await _context.Agendamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);
            if (original == null) return NotFound();

            // Campos que o formulário não envia continuam como estavam
            agendamento.Status = original.Status;
            agendamento.PessoaId = original.PessoaId;

            if (agendamento.ServicoId == original.ServicoId)
            {
                // Mesmo serviço: mantém o valor cobrado no momento da marcação
                agendamento.ValorServico = original.ValorServico;
                ModelState.Remove(nameof(Agendamento.ValorServico));
            }
            else
            {
                await PreencherComServicoAsync(agendamento);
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
                    if (!AgendamentoExists(agendamento.Id))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await CarregarServicosAsync(agendamento.ServicoId);
            return View(agendamento);
        }

        // GET: Agendamento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var agendamento = await _context.Agendamentos
                .FirstOrDefaultAsync(a => a.Id == id);

            if (agendamento == null) return NotFound();

            return View(agendamento);
        }

        // POST: Agendamento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var agendamento = await _context.Agendamentos.FindAsync(id);
            if (agendamento != null)
            {
                _context.Agendamentos.Remove(agendamento);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // Quando o cliente escolhe um serviço cadastrado por uma empresa,
        // copia nome, local e preço do serviço para o agendamento.
        private async Task PreencherComServicoAsync(Agendamento agendamento)
        {
            if (agendamento.ServicoId == null) return;

            var servico = await _context.Servicos
                .AsNoTracking()
                .Include(s => s.Estabelecimento)
                .FirstOrDefaultAsync(s => s.Id == agendamento.ServicoId && s.Ativo);

            if (servico == null)
            {
                ModelState.AddModelError(nameof(Agendamento.ServicoId), "Serviço indisponível.");
                return;
            }

            agendamento.TipoServico = servico.Nome;
            agendamento.Local = servico.Estabelecimento?.Nome ?? agendamento.Local;
            agendamento.ValorServico = servico.Preco; // cópia do valor cobrado agora

            ModelState.Remove(nameof(Agendamento.TipoServico));
            ModelState.Remove(nameof(Agendamento.Local));
            ModelState.Remove(nameof(Agendamento.ValorServico));
        }

        private async Task CarregarServicosAsync(int? selecionado)
        {
            var servicos = await _context.Servicos
                .AsNoTracking()
                .Include(s => s.Estabelecimento)
                .Where(s => s.Ativo && s.Estabelecimento!.Ativo)
                .OrderBy(s => s.Estabelecimento!.Nome).ThenBy(s => s.Nome)
                .ToListAsync();

            var opcoes = servicos.Select(s => new
            {
                s.Id,
                Texto = $"{s.Estabelecimento?.Nome} — {s.Nome} ({s.Preco:C})"
            });

            ViewBag.Servicos = new SelectList(opcoes, "Id", "Texto", selecionado);
        }

        private bool AgendamentoExists(int id)
        {
            return _context.Agendamentos.Any(e => e.Id == id);
        }
    }
}