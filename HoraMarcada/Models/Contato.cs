using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models
{
    public class Contato : IValidatableObject
    {
        public int Id { get; set; }

        [MaxLength(20)]
        [Display(Name = "Telefone Fixo")]
        public string? TelefoneFixo { get; set; }

        [MaxLength(20)]
        [Display(Name = "WhatsApp")]
        public string? Whatsapp { get; set; }

        [Required(ErrorMessage = "O celular é obrigatório.")]
        [MaxLength(20)]
        public string Celular { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Comercial { get; set; }

        [Display(Name = "Pessoa")]
        public int? PessoaId { get; set; }
        public Pessoa? Pessoa { get; set; }

        [Display(Name = "Estabelecimento")]
        public int? EstabelecimentoId { get; set; }
        public Estabelecimento? Estabelecimento { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (!PessoaId.HasValue && !EstabelecimentoId.HasValue)
            {
                yield return new ValidationResult(
                    "O contato deve estar vinculado a uma Pessoa ou a um Estabelecimento.",
                    new[] { nameof(PessoaId), nameof(EstabelecimentoId) });
            }
        }
    }
}