using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoraMarcada.Models
{
    public class Agendamento
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do cliente é obrigatório.")]
        [StringLength(120)]
        public string NomeCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "A data e hora são obrigatórias.")]
        public DateTime DataHora { get; set; }

        public bool Ativo { get; set; } = true;

        [Required(ErrorMessage = "O local é obrigatório.")]
        [StringLength(150)]
        public string Local { get; set; } = string.Empty;

        [Required(ErrorMessage = "O profissional é obrigatório.")]
        [StringLength(100)]
        public string Profissional { get; set; } = string.Empty;

        [Required(ErrorMessage = "O tipo de serviço é obrigatório.")]
        [StringLength(100)]
        public string TipoServico { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        public decimal ValorServico { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100, ErrorMessage = "A taxa de reserva deve estar entre 0% e 100%.")]
        public decimal TaxaReservaPercentual { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 999999.99, ErrorMessage = "Informe um valor válido.")]
        public decimal TaxaCancelamento { get; set; }

        // Nulo por padrão, pois o cliente só avalia depois do atendimento
        [Range(1, 5, ErrorMessage = "A avaliação deve ser de 1 a 5.")]
        public int? Avaliacao { get; set; }
    }
}
