using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HoraMarcada.Validation
{
    public class CnpjValidoAttribute : ValidationAttribute
    {
        private static readonly Regex FormatoAlfanumerico =
            new(@"^[0-9A-Z]{12}[0-9]{2}$", RegexOptions.Compiled);

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return ValidationResult.Success; // Deixa o [Required] cuidar da obrigatoriedade

            var cnpj = Regex.Replace(value.ToString()!.ToUpperInvariant(), @"[^0-9A-Z]", "");

            if (!FormatoAlfanumerico.IsMatch(cnpj))
                return new ValidationResult(ErrorMessage ?? "Informe um CNPJ válido (numérico ou alfanumérico).");

            // Rejeita sequências repetidas (ex.: 00000000000000)
            if (cnpj.Distinct().Count() == 1)
                return new ValidationResult(ErrorMessage ?? "Informe um CNPJ válido.");

            int[] pesos1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
            int[] pesos2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

            int soma1 = 0;
            for (int i = 0; i < 12; i++)
                soma1 += (cnpj[i] - 48) * pesos1[i];

            int resto1 = soma1 % 11;
            int dv1 = resto1 < 2 ? 0 : 11 - resto1;

            if ((cnpj[12] - '0') != dv1)
                return new ValidationResult(ErrorMessage ?? "CNPJ inválido.");

            int soma2 = 0;
            for (int i = 0; i < 13; i++)
                soma2 += (cnpj[i] - 48) * pesos2[i];

            int resto2 = soma2 % 11;
            int dv2 = resto2 < 2 ? 0 : 11 - resto2;

            if ((cnpj[13] - '0') != dv2)
                return new ValidationResult(ErrorMessage ?? "CNPJ inválido.");

            return ValidationResult.Success;
        }
    }
}