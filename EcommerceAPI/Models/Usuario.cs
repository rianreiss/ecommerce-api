using System.ComponentModel.DataAnnotations;

namespace EcommerceAPI.Models;

/// <summary>
/// Representa um usuário do sistema (para autenticação)
/// </summary>
public class Usuario
{
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string SenhaHash { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Role { get; set; } = "User"; // "Admin" ou "User"

    public bool Ativo { get; set; } = true;

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}

/// <summary>
/// Roles disponíveis no sistema
/// </summary>
public static class UserRoles
{
    public const string Admin = "Admin";
    public const string User = "User";
}
