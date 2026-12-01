using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoraMarcada.Models
{
    public class Contato
    {
        [Key]
        public int Id { get; set; }

        [Display(Name = "Telefone Fixo")]
        [Phone(ErrorMessage = "Informe um telefone fixo válido.")]
        [StringLength(20, ErrorMessage = "O telefone fixo deve ter no máximo 20 caracteres.")]
        public string? TelefoneFixo { get; set; }

        [Display(Name = "WhatsApp")]
        [Phone(ErrorMessage = "Informe um número de WhatsApp válido.")]
        [StringLength(20, ErrorMessage = "O WhatsApp deve ter no máximo 20 caracteres.")]
        public string? Whatsapp { get; set; }

        [Display(Name = "Celular")]
        [Required(ErrorMessage = "O celular é obrigatório.")]
        [Phone(ErrorMessage = "Informe um número de celular válido.")]
        [StringLength(20, ErrorMessage = "O celular deve ter no máximo 20 caracteres.")]
        public string Celular { get; set; } = string.Empty;

        [Display(Name = "Comercial")]
        [Phone(ErrorMessage = "Informe um telefone comercial válido.")]
        [StringLength(20, ErrorMessage = "O telefone comercial deve ter no máximo 20 caracteres.")]
        public string? Comercial { get; set; }

        [Required]
        public int PessoaId { get; set; }

        [ForeignKey("PessoaId")]
        public Pessoa? Pessoa { get; set; }
    }
}