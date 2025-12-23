using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Endpoints;

/// <summary>
/// Endpoints para gerenciamento de produtos
/// </summary>
public static class ProdutoEndpoints
{
    public static void MapProdutoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/produtos")
            .WithTags("Produtos")
            .RequireAuthorization();

        // GET /api/produtos - Listar todos os produtos
        group.MapGet("/", async (AppDbContext context, bool? apenasAtivos = null) =>
        {
            var query = context.Produtos.AsQueryable();

            if (apenasAtivos == true)
            {
                query = query.Where(p => p.Ativo);
            }

            var produtos = await query
                .Select(p => new ProdutoDto(
                    p.Id,
                    p.Nome,
                    p.Descricao,
                    p.Preco,
                    p.Estoque,
                    p.Categoria,
                    p.Ativo,
                    p.DataCadastro
                ))
                .ToListAsync();

            return Results.Ok(produtos);
        })
        .WithSummary("Listar todos os produtos")
        .WithDescription("Opcionalmente, filtre apenas produtos ativos usando ?apenasAtivos=true")
        .Produces<List<ProdutoDto>>(StatusCodes.Status200OK);

        // GET /api/produtos/{id} - Buscar produto por ID
        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var produto = await context.Produtos
                .Where(p => p.Id == id)
                .Select(p => new ProdutoDto(
                    p.Id,
                    p.Nome,
                    p.Descricao,
                    p.Preco,
                    p.Estoque,
                    p.Categoria,
                    p.Ativo,
                    p.DataCadastro
                ))
                .FirstOrDefaultAsync();

            return produto is not null ? Results.Ok(produto) : Results.NotFound(new { message = "Produto não encontrado" });
        })
        .WithSummary("Buscar produto por ID")
        .Produces<ProdutoDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/produtos - Criar novo produto
        group.MapPost("/", async (
            [FromBody] CreateProdutoDto dto,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            // Validações
            if (dto.Preco <= 0)
            {
                return Results.BadRequest(new { message = "Preço deve ser maior que zero" });
            }

            if (dto.Estoque < 0)
            {
                return Results.BadRequest(new { message = "Estoque não pode ser negativo" });
            }

            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                Estoque = dto.Estoque,
                Categoria = dto.Categoria,
                Ativo = dto.Ativo
            };

            context.Produtos.Add(produto);
            await context.SaveChangesAsync();

            logger.LogInformation("Produto criado: {ProdutoId} - {Nome}", produto.Id, produto.Nome);

            var produtoDto = new ProdutoDto(
                produto.Id,
                produto.Nome,
                produto.Descricao,
                produto.Preco,
                produto.Estoque,
                produto.Categoria,
                produto.Ativo,
                produto.DataCadastro
            );

            return Results.Created($"/api/produtos/{produto.Id}", produtoDto);
        })
        .WithSummary("Criar novo produto")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces<ProdutoDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        // PUT /api/produtos/{id} - Atualizar produto
        group.MapPut("/{id:int}", async (
            int id,
            [FromBody] UpdateProdutoDto dto,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            var produto = await context.Produtos.FindAsync(id);
            if (produto is null)
            {
                return Results.NotFound(new { message = "Produto não encontrado" });
            }

            // Validações
            if (dto.Preco <= 0)
            {
                return Results.BadRequest(new { message = "Preço deve ser maior que zero" });
            }

            if (dto.Estoque < 0)
            {
                return Results.BadRequest(new { message = "Estoque não pode ser negativo" });
            }

            produto.Nome = dto.Nome;
            produto.Descricao = dto.Descricao;
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;
            produto.Categoria = dto.Categoria;
            produto.Ativo = dto.Ativo;

            await context.SaveChangesAsync();

            logger.LogInformation("Produto atualizado: {ProdutoId}", id);

            return Results.NoContent();
        })
        .WithSummary("Atualizar produto")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        // DELETE /api/produtos/{id} - Deletar produto
        group.MapDelete("/{id:int}", async (
            int id,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            var produto = await context.Produtos
                .Include(p => p.PedidoItens)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (produto is null)
            {
                return Results.NotFound(new { message = "Produto não encontrado" });
            }

            // REGRA: Não pode deletar produto em uso em pedidos
            if (produto.PedidoItens.Any())
            {
                logger.LogWarning("Tentativa de deletar produto em uso: {ProdutoId}", id);
                return Results.BadRequest(new { message = "Não é possível deletar produto que já foi vendido" });
            }

            context.Produtos.Remove(produto);
            await context.SaveChangesAsync();

            logger.LogInformation("Produto deletado: {ProdutoId}", id);

            return Results.NoContent();
        })
        .WithSummary("Deletar produto")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);
    }
}