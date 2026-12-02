using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

// Empresa que oferece serviços. Cada empresa tem 1 usuário de login (Tipo = Empresa).
public class Empresa
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome fantasia.")]
    [MaxLength(150)]
    [Display(Name = "Nome fantasia")]
    public string NomeFantasia { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a razão social.")]
    [MaxLength(200)]
    [Display(Name = "Razão social")]
    public string RazaoSocial { get; set; } = string.Empty;

    // Único: duas empresas não podem ter o mesmo CNPJ
    [Required(ErrorMessage = "Informe o CNPJ.")]
    [MaxLength(18)]
    public string CNPJ { get; set; } = string.Empty;

    // Único: usado na URL pública da empresa (ex.: /barbearia-do-ze)
    [Required]
    [MaxLength(160)]
    public string Slug { get; set; } = string.Empty;

    // 1:1 com Usuario
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

    public ICollection<Estabelecimento> Estabelecimentos { get; set; } = new List<Estabelecimento>();
}
