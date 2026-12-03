using System.Text.RegularExpressions;

namespace HoraMarcada.Helpers
{
    /// <summary>
    /// Deixa CPF e CNPJ sempre no mesmo formato antes de salvar,
    /// para o índice único do banco funcionar (123.456... e 123456... viram o mesmo valor).
    /// </summary>
    public static class Documento
    {
        /// <summary>CPF só com números. Vazio vira null.</summary>
        public static string? NormalizarCpf(string? cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf)) return null;
            return Regex.Replace(cpf, "[^0-9]", "");
        }

        /// <summary>CNPJ só com letras maiúsculas e números (aceita o CNPJ alfanumérico).</summary>
        public static string NormalizarCnpj(string? cnpj)
        {
            if (string.IsNullOrWhiteSpace(cnpj)) return string.Empty;
            return Regex.Replace(cnpj.ToUpperInvariant(), "[^0-9A-Z]", "");
        }
    }
}
