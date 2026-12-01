using HoraMarcada.Models;

namespace HoraMarcada.ViewModels
{
    public class PainelEmpresaViewModel
    {
        public string NomeEmpresa { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        // "dia" ou "semana"
        public string Visao { get; set; } = "dia";
        public DateTime Inicio { get; set; }
        public DateTime Fim { get; set; }

        public int TotalEstabelecimentos { get; set; }
        public int TotalServicos { get; set; }
        public int TotalPendentes { get; set; }

        public List<Agendamento> Agendamentos { get; set; } = new();
    }
}
