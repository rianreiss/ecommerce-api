using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Endpoints;

/// <summary>
/// Endpoints para gerenciamento de pedidos
/// </summary>
public static class PedidoEndpoints
{
    public static void MapPedidoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/pedidos")
            .WithTags("Pedidos")
            .RequireAuthorization()
            .WithOpenApi();

        // GET /api/pedidos - Listar todos os pedidos (apenas Admin)
        group.MapGet("/", async (AppDbContext context) =>
        {
            var pedidos = await context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                .OrderByDescending(p => p.DataPedido)
                .Select(p => new PedidoResumoDto(
                    p.Id,
                    p.ClienteId,
                    p.Cliente.Nome,
                    p.DataPedido,
                    p.Status,
                    p.ValorTotal,
                    p.Itens.Count
                ))
                .ToListAsync();

            return Results.Ok(pedidos);
        })
        .WithSummary("Listar todos os pedidos")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces<List<PedidoResumoDto>>(StatusCodes.Status200OK);

        // GET /api/pedidos/{id} - Buscar pedido por ID
        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var pedido = await context.Pedidos
                .Include(p => p.Cliente)
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .Where(p => p.Id == id)
                .Select(p => new PedidoDto(
                    p.Id,
                    p.ClienteId,
                    p.Cliente.Nome,
                    p.DataPedido,
                    p.Status,
                    p.ValorTotal,
                    p.Observacoes,
                    p.Itens.Select(i => new PedidoItemDto(
                        i.Id,
                        i.ProdutoId,
                        i.Produto.Nome,
                        i.Quantidade,
                        i.PrecoUnitario,
                        i.Subtotal
                    )).ToList()
                ))
                .FirstOrDefaultAsync();

            return pedido is not null ? Results.Ok(pedido) : Results.NotFound(new { message = "Pedido não encontrado" });
        })
        .WithSummary("Buscar pedido por ID")
        .Produces<PedidoDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/pedidos - Criar novo pedido
        group.MapPost("/", async (
            [FromBody] CreatePedidoDto dto,
            IPedidoService pedidoService,
            ILogger<Program> logger) =>
        {
            var (success, message, pedido) = await pedidoService.CreatePedidoAsync(dto);

            if (!success)
            {
                logger.LogWarning("Falha ao criar pedido: {Message}", message);
                return Results.BadRequest(new { message });
            }

            return Results.Created($"/api/pedidos/{pedido!.Id}", pedido);
        })
        .WithSummary("Criar novo pedido")
        .WithDescription("Cria um novo pedido com validações: cliente ativo, estoque disponível, pelo menos 1 item")
        .Produces<PedidoDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        // PUT /api/pedidos/{id}/status - Atualizar status do pedido
        group.MapPut("/{id:int}/status", async (
            int id,
            [FromBody] UpdatePedidoStatusDto dto,
            IPedidoService pedidoService,
            ILogger<Program> logger) =>
        {
            var (success, message) = await pedidoService.UpdateStatusAsync(id, dto.NovoStatus);

            if (!success)
            {
                logger.LogWarning("Falha ao atualizar status do pedido {PedidoId}: {Message}", id, message);
                return Results.BadRequest(new { message });
            }

            return Results.Ok(new { message });
        })
        .WithSummary("Atualizar status do pedido")
        .WithDescription($"Status válidos: {string.Join(", ", PedidoStatus.TodosStatus)}")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        // DELETE /api/pedidos/{id} - Cancelar pedido
        group.MapDelete("/{id:int}", async (
            int id,
            AppDbContext context,
            IPedidoService pedidoService,
            ILogger<Program> logger) =>
        {
            var pedido = await context.Pedidos
                .Include(p => p.Itens)
                    .ThenInclude(i => i.Produto)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pedido is null)
            {
                return Results.NotFound(new { message = "Pedido não encontrado" });
            }

            // REGRA: Verificar se pode cancelar
            if (!await pedidoService.CanCancelPedidoAsync(id))
            {
                logger.LogWarning("Tentativa de cancelar pedido com status {Status}: {PedidoId}", pedido.Status, id);
                return Results.BadRequest(new { message = "Apenas pedidos pendentes podem ser cancelados" });
            }

            // Devolver estoque dos produtos
            foreach (var item in pedido.Itens)
            {
                item.Produto.Estoque += item.Quantidade;
            }

            pedido.Status = PedidoStatus.Cancelado;
            await context.SaveChangesAsync();

            logger.LogInformation("Pedido cancelado e estoque devolvido: {PedidoId}", id);

            return Results.Ok(new { message = "Pedido cancelado com sucesso" });
        })
        .WithSummary("Cancelar pedido")
        .WithDescription("Cancela o pedido e devolve o estoque (apenas pedidos pendentes)")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        // GET /api/pedidos/cliente/{clienteId} - Listar pedidos de um cliente
        group.MapGet("/cliente/{clienteId:int}", async (int clienteId, AppDbContext context) =>
        {
            var pedidos = await context.Pedidos
                .Include(p => p.Cliente)
                .Where(p => p.ClienteId == clienteId)
                .OrderByDescending(p => p.DataPedido)
                .Select(p => new PedidoResumoDto(
                    p.Id,
                    p.ClienteId,
                    p.Cliente.Nome,
                    p.DataPedido,
                    p.Status,
                    p.ValorTotal,
                    p.Itens.Count
                ))
                .ToListAsync();

            return Results.Ok(pedidos);
        })
        .WithSummary("Listar pedidos de um cliente")
        .Produces<List<PedidoResumoDto>>(StatusCodes.Status200OK);
    }
}
