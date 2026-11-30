using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Contato
    {
        public int Id { get; set; }

        [MaxLength(20)]
        public string? TelefoneFixo { get; set; }

        [MaxLength(20)]
        public string? Whatsapp { get; set; }

        [Required(ErrorMessage = "O celular é obrigatório.")]
        [MaxLength(20)]
        public string Celular { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Comercial { get; set; }

        public int PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }
    }
}