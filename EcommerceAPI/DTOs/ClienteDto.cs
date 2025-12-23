namespace EcommerceAPI.DTOs;

/// <summary>
/// DTO para criar um novo cliente
/// </summary>
public record CreateClienteDto(
    string Nome,
    string Email,
    string Cpf,
    string? Telefone,
    string? Endereco,
    bool Ativo = true
);

/// <summary>
/// DTO para atualizar um cliente existente
/// </summary>
public record UpdateClienteDto(
    string Nome,
    string Email,
    string? Telefone,
    string? Endereco,
    bool Ativo
);

/// <summary>
/// DTO de resposta com dados do cliente
/// </summary>
public record ClienteDto(
    int Id,
    string Nome,
    string Email,
    string Cpf,
    string? Telefone,
    string? Endereco,
    bool Ativo,
    DateTime DataCadastro,
    int TotalPedidos
);
