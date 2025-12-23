using EcommerceAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcommerceAPI.Data;

/// <summary>
/// Classe responsável por popular o banco com dados iniciais (seed)
/// </summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext context, ILogger logger)
    {
        try
        {
            // Aplica migrations pendentes
            await context.Database.MigrateAsync();
            logger.LogInformation("Migrations aplicadas com sucesso");

            // Verifica se já existem dados
            if (await context.Clientes.AnyAsync())
            {
                logger.LogInformation("Banco já contém dados. Seed não será executado.");
                return;
            }

            logger.LogInformation("Iniciando seed de dados...");

            // Criar usuários de teste
            var usuarios = new[]
            {
                new Usuario
                {
                    Nome = "Administrador",
                    Email = "admin@ecommerce.com",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                    Role = UserRoles.Admin,
                    Ativo = true
                },
                new Usuario
                {
                    Nome = "Usuário Teste",
                    Email = "user@ecommerce.com",
                    SenhaHash = BCrypt.Net.BCrypt.HashPassword("User@123"),
                    Role = UserRoles.User,
                    Ativo = true
                }
            };
            await context.Usuarios.AddRangeAsync(usuarios);
            await context.SaveChangesAsync();
            logger.LogInformation("✓ Usuários criados");

            // Criar clientes de teste
            var clientes = new[]
            {
                new Cliente
                {
                    Nome = "João Silva",
                    Email = "joao.silva@email.com",
                    Cpf = "12345678901",
                    Telefone = "(11) 98765-4321",
                    Endereco = "Rua das Flores, 123 - São Paulo/SP",
                    Ativo = true
                },
                new Cliente
                {
                    Nome = "Maria Santos",
                    Email = "maria.santos@email.com",
                    Cpf = "98765432109",
                    Telefone = "(21) 97654-3210",
                    Endereco = "Av. Atlântica, 456 - Rio de Janeiro/RJ",
                    Ativo = true
                },
                new Cliente
                {
                    Nome = "Pedro Oliveira",
                    Email = "pedro.oliveira@email.com",
                    Cpf = "45678912303",
                    Telefone = "(31) 96543-2109",
                    Endereco = "Praça da Liberdade, 789 - Belo Horizonte/MG",
                    Ativo = false // Cliente inativo para testar validação
                }
            };
            await context.Clientes.AddRangeAsync(clientes);
            await context.SaveChangesAsync();
            logger.LogInformation("✓ Clientes criados");

            // Criar produtos de teste
            var produtos = new[]
            {
                new Produto
                {
                    Nome = "Notebook Dell Inspiron 15",
                    Descricao = "Intel Core i5 11ª geração, 8GB RAM, 256GB SSD, Tela 15.6\"",
                    Preco = 3499.90m,
                    Estoque = 15,
                    Categoria = "Informática",
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Mouse Logitech MX Master 3",
                    Descricao = "Mouse wireless ergonômico, 7 botões programáveis",
                    Preco = 599.90m,
                    Estoque = 50,
                    Categoria = "Periféricos",
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Teclado Mecânico Redragon K552",
                    Descricao = "Switch Outemu Blue, RGB, 87 teclas, ABNT2",
                    Preco = 299.90m,
                    Estoque = 30,
                    Categoria = "Periféricos",
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Monitor LG UltraWide 29\"",
                    Descricao = "29\" IPS Full HD, 75Hz, HDR10, FreeSync",
                    Preco = 1299.90m,
                    Estoque = 8,
                    Categoria = "Monitores",
                    Ativo = true
                },
                new Produto
                {
                    Nome = "Webcam Logitech C920",
                    Descricao = "Full HD 1080p, 30fps, microfone integrado",
                    Preco = 449.90m,
                    Estoque = 0, // Sem estoque para testar validação
                    Categoria = "Periféricos",
                    Ativo = true
                },
                new Produto
                {
                    Nome = "SSD Kingston A400 480GB",
                    Descricao = "SATA III, Leitura 500MB/s, Gravação 450MB/s",
                    Preco = 279.90m,
                    Estoque = 100,
                    Categoria = "Armazenamento",
                    Ativo = true
                }
            };
            await context.Produtos.AddRangeAsync(produtos);
            await context.SaveChangesAsync();
            logger.LogInformation("✓ Produtos criados");

            // Criar um pedido de exemplo
            var pedido = new Pedido
            {
                ClienteId = clientes[0].Id,
                Status = PedidoStatus.Confirmado,
                DataPedido = DateTime.UtcNow.AddDays(-2),
                Observacoes = "Pedido de teste - entregar no período da tarde"
            };

            var itensPedido = new[]
            {
                new PedidoItem
                {
                    Pedido = pedido,
                    ProdutoId = produtos[0].Id,
                    Quantidade = 1,
                    PrecoUnitario = produtos[0].Preco,
                    Subtotal = produtos[0].Preco * 1
                },
                new PedidoItem
                {
                    Pedido = pedido,
                    ProdutoId = produtos[1].Id,
                    Quantidade = 2,
                    PrecoUnitario = produtos[1].Preco,
                    Subtotal = produtos[1].Preco * 2
                }
            };

            pedido.ValorTotal = itensPedido.Sum(i => i.Subtotal);
            pedido.Itens = itensPedido.ToList();

            await context.Pedidos.AddAsync(pedido);
            await context.SaveChangesAsync();
            logger.LogInformation("✓ Pedido de exemplo criado");

            logger.LogInformation("==================================================");
            logger.LogInformation("✅ Seed de dados concluído com sucesso!");
            logger.LogInformation("==================================================");
            logger.LogInformation("Credenciais de acesso:");
            logger.LogInformation("  Admin - Email: admin@ecommerce.com | Senha: Admin@123");
            logger.LogInformation("  User  - Email: user@ecommerce.com  | Senha: User@123");
            logger.LogInformation("==================================================");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao executar seed de dados");
            throw;
        }
    }
}
