using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache _cache;

        // Bloqueio por tentativas: 5 senhas erradas seguidas bloqueiam o e-mail por 15 minutos
        private const int MaxTentativasLogin = 5;
        private static readonly TimeSpan TempoBloqueioLogin = TimeSpan.FromMinutes(15);

        public ContaController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher, IMemoryCache cache)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _cache = cache;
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
            var chaveTentativas = $"login-tentativas:{emailNormalizado}";

            // Bloqueio por excesso de tentativas erradas
            if (_cache.TryGetValue(chaveTentativas, out int tentativas) && tentativas >= MaxTentativasLogin)
            {
                ModelState.AddModelError(string.Empty,
                    $"Muitas tentativas de login. Aguarde {TempoBloqueioLogin.TotalMinutes:0} minutos e tente de novo.");
                return View(model);
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Pessoa)
                .Include(u => u.Empresa)
                .FirstOrDefaultAsync(u => u.Email.ToLower() == emailNormalizado);

            var senhaCorreta = usuario != null &&
                _passwordHasher.VerifyHashedPassword(usuario, usuario.Senha, model.Senha) != PasswordVerificationResult.Failed;

            if (usuario == null || !senhaCorreta)
            {
                _cache.Set(chaveTentativas, tentativas + 1, TempoBloqueioLogin);
                ModelState.AddModelError(string.Empty, "E-mail ou senha inválidos.");
                return View(model);
            }

            // Conta desativada ou bloqueada não entra
            if (!string.Equals(usuario.Status, "Ativo", StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError(string.Empty, "Esta conta está inativa. Fale com o suporte.");
                return View(model);
            }

            _cache.Remove(chaveTentativas);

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
                DataCriacao = HoraMarcada.Helpers.HorarioBrasil.Padrao.Agora,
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
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                // Duas pessoas cadastrando o mesmo e-mail ou CPF ao mesmo tempo:
                // o índice único do banco barra a segunda
                ModelState.AddModelError(string.Empty, "Este e-mail ou CPF acabou de ser cadastrado. Confira os dados ou faça login.");
                return View(model);
            }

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

            var email = model.Email.Trim().ToLowerInvariant();
            // CNPJ sempre só com letras maiúsculas e números, para o índice único funcionar
            var cnpj = Documento.NormalizarCnpj(model.CNPJ);

            if (await _context.Usuarios.AnyAsync(u => u.Email.ToLower() == email))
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
                    DataCriacao = HoraMarcada.Helpers.HorarioBrasil.Padrao.Agora,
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

        // Empresa vai para o painel; admin para a lista de pessoas; cliente para "Meus agendamentos"
        private IActionResult RedirecionarPorPerfil(TipoUsuario tipo)
        {
            return tipo switch
            {
                TipoUsuario.Empresa => RedirectToAction("Index", "Empresa"),
                TipoUsuario.Admin => RedirectToAction("Index", "Pessoa"),
                _ => RedirectToAction("Index", "Agendamento")
            };
        }

        private async Task EntrarNoSistemaAsync(Usuario usuario, bool lembrarMe)
        {
            var nomeExibicao = usuario.Pessoa?.Nome ?? usuario.Empresa?.NomeFantasia ?? usuario.Email;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, nomeExibicao),
                new Claim(ClaimTypes.Email, usuario.Email),
                // Papel do usuário: faz o [Authorize(Roles = ...)] e o User.IsInRole funcionarem
                new Claim(ClaimTypes.Role, usuario.Tipo.ToString())
            };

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