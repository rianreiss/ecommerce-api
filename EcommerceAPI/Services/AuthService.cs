using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using EcommerceAPI.Data;
using EcommerceAPI.DTOs;
using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace EcommerceAPI.Services;

/// <summary>
/// Implementação do serviço de autenticação
/// </summary>
public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext context, IConfiguration configuration, ILogger<AuthService> logger)
    {
        _context = context;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<AuthResponseDto?> RegisterAsync(RegisterDto dto)
    {
        try
        {
            // Validar se email já existe
            if (await EmailExistsAsync(dto.Email))
            {
                _logger.LogWarning("Tentativa de registro com email já existente: {Email}", dto.Email);
                return null;
            }

            // Validar role
            if (dto.Role != UserRoles.Admin && dto.Role != UserRoles.User)
            {
                _logger.LogWarning("Role inválida fornecida: {Role}", dto.Role);
                return null;
            }

            // Criar hash da senha
            var senhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha);

            // Criar novo usuário
            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                SenhaHash = senhaHash,
                Role = dto.Role,
                Ativo = true
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Novo usuário registrado: {Email} ({Role})", dto.Email, dto.Role);

            // Gerar token JWT
            return GenerateToken(usuario);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar usuário");
            return null;
        }
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        try
        {
            // Buscar usuário por email
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (usuario == null)
            {
                _logger.LogWarning("Tentativa de login com email não encontrado: {Email}", dto.Email);
                return null;
            }

            // Verificar se usuário está ativo
            if (!usuario.Ativo)
            {
                _logger.LogWarning("Tentativa de login de usuário inativo: {Email}", dto.Email);
                return null;
            }

            // Verificar senha
            if (!BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            {
                _logger.LogWarning("Senha incorreta para usuário: {Email}", dto.Email);
                return null;
            }

            _logger.LogInformation("Login bem-sucedido: {Email}", dto.Email);

            // Gerar token JWT
            return GenerateToken(usuario);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao fazer login");
            return null;
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Usuarios.AnyAsync(u => u.Email == email);
    }

    /// <summary>
    /// Gera um token JWT para o usuário autenticado
    /// </summary>
    private AuthResponseDto GenerateToken(Usuario usuario)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Claims do token (informações do usuário)
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nome),
            new Claim(ClaimTypes.Email, usuario.Email),
            new Claim(ClaimTypes.Role, usuario.Role)
        };

        // Configurar expiração
        var expirationMinutes = int.Parse(jwtSettings["ExpirationInMinutes"]!);
        var expiracao = DateTime.UtcNow.AddMinutes(expirationMinutes);

        // Criar token
        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: expiracao,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new AuthResponseDto(
            Token: tokenString,
            Expiracao: expiracao,
            NomeUsuario: usuario.Nome,
            Email: usuario.Email,
            Role: usuario.Role
        );
    }
}
