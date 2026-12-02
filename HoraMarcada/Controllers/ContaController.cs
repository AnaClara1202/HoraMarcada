using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HoraMarcada.Data;
using HoraMarcada.Helpers;
using HoraMarcada.Models;
using HoraMarcada.ViewModels;

namespace HoraMarcada.Controllers
{
    public class ContaController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public ContaController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var emailNormalizado = model.Email.Trim().ToLowerInvariant();

            var usuario = await _context.Usuarios
                .Include(u => u.Pessoa)
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
                return View(model);
            }

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, model.Senha);
            if (resultado == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
                return View(model);
            }

            await EntrarNoSistemaAsync(usuario, model.LembrarMe);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirecionarPorPerfil(usuario.Tipo);
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Cadastro()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cadastro(CadastroViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var emailNormalizado = model.Email.Trim().ToLowerInvariant();
            var cpfNormalizado = Regex.Replace(model.CPF, "[^0-9]", "");

            if (await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == emailNormalizado))
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                return View(model);
            }

            if (await _context.Pessoas.AnyAsync(p => p.CPF == cpfNormalizado || p.CPF == model.CPF.Trim()))
            {
                ModelState.AddModelError("CPF", "Este CPF já está cadastrado.");
                return View(model);
            }

            var usuario = new Usuario
            {
                Email = emailNormalizado,
                DataCriacao = DateTime.Now,
                Status = "Ativo",
                Tipo = TipoUsuario.Cliente
            };
            usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

            var pessoa = new Pessoa
            {
                Nome = model.Nome.Trim(),
                Sobrenome = model.Sobrenome.Trim(),
                CPF = cpfNormalizado,
                DataNascimento = model.DataNascimento,
                Usuario = usuario
            };

            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            usuario.Pessoa = pessoa;
            await EntrarNoSistemaAsync(usuario, false);

            return RedirecionarPorPerfil(usuario.Tipo);
        }

        // ===== Cadastro de Empresa =====

        [HttpGet]
        public IActionResult CadastroEmpresa()
        {
            return View(new CadastroEmpresaViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CadastroEmpresa(CadastroEmpresaViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var email = model.Email.Trim();
            var cnpj = model.CNPJ.Trim();

            if (await _context.Usuarios.AnyAsync(u => u.Email == email))
                ModelState.AddModelError(nameof(model.Email), "Este e-mail já está cadastrado.");

            if (await _context.Empresas.AnyAsync(e => e.CNPJ == cnpj))
                ModelState.AddModelError(nameof(model.CNPJ), "Este CNPJ já está cadastrado.");

            if (!ModelState.IsValid)
                return View(model);

            // Slug único para a URL pública (barbearia-do-ze, barbearia-do-ze-2, ...)
            var slugBase = SlugHelper.Gerar(model.NomeFantasia);
            var slug = slugBase;
            var contador = 2;
            while (await _context.Empresas.AnyAsync(e => e.Slug == slug))
            {
                slug = $"{slugBase}-{contador++}";
            }

            // Tudo numa transação só: se algo falhar, nada fica gravado pela metade
            await using var transacao = await _context.Database.BeginTransactionAsync();
            try
            {
                var usuario = new Usuario
                {
                    Email = email,
                    DataCriacao = DateTime.Now,
                    Status = "Ativo",
                    Tipo = TipoUsuario.Empresa
                };
                usuario.Senha = _passwordHasher.HashPassword(usuario, model.Senha);

                var empresa = new Empresa
                {
                    NomeFantasia = model.NomeFantasia.Trim(),
                    RazaoSocial = model.RazaoSocial.Trim(),
                    CNPJ = cnpj,
                    Slug = slug,
                    Usuario = usuario
                };

                var endereco = new Endereco();
                model.CopiarPara(endereco);

                var estabelecimento = new Estabelecimento
                {
                    Nome = model.NomeEstabelecimento.Trim(),
                    Empresa = empresa,
                    Endereco = endereco,
                    Ativo = true
                };

                _context.Estabelecimentos.Add(estabelecimento);
                await _context.SaveChangesAsync();
                await transacao.CommitAsync();

                usuario.Empresa = empresa;
                await EntrarNoSistemaAsync(usuario, false);

                return RedirecionarPorPerfil(usuario.Tipo);
            }
            catch (DbUpdateException)
            {
                await transacao.RollbackAsync();
                ModelState.AddModelError(string.Empty, "Não foi possível concluir o cadastro. Tente novamente.");
                return View(model);
            }
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult AcessoNegado()
        {
            return View();
        }

        // Empresa vai para o painel; cliente vai para "Meus agendamentos"
        private IActionResult RedirecionarPorPerfil(TipoUsuario tipo)
        {
            return tipo == TipoUsuario.Empresa
                ? RedirectToAction("Index", "Empresa")
                : RedirectToAction("Index", "Agendamento");
        }

        private async Task EntrarNoSistemaAsync(Usuario usuario, bool lembrarMe)
        {
            var nomeExibicao = usuario.Pessoa?.Nome ?? usuario.Empresa?.NomeFantasia ?? usuario.Email;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, nomeExibicao),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Tipo.ToString())
            };

            // Papel do usuário: faz o [Authorize(Roles = ...)] e o User.IsInRole funcionarem
            claims.Add(new Claim(ClaimTypes.Role, usuario.Tipo.ToString()));

            if (usuario.Pessoa != null)
            {
                claims.Add(new Claim("PessoaId", usuario.Pessoa.Id.ToString()));
            }

            if (usuario.Empresa != null)
            {
                claims.Add(new Claim("EmpresaId", usuario.Empresa.Id.ToString()));
            }

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                new AuthenticationProperties { IsPersistent = lembrarMe });
        }
    }
}