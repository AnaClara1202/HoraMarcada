using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Servico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do serviço é obrigatório.")]
        [MaxLength(150)]
        [Display(Name = "Nome")]
        public string Nome { get; set; } = string.Empty;

        [Range(5, 480, ErrorMessage = "A duração deve ser entre 5 e 480 minutos.")]
        [Display(Name = "Duração (minutos)")]
        public int DuracaoMinutos { get; set; } = 30;

        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        [Display(Name = "Valor (R$)")]
        public decimal Valor { get; set; }

        [Range(0, 100, ErrorMessage = "A taxa deve estar entre 0% e 100%.")]
        [Display(Name = "Taxa de reserva (%)")]
        public decimal TaxaReservaPercentual { get; set; }

        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        [Display(Name = "Taxa de cancelamento (R$)")]
        public decimal TaxaCancelamento { get; set; }

        [Display(Name = "Ativo")]
        public bool Ativo { get; set; } = true;

        [Display(Name = "Estabelecimento")]
        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        public ICollection<Agendamento> Agendamentos { get; set; } = new List<Agendamento>();
    }
}
