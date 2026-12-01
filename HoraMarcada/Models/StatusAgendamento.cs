namespace HoraMarcada.Models
{
    public enum StatusAgendamento
    {
        Pendente = 0,
        Confirmado = 1,
        Cancelado = 2,
        Concluido = 3,
        Faltou = 4
    }
}
namespace HoraMarcada.Models
{
    public static class StatusAgendamentoExtensions
    {
        // Nome para mostrar na tela
        public static string Nome(this StatusAgendamento status) => status switch
        {
            StatusAgendamento.Pendente => "Pendente",
            StatusAgendamento.Confirmado => "Confirmado",
            StatusAgendamento.Cancelado => "Cancelado",
            StatusAgendamento.Concluido => "Concluído",
            StatusAgendamento.Faltou => "Faltou",
            _ => status.ToString()
        };

        // Classe de cor (Bootstrap) para o selo de status
        public static string CorBadge(this StatusAgendamento status) => status switch
        {
            StatusAgendamento.Pendente => "bg-warning text-dark",
            StatusAgendamento.Confirmado => "bg-primary",
            StatusAgendamento.Cancelado => "bg-secondary",
            StatusAgendamento.Concluido => "bg-success",
            StatusAgendamento.Faltou => "bg-danger",
            _ => "bg-light text-dark"
        };
    }
}
