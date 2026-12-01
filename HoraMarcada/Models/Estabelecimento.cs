using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Estabelecimento
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O nome do estabelecimento é obrigatório.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Display(Name = "Endereço")]
        public int? EnderecoId { get; set; }
        public Endereco? Endereco { get; set; }

        public ICollection<Contato> Contatos { get; set; } = new List<Contato>();
    }
}
