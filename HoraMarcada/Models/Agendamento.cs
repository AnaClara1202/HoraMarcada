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

        public DateTime DataHoraFim { get; set; }

        // Preenchido automaticamente pelo AgendamentoService a partir do Serviço selecionado
        [MaxLength(150)]
        public string? TipoServico { get; set; } = string.Empty;

        // Nome do profissional na hora do agendamento.
        // Preenchido automaticamente pelo AgendamentoService a partir do Profissional selecionado
        [MaxLength(150)]
        public string Profissional { get; set; } = string.Empty;

        // Profissional cadastrado pela empresa (obrigatório quando o estabelecimento tem profissionais ativos)
        [Display(Name = "Profissional")]
        public int? ProfissionalId { get; set; }
        public Profissional? ProfissionalCadastrado { get; set; }

        // Preenchido automaticamente pelo AgendamentoService a partir do Estabelecimento selecionado
        [MaxLength(150)]
        public string? Local { get; set; } = string.Empty;

        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        public decimal ValorServico { get; set; }

        [Range(0, 100, ErrorMessage = "A taxa deve estar entre 0% e 100%.")]
        public decimal TaxaReservaPercentual { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        public decimal TaxaCancelamento { get; set; }

        // Valor da reserva em reais (percentual da taxa de reserva sobre o valor do serviço)
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public decimal ValorReserva => Math.Round(ValorServico * TaxaReservaPercentual / 100m, 2);

        // Taxa de cancelamento efetivamente cobrada: cancelamento fora do prazo ou falta.
        // Vazio = nada a cobrar.
        [Display(Name = "Taxa cobrada")]
        public decimal? TaxaCancelamentoCobrada { get; set; }

        [Range(1, 5, ErrorMessage = "A avaliação deve ser entre 1 e 5.")]
        public int? Avaliacao { get; set; }

        public StatusAgendamento Status { get; set; } = StatusAgendamento.Pendente;

        public int? PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }

        [Display(Name = "Dependente")]
        public int? FiliadoId { get; set; }
        public Filiado? Filiado { get; set; }

        [Required(ErrorMessage = "Selecione um estabelecimento.")]
        [Display(Name = "Estabelecimento")]
        public int? EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        [Required(ErrorMessage = "Selecione um serviço.")]
        [Display(Name = "Serviço")]
        public int? ServicoId { get; set; }
        public Servico? Servico { get; set; }
    }
}