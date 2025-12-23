using System.Text;
using EcommerceAPI.Data;
using EcommerceAPI.Endpoints;
using EcommerceAPI.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// CONFIGURAÇÃO DE SERVIÇOS
// ============================================================================

// Configurar DbContext (Entity Framework Core)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString)); // Para PostgreSQL
    // options.UseSqlServer(connectionString)); // Para SQL Server

// Configurar Autenticação JWT
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddAuthorization();

// Registrar serviços customizados
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IPedidoService, PedidoService>();

// Configurar Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "E-Commerce API",
        Version = "v1",
        Description = "API RESTful para gerenciamento de e-commerce com autenticação JWT",
        Contact = new OpenApiContact
        {
            Name = "Seu Nome",
            Email = "seu@email.com"
        }
    });

    // Configurar autenticação JWT no Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Insira o token JWT no formato: Bearer {seu_token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configurar Health Checks
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

// Configurar CORS (se necessário para frontend)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// ============================================================================
// CONSTRUIR A APLICAÇÃO
// ============================================================================

var app = builder.Build();

// ============================================================================
// INICIALIZAR BANCO DE DADOS (Migrations + Seed)
// ============================================================================

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        await DbInitializer.InitializeAsync(context, logger);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erro ao inicializar o banco de dados");
    }
}

// ============================================================================
// CONFIGURAÇÃO DE MIDDLEWARES
// ============================================================================

// Swagger apenas em desenvolvimento (remova o 'if' para produção)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "E-Commerce API v1");
        options.RoutePrefix = "swagger"; // Acesse em /swagger
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");

// Autenticação e Autorização (ordem importa!)
app.UseAuthentication();
app.UseAuthorization();

// ============================================================================
// MAPEAR ENDPOINTS
// ============================================================================

// Health Check
app.MapHealthChecks("/health");

// Endpoint de boas-vindas
app.MapGet("/", () => Results.Ok(new
{
    message = "🚀 E-Commerce API está online!",
    version = "1.0.0",
    documentation = "/swagger",
    healthCheck = "/health",
    endpoints = new
    {
        auth = "/api/auth",
        clientes = "/api/clientes",
        produtos = "/api/produtos",
        pedidos = "/api/pedidos"
    }
}))
.WithTags("Info")
.WithOpenApi();

// Mapear todos os endpoints da API
app.MapAuthEndpoints();
app.MapClienteEndpoints();
app.MapProdutoEndpoints();
app.MapPedidoEndpoints();

// ============================================================================
// EXECUTAR A APLICAÇÃO
// ============================================================================

app.Logger.LogInformation("==================================================");
app.Logger.LogInformation("🚀 E-Commerce API iniciada com sucesso!");
app.Logger.LogInformation("📚 Documentação Swagger: https://localhost:5001/swagger");
app.Logger.LogInformation("❤️  Health Check: https://localhost:5001/health");
app.Logger.LogInformation("==================================================");

app.Run();
