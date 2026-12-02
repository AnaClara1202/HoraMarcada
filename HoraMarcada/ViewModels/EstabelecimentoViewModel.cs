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
    }
}
