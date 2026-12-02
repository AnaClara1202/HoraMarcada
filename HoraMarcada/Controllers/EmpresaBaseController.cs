using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HoraMarcada.Controllers
{
    // Base para todas as telas do painel da empresa.
    // Só entra quem fez login como Empresa.
    [Authorize(Roles = "Empresa")]
    public abstract class EmpresaBaseController : Controller
    {
        // Id da empresa logada (gravado como claim no login)
        protected int EmpresaId =>
            int.TryParse(User.FindFirst("EmpresaId")?.Value, out var id) ? id : 0;
    }
}
