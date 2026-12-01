using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Agendamento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [MaxLength(150)]
        public string NomeCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data e hora são obrigatórias.")]
        public DateTime DataHora { get; set; }

        [Required(ErrorMessage = "O tipo de serviço é obrigatório.")]
        [MaxLength(150)]
        public string TipoServico { get; set; } = string.Empty;

        [Required(ErrorMessage = "O profissional é obrigatório.")]
        [MaxLength(150)]
        public string Profissional { get; set; } = string.Empty;

        [Required(ErrorMessage = "O local é obrigatório.")]
        [MaxLength(150)]
        public string Local { get; set; } = string.Empty;

        // Cópia do valor cobrado no momento da marcação.
        // Preço e taxas oficiais ficam no Servico.
        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        [Display(Name = "Valor cobrado")]
        public decimal ValorServico { get; set; }

        public StatusAgendamento Status { get; set; } = StatusAgendamento.Pendente;

        [Range(1, 5, ErrorMessage = "A avaliação deve ser entre 1 e 5.")]
        public int? Avaliacao { get; set; }

        public bool Ativo { get; set; } = true;

        public int? PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }

        [Display(Name = "Serviço")]
        public int? ServicoId { get; set; }
        public Servico? Servico { get; set; }
    }

    public enum StatusAgendamento
    {
        Pendente = 1,
        Confirmado = 2,
        Cancelado = 3,
        Concluido = 4,
        Falta = 5
    }

    public static class StatusAgendamentoExtensions
    {
        // Nome para mostrar na tela
        public static string Nome(this StatusAgendamento status) => status switch
        {
            StatusAgendamento.Pendente => "Pendente",
            StatusAgendamento.Confirmado => "Confirmado",
            StatusAgendamento.Cancelado => "Cancelado",
            StatusAgendamento.Concluido => "Concluído",
            StatusAgendamento.Falta => "Falta",
            _ => status.ToString()
        };

        // Classe de cor (Bootstrap) para o selo de status
        public static string CorBadge(this StatusAgendamento status) => status switch
        {
            StatusAgendamento.Pendente => "bg-warning text-dark",
            StatusAgendamento.Confirmado => "bg-primary",
            StatusAgendamento.Cancelado => "bg-secondary",
            StatusAgendamento.Concluido => "bg-success",
            StatusAgendamento.Falta => "bg-danger",
            _ => "bg-light text-dark"
        };
    }
}
