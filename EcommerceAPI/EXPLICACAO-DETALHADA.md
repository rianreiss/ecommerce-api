# 📖 COMO A API FUNCIONA - GUIA DETALHADO

## 🎯 Visão Geral da Arquitetura

```
┌─────────────────────────────────────────────────────────────┐
│                         CLIENTE                              │
│            (Swagger / Postman / Frontend)                    │
└────────────────────────┬────────────────────────────────────┘
                         │ HTTP Request
                         ↓
┌─────────────────────────────────────────────────────────────┐
│                    ASP.NET CORE API                          │
│                                                               │
│  ┌──────────────┐   ┌──────────────┐   ┌──────────────┐    │
│  │  Middlewares │ → │   Endpoints  │ → │   Services   │    │
│  │  (Auth, etc) │   │ (Controllers)│   │  (Lógica)    │    │
│  └──────────────┘   └──────────────┘   └──────┬───────┘    │
│                                                 │             │
│                                                 ↓             │
│                                        ┌──────────────┐      │
│                                        │ EF Core      │      │
│                                        │ (DbContext)  │      │
│                                        └──────┬───────┘      │
└────────────────────────────────────────────────┼─────────────┘
                                                 │ SQL
                                                 ↓
                                        ┌──────────────┐
                                        │  PostgreSQL  │
                                        │  (Database)  │
                                        └──────────────┘
```

---

## 1️⃣ FLUXO DE UMA REQUISIÇÃO

### Exemplo: Criar um Pedido

```
1. Cliente envia POST /api/pedidos
   {
     "clienteId": 1,
     "itens": [
       {"produtoId": 1, "quantidade": 2}
     ]
   }

2. Middleware de Autenticação
   → Valida token JWT
   → Extrai informações do usuário
   → Verifica se tem permissão

3. Endpoint recebe a requisição
   → Valida dados básicos
   → Chama o PedidoService

4. PedidoService (Regras de Negócio)
   → Valida se cliente existe
   → Valida se cliente está ativo
   → Valida se produtos existem
   → Valida se há estoque
   → Calcula valores
   → Cria o pedido

5. Entity Framework Core
   → Converte objetos em SQL
   → Executa INSERT no banco
   → Retorna o ID gerado

6. Resposta volta pelo mesmo caminho
   → Service → Endpoint → Cliente
   → HTTP 201 Created + JSON do pedido
```

---

## 2️⃣ COMO O ENTITY FRAMEWORK FUNCIONA

O EF Core é um **ORM** (Object-Relational Mapper) que traduz código C# em SQL.

### Exemplo Prático: Buscar Cliente

**Código C#:**
```csharp
var cliente = await context.Clientes
    .Include(c => c.Pedidos)
    .FirstOrDefaultAsync(c => c.Id == id);
```

**SQL Gerado:**
```sql
SELECT c.*, p.*
FROM Clientes c
LEFT JOIN Pedidos p ON c.Id = p.ClienteId
WHERE c.Id = @id
LIMIT 1
```

### Como Funciona por Baixo dos Panos:

1. **DbContext**: É a "ponte" entre seu código e o banco
2. **DbSet**: Representa uma tabela (ex: `context.Clientes`)
3. **Tracking**: EF monitora mudanças nos objetos
4. **SaveChanges**: Aplica todas as mudanças de uma vez

**Exemplo de Insert:**
```csharp
var produto = new Produto { Nome = "Mouse", Preco = 50 };
context.Produtos.Add(produto);        // Marca para inserir
await context.SaveChangesAsync();     // Executa INSERT
// produto.Id agora tem o ID gerado pelo banco!
```

**Exemplo de Update:**
```csharp
var produto = await context.Produtos.FindAsync(1);
produto.Preco = 60;                   // EF detecta a mudança
await context.SaveChangesAsync();     // Executa UPDATE
```

**Exemplo de Delete:**
```csharp
var produto = await context.Produtos.FindAsync(1);
context.Produtos.Remove(produto);     // Marca para deletar
await context.SaveChangesAsync();     // Executa DELETE
```

---

## 3️⃣ AUTENTICAÇÃO JWT - PASSO A PASSO

### O Que é JWT?

JWT (JSON Web Token) é um token seguro que contém informações do usuário.

**Estrutura:**
```
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c

├─ Header    (algoritmo de criptografia)
├─ Payload   (dados do usuário: id, email, role)
└─ Signature (assinatura para validar)
```

### Fluxo Completo:

```
┌──────────┐
│ 1. LOGIN │
└────┬─────┘
     │ POST /api/auth/login
     │ { email, senha }
     ↓
┌────────────────────────┐
│ 2. AuthService         │
│   ✓ Busca usuário      │
│   ✓ Verifica senha     │
│   ✓ Gera token JWT     │
└────┬───────────────────┘
     │ Token: eyJhbGc...
     ↓
┌──────────────────────────┐
│ 3. Cliente salva token   │
│    (localStorage, etc)   │
└────┬─────────────────────┘
     │
     │ Próximas requisições:
     │ Header: Authorization: Bearer eyJhbG...
     ↓
┌─────────────────────────────┐
│ 4. Middleware valida token  │
│   ✓ Assinatura válida?      │
│   ✓ Token expirou?          │
│   ✓ User tem permissão?     │
└─────┬───────────────────────┘
      │ OK
      ↓
┌──────────────────┐
│ 5. Executa ação │
└──────────────────┘
```

### Código Simplificado:

**Gerar Token:**
```csharp
var claims = new[]
{
    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
    new Claim(ClaimTypes.Email, usuario.Email),
    new Claim(ClaimTypes.Role, usuario.Role) // "Admin" ou "User"
};

var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

var token = new JwtSecurityToken(
    issuer: "EcommerceAPI",
    audience: "EcommerceAPIUsers",
    claims: claims,
    expires: DateTime.UtcNow.AddHours(1),
    signingCredentials: credentials
);

return new JwtSecurityTokenHandler().WriteToken(token);
```

**Validar Token (automático):**
```csharp
// Configurado no Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options => {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true, // Expira em 1 hora
            ValidateIssuerSigningKey = true,
            ValidIssuer = "EcommerceAPI",
            ValidAudience = "EcommerceAPIUsers",
            IssuerSigningKey = new SymmetricSecurityKey(...)
        };
    });
```

---

## 4️⃣ REGRAS DE NEGÓCIO EXPLICADAS

### Exemplo: Criar Pedido

O `PedidoService.CreatePedidoAsync` implementa 8 regras:

```csharp
public async Task<Result> CreatePedidoAsync(CreatePedidoDto dto)
{
    // ✅ REGRA 1: Pedido precisa ter itens
    if (!dto.Itens.Any())
        return Error("Pedido deve conter pelo menos um item");

    // ✅ REGRA 2: Cliente deve existir
    var cliente = await _context.Clientes.FindAsync(dto.ClienteId);
    if (cliente == null)
        return Error("Cliente não encontrado");

    // ✅ REGRA 3: Cliente deve estar ativo
    if (!cliente.Ativo)
        return Error("Cliente inativo não pode fazer pedidos");

    foreach (var item in dto.Itens)
    {
        // ✅ REGRA 4: Produto deve existir
        var produto = await _context.Produtos.FindAsync(item.ProdutoId);
        if (produto == null)
            return Error($"Produto {item.ProdutoId} não existe");

        // ✅ REGRA 5: Produto deve estar ativo
        if (!produto.Ativo)
            return Error($"Produto '{produto.Nome}' não disponível");

        // ✅ REGRA 6: Deve haver estoque suficiente
        if (produto.Estoque < item.Quantidade)
            return Error($"Estoque insuficiente para '{produto.Nome}'");

        // ✅ REGRA 7: Decrementar estoque
        produto.Estoque -= item.Quantidade;
    }

    // ✅ REGRA 8: Calcular valor total automaticamente
    pedido.ValorTotal = itens.Sum(i => i.Subtotal);

    await _context.SaveChangesAsync();
    return Success(pedido);
}
```

### Por Que Usar Services?

**❌ SEM Service (Ruim):**
```csharp
// Endpoint faz tudo
app.MapPost("/api/pedidos", async (dto, context) => {
    // 200 linhas de validações aqui...
    // Código confuso e difícil de testar
});
```

**✅ COM Service (Bom):**
```csharp
// Endpoint delega para o Service
app.MapPost("/api/pedidos", async (dto, pedidoService) => {
    var result = await pedidoService.CreatePedidoAsync(dto);
    return result.Success ? Created(result.Data) : BadRequest(result.Error);
});

// Service tem toda lógica organizada e testável
```

---

## 5️⃣ TRANSAÇÕES NO BANCO

Quando você cria um pedido, várias coisas acontecem:
1. Criar registro em `Pedidos`
2. Criar N registros em `PedidoItens`
3. Atualizar estoque de N produtos

**E se der erro no meio?** 🤔

### Solução: Transações

```csharp
using var transaction = await _context.Database.BeginTransactionAsync();

try
{
    // Passo 1: Criar pedido
    _context.Pedidos.Add(pedido);
    await _context.SaveChangesAsync();

    // Passo 2: Decrementar estoque
    produto.Estoque -= quantidade;
    await _context.SaveChangesAsync();

    // Passo 3: Confirmar tudo
    await transaction.CommitAsync(); // ✅ Sucesso
}
catch (Exception)
{
    await transaction.RollbackAsync(); // ❌ Desfaz tudo
    throw;
}
```

**Resultado:**
- ✅ Se tudo der certo: Pedido criado + Estoque atualizado
- ❌ Se algo falhar: NADA é salvo (tudo volta ao estado anterior)

---

## 6️⃣ RELACIONAMENTOS NO BANCO

### One-to-Many (1:N)

**Cliente → Pedidos**: Um cliente tem vários pedidos

```csharp
// Modelo
public class Cliente
{
    public int Id { get; set; }
    public ICollection<Pedido> Pedidos { get; set; } // Lista
}

public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }      // Foreign Key
    public Cliente Cliente { get; set; }     // Navegação
}

// Configuração no DbContext
entity.HasOne(p => p.Cliente)
      .WithMany(c => c.Pedidos)
      .HasForeignKey(p => p.ClienteId)
      .OnDelete(DeleteBehavior.Restrict); // Não pode deletar cliente com pedidos
```

**SQL Gerado:**
```sql
CREATE TABLE Pedidos (
    Id INT PRIMARY KEY,
    ClienteId INT NOT NULL,
    FOREIGN KEY (ClienteId) REFERENCES Clientes(Id) ON DELETE RESTRICT
);
```

### Lazy vs Eager Loading

**❌ Lazy Loading (Lento):**
```csharp
var cliente = await context.Clientes.FindAsync(1);
// 1ª query: SELECT * FROM Clientes WHERE Id = 1

foreach (var pedido in cliente.Pedidos) // ⚠️ Query POR pedido
{
    // 2ª query: SELECT * FROM Pedidos WHERE ClienteId = 1
    // 3ª query: SELECT * FROM Pedidos WHERE ClienteId = 1
    // ... N+1 queries!
}
```

**✅ Eager Loading (Rápido):**
```csharp
var cliente = await context.Clientes
    .Include(c => c.Pedidos)        // JOIN
        .ThenInclude(p => p.Itens)  // JOIN aninhado
    .FirstAsync(c => c.Id == 1);
// 1 query: SELECT * FROM Clientes c
//          JOIN Pedidos p ON c.Id = p.ClienteId
//          JOIN PedidoItens pi ON p.Id = pi.PedidoId
//          WHERE c.Id = 1
```

---

## 7️⃣ VALIDAÇÕES E ERROS

### Onde Validar?

```
┌─────────────────────────────────────────────────┐
│ 1. Data Annotations (Modelo)                    │
│    [Required], [Range], [MaxLength]             │
└─────────────────────┬───────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────┐
│ 2. Endpoint (Validações básicas)                │
│    if (string.IsNullOrEmpty(dto.Email))         │
└─────────────────────┬───────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────┐
│ 3. Service (Regras de negócio complexas)        │
│    if (!cliente.Ativo) return Error(...)        │
└─────────────────────────────────────────────────┘
```

### Tratamento de Erros

```csharp
// Endpoint
try
{
    var result = await service.CreatePedidoAsync(dto);
    
    if (!result.Success)
        return Results.BadRequest(new { message = result.Message });
    
    return Results.Created($"/api/pedidos/{result.Data.Id}", result.Data);
}
catch (DbUpdateException ex)
{
    _logger.LogError(ex, "Erro ao salvar no banco");
    return Results.Problem("Erro ao processar pedido");
}
catch (Exception ex)
{
    _logger.LogError(ex, "Erro inesperado");
    return Results.Problem("Erro interno do servidor");
}
```

---

## 8️⃣ TESTES SEM FRONTEND

### Swagger (Integrado)

1. Acesse `https://localhost:5001/swagger`
2. Clique em qualquer endpoint
3. Clique em "Try it out"
4. Preencha os dados
5. Clique em "Execute"
6. Veja a resposta

### Postman (Profissional)

1. Importe `postman-collection.json`
2. Execute "Login" primeiro
3. Token é salvo automaticamente
4. Teste outros endpoints

### cURL (Terminal)

```bash
# Login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@ecommerce.com","senha":"Admin@123"}' \
  -k

# Usar token
curl -X GET https://localhost:5001/api/clientes \
  -H "Authorization: Bearer {seu_token}" \
  -k
```

---

## 9️⃣ LOGS E MONITORAMENTO

### O Que é Logado?

```csharp
// Info (sucesso)
_logger.LogInformation("Pedido criado: ID {PedidoId}, Valor: {Valor:C}", 
    pedido.Id, pedido.ValorTotal);
// [INF] Pedido criado: ID 5, Valor: R$ 1.234,56

// Warning (problema não crítico)
_logger.LogWarning("Cliente inativo tentou fazer pedido: {ClienteId}", 
    clienteId);
// [WRN] Cliente inativo tentou fazer pedido: 3

// Error (erro que precisa atenção)
_logger.LogError(ex, "Erro ao processar pagamento do pedido {PedidoId}", 
    pedidoId);
// [ERR] Erro ao processar pagamento do pedido 10
//       Exception: NullReferenceException...
```

### Health Check

```csharp
// Configurado no Program.cs
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database");

// Endpoint: GET /health
// Resposta:
{
  "status": "Healthy",
  "results": {
    "database": {
      "status": "Healthy",
      "description": "Connection to database is OK"
    }
  }
}
```

---

## 🎓 RESUMO DOS CONCEITOS

| Conceito | O Que Faz | Onde Está |
|----------|-----------|-----------|
| **DbContext** | Conecta com o banco | `AppDbContext.cs` |
| **Entity** | Representa uma tabela | `Models/*.cs` |
| **DTO** | Dados para entrada/saída | `DTOs/*.cs` |
| **Service** | Regras de negócio | `Services/*.cs` |
| **Endpoint** | Recebe requisições HTTP | `Endpoints/*.cs` |
| **Middleware** | Processa requisições | `Program.cs` |
| **JWT** | Autenticação segura | `AuthService.cs` |
| **Migration** | Atualiza estrutura do banco | `dotnet ef migrations` |
| **Seed** | Popula dados iniciais | `DbInitializer.cs` |

---

## 🚀 PRÓXIMOS ESTUDOS

1. **Testes Unitários**: xUnit + Moq
2. **CQRS**: Separar comandos e queries
3. **Docker**: Containerizar aplicação
4. **CI/CD**: Automatizar deploy
5. **GraphQL**: Alternativa ao REST
6. **SignalR**: Comunicação em tempo real

---

**Dúvidas?** Revise este guia ou consulte a documentação oficial do .NET! 📚
