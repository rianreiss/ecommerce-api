namespace EcommerceAPI.DTOs;

/// <summary>
/// DTO para criar um novo produto
/// </summary>
public record CreateProdutoDto(
    string Nome,
    string? Descricao,
    decimal Preco,
    int Estoque,
    string? Categoria,
    bool Ativo = true
);

/// <summary>
/// DTO para atualizar um produto existente
/// </summary>
public record UpdateProdutoDto(
    string Nome,
    string? Descricao,
    decimal Preco,
    int Estoque,
    string? Categoria,
    bool Ativo
);

/// <summary>
/// DTO de resposta com dados do produto
/// </summary>
public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
    decimal Preco,
    int Estoque,
    string? Categoria,
    bool Ativo,
    DateTime DataCadastro
)
{
    // Propriedade calculada
    public bool EmEstoque => Estoque > 0;
}