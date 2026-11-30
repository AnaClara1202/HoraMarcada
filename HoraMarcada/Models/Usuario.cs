using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace HoraMarcada.Models;

public enum TipoUsuario
{
    Cliente = 1,
    Empresa = 2,
    Admin = 3
}

// Login do sistema. O e-mail não pode se repetir.
[Index(nameof(Email), IsUnique = true)]
public class Usuario
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o e-mail.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    // Guarda a senha protegida (hash), nunca a senha em texto
    [Required]
    [StringLength(255)]
    public string SenhaHash { get; set; } = string.Empty;

    [Required]
    public TipoUsuario Tipo { get; set; } = TipoUsuario.Cliente;

    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Ativo";

    [Display(Name = "Data de criação")]
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    public Pessoa? Pessoa { get; set; }
}