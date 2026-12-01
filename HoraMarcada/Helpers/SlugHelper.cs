using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace HoraMarcada.Helpers
{
    public static class SlugHelper
    {
        // "Barbearia do Zé" -> "barbearia-do-ze"
        public static string Gerar(string texto)
        {
            var semAcento = new StringBuilder();
            foreach (var c in texto.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    semAcento.Append(c);
            }

            var slug = semAcento.ToString().ToLowerInvariant();
            slug = Regex.Replace(slug, @"[^a-z0-9]+", "-").Trim('-');

            if (slug.Length > 150) slug = slug[..150].Trim('-');
            return string.IsNullOrEmpty(slug) ? "empresa" : slug;
        }
    }
}
