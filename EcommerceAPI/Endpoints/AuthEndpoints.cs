using EcommerceAPI.DTOs;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceAPI.Endpoints;

/// <summary>
/// Endpoints de autenticação (públicos)
/// </summary>
public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth")
            .WithTags("Autenticação")
            .WithOpenApi();

        // POST /api/auth/register - Registrar novo usuário
        group.MapPost("/register", async (
            [FromBody] RegisterDto dto,
            IAuthService authService) =>
        {
            // Validações básicas
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return Results.BadRequest(new { message = "Email e senha são obrigatórios" });
            }

            if (dto.Senha.Length < 6)
            {
                return Results.BadRequest(new { message = "Senha deve ter no mínimo 6 caracteres" });
            }

            var result = await authService.RegisterAsync(dto);

            if (result == null)
            {
                return Results.BadRequest(new { message = "Não foi possível registrar o usuário. Email pode já estar em uso." });
            }

            return Results.Ok(result);
        })
        .WithSummary("Registrar novo usuário")
        .WithDescription("Cria um novo usuário no sistema. Role pode ser 'Admin' ou 'User' (padrão)")
        .Produces<AuthResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest);

        // POST /api/auth/login - Fazer login
        group.MapPost("/login", async (
            [FromBody] LoginDto dto,
            IAuthService authService) =>
        {
            // Validações básicas
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Senha))
            {
                return Results.BadRequest(new { message = "Email e senha são obrigatórios" });
            }

            var result = await authService.LoginAsync(dto);

            if (result == null)
            {
                return Results.Unauthorized();
            }

            return Results.Ok(result);
        })
        .WithSummary("Fazer login")
        .WithDescription("Autentica um usuário e retorna um token JWT")
        .Produces<AuthResponseDto>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status401Unauthorized)
        .Produces(StatusCodes.Status400BadRequest);
    }
}
