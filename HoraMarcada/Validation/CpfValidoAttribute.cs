using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace HoraMarcada.Validation
{
    /// <summary>
    /// Valida os dígitos verificadores de um CPF brasileiro.
    /// Aceita valores nulos ou vazios para permitir uso em campos opcionais (ex.: dependentes/filiados).
    /// Para tornar o campo obrigatório, combine com o atributo [Required].
    /// </summary>
    public class CpfValidoAttribute : ValidationAttribute
    {
        public CpfValidoAttribute()
        {
            ErrorMessage = "Informe um CPF válido.";
        }

        public override bool IsValid(object? value)
        {
            // Permite nulo ou vazio (campos opcionais como CPF de Filiado)
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
                return true;

            // Remove máscara/caracteres não numéricos
            var cpf = Regex.Replace(value.ToString()!, @"\D", "");

            // Deve ter exatamente 11 dígitos e não pode ser uma sequência repetida (ex.: 11111111111)
            if (cpf.Length != 11 || cpf.Distinct().Count() == 1)
                return false;

            // Cálculo do primeiro dígito verificador
            int soma1 = 0;
            for (int i = 0; i < 9; i++)
                soma1 += (cpf[i] - '0') * (10 - i);

            int resto1 = soma1 % 11;
            int dv1 = resto1 < 2 ? 0 : 11 - resto1;

            if ((cpf[9] - '0') != dv1)
                return false;

            // Cálculo do segundo dígito verificador
            int soma2 = 0;
            for (int i = 0; i < 10; i++)
                soma2 += (cpf[i] - '0') * (11 - i);

            int resto2 = soma2 % 11;
            int dv2 = resto2 < 2 ? 0 : 11 - resto2;

            return (cpf[10] - '0') == dv2;
        }
    }
}