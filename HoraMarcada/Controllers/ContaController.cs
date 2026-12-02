using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HoraMarcada.Data;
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

            return RedirectToAction("Index", "Agendamento");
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

            return RedirectToAction("Index", "Agendamento");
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

        private async Task EntrarNoSistemaAsync(Usuario usuario, bool lembrarMe)
        {
            var nomeExibicao = usuario.Pessoa?.Nome ?? usuario.Email;

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                new Claim(ClaimTypes.Name, nomeExibicao),
                new Claim(ClaimTypes.Email, usuario.Email),
                new Claim(ClaimTypes.Role, usuario.Tipo.ToString())
            };

            if (usuario.Pessoa != null)
            {
                claims.Add(new Claim("PessoaId", usuario.Pessoa.Id.ToString()));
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