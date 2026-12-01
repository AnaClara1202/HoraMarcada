using System.ComponentModel.DataAnnotations;
using HoraMarcada.Models;

namespace HoraMarcada.ViewModels
{
    // Campos de endereço reaproveitados no cadastro da empresa e no estabelecimento.
    public abstract class EnderecoCampos
    {
        [Required(ErrorMessage = "Informe o CEP.")]
        [StringLength(9)]
        [Display(Name = "CEP")]
        public string Cep { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a rua.")]
        [StringLength(150)]
        [Display(Name = "Rua")]
        public string Logradouro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o número.")]
        [StringLength(10)]
        [Display(Name = "Número")]
        public string Numero { get; set; } = string.Empty;

        [StringLength(60)]
        public string? Complemento { get; set; }

        [Required(ErrorMessage = "Informe o bairro.")]
        [StringLength(80)]
        public string Bairro { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a cidade.")]
        [StringLength(80)]
        public string Cidade { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a UF.")]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "Use a sigla com 2 letras (ex.: SP).")]
        [Display(Name = "UF")]
        public string Uf { get; set; } = string.Empty;

        public void CopiarPara(Endereco endereco)
        {
            endereco.Cep = Cep.Trim();
            endereco.Logradouro = Logradouro.Trim();
            endereco.Numero = Numero.Trim();
            endereco.Complemento = string.IsNullOrWhiteSpace(Complemento) ? null : Complemento.Trim();
            endereco.Bairro = Bairro.Trim();
            endereco.Cidade = Cidade.Trim();
            endereco.Uf = Uf.Trim().ToUpperInvariant();
        }

        public void CopiarDe(Endereco endereco)
        {
            Cep = endereco.Cep;
            Logradouro = endereco.Logradouro;
            Numero = endereco.Numero;
            Complemento = endereco.Complemento;
            Bairro = endereco.Bairro;
            Cidade = endereco.Cidade;
            Uf = endereco.Uf;
        }
    }
}
