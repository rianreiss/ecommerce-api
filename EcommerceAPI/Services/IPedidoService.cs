using EcommerceAPI.DTOs;

namespace EcommerceAPI.Services;

/// <summary>
/// Interface para serviços relacionados a pedidos
/// </summary>
public interface IPedidoService
{
    /// <summary>
    /// Cria um novo pedido com validações de negócio
    /// </summary>
    Task<(bool Success, string Message, PedidoDto? Pedido)> CreatePedidoAsync(CreatePedidoDto dto);

    /// <summary>
    /// Atualiza o status de um pedido
    /// </summary>
    Task<(bool Success, string Message)> UpdateStatusAsync(int pedidoId, string novoStatus);

    /// <summary>
    /// Valida se um pedido pode ser cancelado
    /// </summary>
    Task<bool> CanCancelPedidoAsync(int pedidoId);
}
