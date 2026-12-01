using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Estabelecimento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do estabelecimento é obrigatório.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [MaxLength(250)]
        public string? Endereco { get; set; }
    }
}