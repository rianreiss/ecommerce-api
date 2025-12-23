namespace EcommerceAPI.DTOs;

/// <summary>
/// DTO para criar um novo pedido
/// </summary>
public record CreatePedidoDto(
    int ClienteId,
    List<CreatePedidoItemDto> Itens,
    string? Observacoes
);

/// <summary>
/// DTO para criar um item do pedido
/// </summary>
public record CreatePedidoItemDto(
    int ProdutoId,
    int Quantidade
);

/// <summary>
/// DTO para atualizar status do pedido
/// </summary>
public record UpdatePedidoStatusDto(
    string NovoStatus
);

/// <summary>
/// DTO de resposta com dados completos do pedido
/// </summary>
public record PedidoDto(
    int Id,
    int ClienteId,
    string ClienteNome,
    DateTime DataPedido,
    string Status,
    decimal ValorTotal,
    string? Observacoes,
    List<PedidoItemDto> Itens
);

/// <summary>
/// DTO de resposta para item do pedido
/// </summary>
public record PedidoItemDto(
    int Id,
    int ProdutoId,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);

/// <summary>
/// DTO resumido do pedido para listagens
/// </summary>
public record PedidoResumoDto(
    int Id,
    int ClienteId,
    string ClienteNome,
    DateTime DataPedido,
    string Status,
    decimal ValorTotal,
    int TotalItens
);
