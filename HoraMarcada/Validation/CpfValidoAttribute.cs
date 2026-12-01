using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HoraMarcada.Validation
{
    public class CpfValidoAttribute : ValidationAttribute
    {
        public CpfValidoAttribute()
        {
            ErrorMessage = "CPF inválido.";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success; // O [Required] cuida da obrigatoriedade

            var cpf = Regex.Replace(value.ToString()!, "[^0-9]", "");

            if (cpf.Length != 11)
                return new ValidationResult(ErrorMessage);

            // Rejeita sequências repetidas (00000000000, 11111111111, etc.)
            if (cpf.Distinct().Count() == 1)
                return new ValidationResult(ErrorMessage);

            // 1º dígito verificador
            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if ((cpf[9] - '0') != digito1)
                return new ValidationResult(ErrorMessage);

            // 2º dígito verificador
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            if ((cpf[10] - '0') != digito2)
                return new ValidationResult(ErrorMessage);

            return ValidationResult.Success;
        }
    }
}