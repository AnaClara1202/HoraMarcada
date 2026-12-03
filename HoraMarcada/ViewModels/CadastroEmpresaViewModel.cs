using System.ComponentModel.DataAnnotations;
using HoraMarcada.Validation;

namespace HoraMarcada.ViewModels
{
    // Cadastro de empresa: cria Usuario (Tipo = Empresa) + Empresa + 1º Estabelecimento.
    public class CadastroEmpresaViewModel : EnderecoCampos
    {
        // --- Empresa ---
        [Required(ErrorMessage = "Informe o nome fantasia.")]
        [MaxLength(150)]
        [Display(Name = "Nome fantasia")]
        public string NomeFantasia { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a razão social.")]
        [MaxLength(200)]
        [Display(Name = "Razão social")]
        public string RazaoSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe o CNPJ.")]
        [MaxLength(18)]
        [CnpjValido(ErrorMessage = "Informe um CNPJ válido.")]
        [Display(Name = "CNPJ")]
        public string CNPJ { get; set; } = string.Empty;

        // --- 1º Estabelecimento ---
        [Required(ErrorMessage = "Informe o nome do estabelecimento.")]
        [MaxLength(150)]
        [Display(Name = "Nome do estabelecimento")]
        public string NomeEstabelecimento { get; set; } = string.Empty;

        // --- Login ---
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [MaxLength(150)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(6, ErrorMessage = "A senha deve ter pelo menos 6 caracteres.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme a sua senha.")]
        [Compare("Senha", ErrorMessage = "As senhas não conferem.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar senha")]
        public string ConfirmarSenha { get; set; } = string.Empty;
    }
}