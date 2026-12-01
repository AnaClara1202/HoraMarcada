using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Servico
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do serviço é obrigatório.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Range(5, 480, ErrorMessage = "A duração deve ser entre 5 e 480 minutos.")]
        public int DuracaoMinutos { get; set; } = 30;

        [Range(0, 999999.99)]
        public decimal Valor { get; set; }

        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }
    }
}