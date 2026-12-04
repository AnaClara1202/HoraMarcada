using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.ViewModels
{
    public class EstabelecimentoViewModel : EnderecoCampos
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Informe o nome do estabelecimento.")]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        public bool Ativo { get; set; } = true;

        // Contato do estabelecimento (aparece na página pública da empresa)
        [MaxLength(20)]
        [Display(Name = "Celular")]
        public string? Celular { get; set; }

        [MaxLength(20)]
        [Display(Name = "WhatsApp")]
        public string? Whatsapp { get; set; }

        [MaxLength(20)]
        [Display(Name = "Telefone fixo")]
        public string? TelefoneFixo { get; set; }
    }
}
