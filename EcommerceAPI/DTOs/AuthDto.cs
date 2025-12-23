namespace EcommerceAPI.DTOs;

/// <summary>
/// DTO para registro de novo usuário
/// </summary>
public record RegisterDto(
    string Nome,
    string Email,
    string Senha,
    string Role = "User"
);

/// <summary>
/// DTO para login
/// </summary>
public record LoginDto(
    string Email,
    string Senha
);

/// <summary>
/// DTO de resposta após login bem-sucedido
/// </summary>
public record AuthResponseDto(
    string Token,
    DateTime Expiracao,
    string NomeUsuario,
    string Email,
    string Role
);

/// <summary>
/// DTO de resposta com dados do usuário
/// </summary>
public record UsuarioDto(
    int Id,
    string Nome,
    string Email,
    string Role,
    bool Ativo,
    DateTime DataCriacao
);
