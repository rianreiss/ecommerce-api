using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Endpoints;

/// <summary>
/// Endpoints para gerenciamento de clientes
/// </summary>
public static class ClienteEndpoints
{
    public static void MapClienteEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/clientes")
            .WithTags("Clientes")
            .RequireAuthorization()
            .WithOpenApi();

        // GET /api/clientes - Listar todos os clientes
        group.MapGet("/", async (AppDbContext context) =>
        {
            var clientes = await context.Clientes
                .Include(c => c.Pedidos)
                .Select(c => new ClienteDto(
                    c.Id,
                    c.Nome,
                    c.Email,
                    c.Cpf,
                    c.Telefone,
                    c.Endereco,
                    c.Ativo,
                    c.DataCadastro,
                    c.Pedidos.Count
                ))
                .ToListAsync();

            return Results.Ok(clientes);
        })
        .WithSummary("Listar todos os clientes")
        .Produces<List<ClienteDto>>(StatusCodes.Status200OK);

        // GET /api/clientes/{id} - Buscar cliente por ID
        group.MapGet("/{id:int}", async (int id, AppDbContext context) =>
        {
            var cliente = await context.Clientes
                .Include(c => c.Pedidos)
                .Where(c => c.Id == id)
                .Select(c => new ClienteDto(
                    c.Id,
                    c.Nome,
                    c.Email,
                    c.Cpf,
                    c.Telefone,
                    c.Endereco,
                    c.Ativo,
                    c.DataCadastro,
                    c.Pedidos.Count
                ))
                .FirstOrDefaultAsync();

            return cliente is not null ? Results.Ok(cliente) : Results.NotFound(new { message = "Cliente não encontrado" });
        })
        .WithSummary("Buscar cliente por ID")
        .Produces<ClienteDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status404NotFound);

        // POST /api/clientes - Criar novo cliente
        group.MapPost("/", async (
            [FromBody] CreateClienteDto dto,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            // Validar se CPF já existe
            if (await context.Clientes.AnyAsync(c => c.Cpf == dto.Cpf))
            {
                return Results.BadRequest(new { message = "CPF já cadastrado" });
            }

            // Validar se email já existe
            if (await context.Clientes.AnyAsync(c => c.Email == dto.Email))
            {
                return Results.BadRequest(new { message = "Email já cadastrado" });
            }

            var cliente = new Cliente
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Cpf = dto.Cpf,
                Telefone = dto.Telefone,
                Endereco = dto.Endereco,
                Ativo = dto.Ativo
            };

            context.Clientes.Add(cliente);
            await context.SaveChangesAsync();

            logger.LogInformation("Cliente criado: {ClienteId} - {Nome}", cliente.Id, cliente.Nome);

            var clienteDto = new ClienteDto(
                cliente.Id,
                cliente.Nome,
                cliente.Email,
                cliente.Cpf,
                cliente.Telefone,
                cliente.Endereco,
                cliente.Ativo,
                cliente.DataCadastro,
                0
            );

            return Results.Created($"/api/clientes/{cliente.Id}", clienteDto);
        })
        .WithSummary("Criar novo cliente")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces<ClienteDto>(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest);

        // PUT /api/clientes/{id} - Atualizar cliente
        group.MapPut("/{id:int}", async (
            int id,
            [FromBody] UpdateClienteDto dto,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            var cliente = await context.Clientes.FindAsync(id);
            if (cliente is null)
            {
                return Results.NotFound(new { message = "Cliente não encontrado" });
            }

            // Validar se email já está em uso por outro cliente
            if (await context.Clientes.AnyAsync(c => c.Email == dto.Email && c.Id != id))
            {
                return Results.BadRequest(new { message = "Email já está em uso" });
            }

            cliente.Nome = dto.Nome;
            cliente.Email = dto.Email;
            cliente.Telefone = dto.Telefone;
            cliente.Endereco = dto.Endereco;
            cliente.Ativo = dto.Ativo;

            await context.SaveChangesAsync();

            logger.LogInformation("Cliente atualizado: {ClienteId}", id);

            return Results.NoContent();
        })
        .WithSummary("Atualizar cliente")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);

        // DELETE /api/clientes/{id} - Deletar cliente
        group.MapDelete("/{id:int}", async (
            int id,
            AppDbContext context,
            ILogger<Program> logger) =>
        {
            var cliente = await context.Clientes
                .Include(c => c.Pedidos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cliente is null)
            {
                return Results.NotFound(new { message = "Cliente não encontrado" });
            }

            // REGRA: Não pode deletar cliente com pedidos
            if (cliente.Pedidos.Any())
            {
                logger.LogWarning("Tentativa de deletar cliente com pedidos: {ClienteId}", id);
                return Results.BadRequest(new { message = "Não é possível deletar cliente com pedidos associados" });
            }

            context.Clientes.Remove(cliente);
            await context.SaveChangesAsync();

            logger.LogInformation("Cliente deletado: {ClienteId}", id);

            return Results.NoContent();
        })
        .WithSummary("Deletar cliente")
        .RequireAuthorization(policy => policy.RequireRole(UserRoles.Admin))
        .Produces(StatusCodes.Status204NoContent)
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status400BadRequest);
    }
}
