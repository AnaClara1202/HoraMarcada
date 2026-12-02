using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HoraMarcada.Validation
{
    public class CpfValidoAttribute : ValidationAttribute
    {
        public CpfValidoAttribute()
        {
            ErrorMessage = "Informe um CPF válido.";
        }

        public override bool IsValid(object? value)
        {
            if (value == null) return false;

            var cpf = Regex.Replace(value.ToString() ?? string.Empty, "[^0-9]", "");
            if (cpf.Length != 11) return false;

            // Rejeita sequências repetidas (00000000000, 11111111111, etc.)
            if (cpf.Distinct().Count() == 1) return false;

            int[] mult1 = { 10, 9, 8, 7, 6, 5, 4, 3, 2 };
            int[] mult2 = { 11, 10, 9, 8, 7, 6, 5, 4, 3, 2 };

            var temp = cpf[..9];
            var soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (temp[i] - '0') * mult1[i];

            var resto = soma % 11;
            var digito1 = resto < 2 ? 0 : 11 - resto;

            temp += digito1;
            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (temp[i] - '0') * mult2[i];

            resto = soma % 11;
            var digito2 = resto < 2 ? 0 : 11 - resto;

            return cpf.EndsWith($"{digito1}{digito2}");
        }
    }
}