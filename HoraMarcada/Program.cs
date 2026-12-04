using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HoraMarcada.Data;
using HoraMarcada.Helpers;
using HoraMarcada.Models;
using HoraMarcada.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("String de conexão não encontrada.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString));

builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Conta/Login";
        options.LogoutPath = "/Conta/Logout";
        options.AccessDeniedPath = "/Conta/AcessoNegado";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

// Relógio no fuso de São Paulo (o servidor pode estar em UTC)
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<HorarioBrasil>();

// Guarda as tentativas de login erradas (bloqueio temporário)
builder.Services.AddMemoryCache();

builder.Services.AddScoped<AgendamentoService>();

var app = builder.Build();

// Cultura pt-BR (datas, dias da semana, R$), mas com PONTO como separador decimal
// nos números, porque os campos <input type="number"> enviam "10.50".
var cultura = (CultureInfo)CultureInfo.GetCultureInfo("pt-BR").Clone();
cultura.NumberFormat.NumberDecimalSeparator = ".";
cultura.NumberFormat.NumberGroupSeparator = "";
CultureInfo.DefaultThreadCurrentCulture = cultura;
CultureInfo.DefaultThreadCurrentUICulture = cultura;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture(cultura),
    SupportedCultures = new[] { cultura },
    SupportedUICultures = new[] { cultura }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Página pública da empresa: /barbearia-do-ze
// Fica depois da rota padrão, então /Agendamento, /Conta etc. continuam indo para os controllers.
app.MapControllerRoute(
    name: "publico",
    pattern: "{slug}",
    defaults: new { controller = "Publico", action = "Index" });

// Conta de admin (se Admin:Email e Admin:Senha estiverem configurados)
await AdminSeed.CriarAdminAsync(app.Services);

app.Run();