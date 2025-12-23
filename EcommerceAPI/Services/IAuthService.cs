using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services;

/// <summary>
/// Interface para serviços de autenticação
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registra um novo usuário no sistema
    /// </summary>
    Task<AuthResponseDto?> RegisterAsync(RegisterDto dto);

    /// <summary>
    /// Autentica um usuário e retorna um token JWT
    /// </summary>
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);

    /// <summary>
    /// Valida se o email já está em uso
    /// </summary>
    Task<bool> EmailExistsAsync(string email);
}
