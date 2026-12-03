using System.ComponentModel.DataAnnotations;

namespace HoraMarcada.Models;

public enum TipoUsuario
{
    Cliente = 1,
    Empresa = 2,
    Admin = 3
}

// Login do sistema. O e-mail não pode se repetir.
public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
    [MaxLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    // Guarda a senha protegida (hash), nunca a senha em texto
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [MaxLength(255)]
    public string Senha { get; set; } = string.Empty;

    [Display(Name = "Data de criação")]
    public DateTime DataCriacao { get; set; } = HoraMarcada.Helpers.HorarioBrasil.Padrao.Agora;

    [Required]
    [MaxLength(30)]
    public string Status { get; set; } = "Ativo";

    // Papel do usuário no sistema (vira a claim de Role no login)
    [Required]
    [Display(Name = "Tipo de usuário")]
    public TipoUsuario Tipo { get; set; } = TipoUsuario.Cliente;

    public Pessoa? Pessoa { get; set; }
    public Empresa? Empresa { get; set; }
}