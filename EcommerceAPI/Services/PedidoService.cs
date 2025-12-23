using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Services;

/// <summary>
/// Implementação do serviço de pedidos com regras de negócio
/// </summary>
public class PedidoService : IPedidoService
{
    private readonly AppDbContext _context;
    private readonly ILogger<PedidoService> _logger;

    public PedidoService(AppDbContext context, ILogger<PedidoService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(bool Success, string Message, PedidoDto? Pedido)> CreatePedidoAsync(CreatePedidoDto dto)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            // REGRA 1: Pedido deve ter pelo menos 1 item
            if (dto.Itens == null || !dto.Itens.Any())
            {
                _logger.LogWarning("Tentativa de criar pedido sem itens");
                return (false, "Pedido deve conter pelo menos um item", null);
            }

            // REGRA 2: Cliente deve existir
            var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
            if (cliente == null)
            {
                _logger.LogWarning("Cliente não encontrado: {ClienteId}", dto.ClienteId);
                return (false, "Cliente não encontrado", null);
            }

            // REGRA 3: Cliente deve estar ativo
            if (!cliente.Ativo)
            {
                _logger.LogWarning("Tentativa de pedido com cliente inativo: {ClienteId}", dto.ClienteId);
                return (false, "Cliente inativo não pode realizar pedidos", null);
            }

            // Criar o pedido
            var pedido = new Pedido
            {
                ClienteId = dto.ClienteId,
                Status = PedidoStatus.Pendente,
                DataPedido = DateTime.UtcNow,
                Observacoes = dto.Observacoes
            };

            var itens = new List<PedidoItem>();
            decimal valorTotal = 0;

            // Processar cada item do pedido
            foreach (var itemDto in dto.Itens)
            {
                // REGRA 4: Produto deve existir
                var produto = await _context.Produtos.FindAsync(itemDto.ProdutoId);
                if (produto == null)
                {
                    await transaction.RollbackAsync();
                    _logger.LogWarning("Produto não encontrado: {ProdutoId}", itemDto.ProdutoId);
                    return (false, $"Produto ID {itemDto.ProdutoId} não encontrado", null);
                }

                // REGRA 5: Produto deve estar ativo
                if (!produto.Ativo)
                {
                    await transaction.RollbackAsync();
                    _logger.LogWarning("Tentativa de pedido com produto inativo: {ProdutoId}", itemDto.ProdutoId);
                    return (false, $"Produto '{produto.Nome}' não está disponível", null);
                }

                // REGRA 6: Deve haver estoque suficiente
                if (produto.Estoque < itemDto.Quantidade)
                {
                    await transaction.RollbackAsync();
                    _logger.LogWarning(
                        "Estoque insuficiente - Produto: {ProdutoId}, Disponível: {Estoque}, Solicitado: {Quantidade}",
                        itemDto.ProdutoId, produto.Estoque, itemDto.Quantidade
                    );
                    return (false, $"Estoque insuficiente para '{produto.Nome}'. Disponível: {produto.Estoque}", null);
                }

                // REGRA 7: Decrementar estoque
                produto.Estoque -= itemDto.Quantidade;

                // Criar item do pedido
                var pedidoItem = new PedidoItem
                {
                    ProdutoId = itemDto.ProdutoId,
                    Quantidade = itemDto.Quantidade,
                    PrecoUnitario = produto.Preco, // Usar preço atual do produto
                    Subtotal = produto.Preco * itemDto.Quantidade
                };

                itens.Add(pedidoItem);
                valorTotal += pedidoItem.Subtotal;
            }

            // REGRA 8: Calcular valor total
            pedido.ValorTotal = valorTotal;
            pedido.Itens = itens;

            // Salvar no banco
            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation(
                "Pedido criado com sucesso - ID: {PedidoId}, Cliente: {ClienteId}, Valor: {Valor:C}",
                pedido.Id, pedido.ClienteId, pedido.ValorTotal
            );

            // Retornar DTO
            var pedidoDto = await GetPedidoDtoAsync(pedido.Id);
            return (true, "Pedido criado com sucesso", pedidoDto);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            _logger.LogError(ex, "Erro ao criar pedido");
            return (false, "Erro ao processar pedido", null);
        }
    }

    public async Task<(bool Success, string Message)> UpdateStatusAsync(int pedidoId, string novoStatus)
    {
        try
        {
            var pedido = await _context.Pedidos.FindAsync(pedidoId);
            if (pedido == null)
            {
                return (false, "Pedido não encontrado");
            }

            // REGRA: Validar se o status é válido
            if (!PedidoStatus.EhValido(novoStatus))
            {
                _logger.LogWarning("Status inválido fornecido: {Status}", novoStatus);
                return (false, $"Status '{novoStatus}' inválido. Use: {string.Join(", ", PedidoStatus.TodosStatus)}");
            }

            // REGRA: Não pode alterar status de pedido cancelado
            if (pedido.Status == PedidoStatus.Cancelado)
            {
                _logger.LogWarning("Tentativa de alterar status de pedido cancelado: {PedidoId}", pedidoId);
                return (false, "Não é possível alterar o status de um pedido cancelado");
            }

            // REGRA: Não pode alterar status de pedido entregue
            if (pedido.Status == PedidoStatus.Entregue)
            {
                _logger.LogWarning("Tentativa de alterar status de pedido entregue: {PedidoId}", pedidoId);
                return (false, "Não é possível alterar o status de um pedido já entregue");
            }

            var statusAnterior = pedido.Status;
            pedido.Status = novoStatus;
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Status do pedido atualizado - ID: {PedidoId}, De: {StatusAnterior} Para: {NovoStatus}",
                pedidoId, statusAnterior, novoStatus
            );

            return (true, "Status atualizado com sucesso");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao atualizar status do pedido");
            return (false, "Erro ao atualizar status");
        }
    }

    public async Task<bool> CanCancelPedidoAsync(int pedidoId)
    {
        var pedido = await _context.Pedidos.FindAsync(pedidoId);
        if (pedido == null)
            return false;

        // REGRA: Só pode cancelar pedidos pendentes
        return pedido.Status == PedidoStatus.Pendente;
    }

    /// <summary>
    /// Busca um pedido e retorna como DTO
    /// </summary>
    private async Task<PedidoDto?> GetPedidoDtoAsync(int pedidoId)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == pedidoId);

        if (pedido == null)
            return null;

        return new PedidoDto(
            Id: pedido.Id,
            ClienteId: pedido.ClienteId,
            ClienteNome: pedido.Cliente.Nome,
            DataPedido: pedido.DataPedido,
            Status: pedido.Status,
            ValorTotal: pedido.ValorTotal,
            Observacoes: pedido.Observacoes,
            Itens: pedido.Itens.Select(i => new PedidoItemDto(
                Id: i.Id,
                ProdutoId: i.ProdutoId,
                ProdutoNome: i.Produto.Nome,
                Quantidade: i.Quantidade,
                PrecoUnitario: i.PrecoUnitario,
                Subtotal: i.Subtotal
            )).ToList()
        );
    }
}
