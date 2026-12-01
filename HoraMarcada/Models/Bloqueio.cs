using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Bloqueio
    {
        public int Id { get; set; }

        public int EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        public DateTime DataHoraInicio { get; set; }

        public DateTime DataHoraFim { get; set; }

        [MaxLength(200)]
        public string? Motivo { get; set; }
    }
}