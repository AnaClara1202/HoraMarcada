using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o seu e-mail.")]
        [EmailAddress(ErrorMessage = "E-mail inválido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Informe a sua senha.")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = string.Empty;

        [Display(Name = "Lembrar de mim")]
        public bool LembrarMe { get; set; }
    }
}