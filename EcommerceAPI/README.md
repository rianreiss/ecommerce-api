# 🚀 E-Commerce API - ASP.NET Core 8.0

API RESTful completa para gerenciamento de e-commerce com autenticação JWT, validações de negócio e documentação Swagger.

## 📋 Índice

1. [Visão Geral](#visão-geral)
2. [Tecnologias](#tecnologias)
3. [Estrutura do Projeto](#estrutura-do-projeto)
4. [Como Executar](#como-executar)
5. [Autenticação](#autenticação)
6. [Endpoints](#endpoints)
7. [Regras de Negócio](#regras-de-negócio)
8. [Testes com Swagger/Postman](#testes)
9. [Melhorias Futuras](#melhorias-futuras)

---

## 🎯 Visão Geral

Esta API gerencia um sistema de e-commerce com:
- **Clientes**: Cadastro e gestão de usuários
- **Produtos**: Catálogo com controle de estoque
- **Pedidos**: Processamento de compras com validações

### Funcionalidades Principais

✅ CRUD completo para 3 entidades relacionadas  
✅ Autenticação JWT com roles (Admin/User)  
✅ Validações de negócio robustas  
✅ Documentação Swagger interativa  
✅ Health checks e logs estruturados  
✅ Banco de dados PostgreSQL/SQL Server  

---

## 🛠️ Tecnologias

- **ASP.NET Core 8.0** (Minimal API)
- **Entity Framework Core 8.0**
- **PostgreSQL** (ou SQL Server)
- **JWT Bearer Authentication**
- **Swagger/OpenAPI**
- **Serilog** (Logging)

---

## 📁 Estrutura do Projeto

```
EcommerceAPI/
├── EcommerceAPI.sln
├── src/
│   └── EcommerceAPI/
│       ├── Program.cs                    # Configuração principal
│       ├── appsettings.json
│       ├── appsettings.Development.json
│       │
│       ├── Data/
│       │   ├── AppDbContext.cs          # Context do EF Core
│       │   └── DbInitializer.cs         # Seed de dados iniciais
│       │
│       ├── Models/
│       │   ├── Cliente.cs               # Entidade Cliente
│       │   ├── Produto.cs               # Entidade Produto
│       │   ├── Pedido.cs                # Entidade Pedido
│       │   ├── PedidoItem.cs            # Itens do pedido
│       │   └── Usuario.cs               # Usuário para autenticação
│       │
│       ├── DTOs/
│       │   ├── ClienteDto.cs
│       │   ├── ProdutoDto.cs
│       │   ├── PedidoDto.cs
│       │   └── AuthDto.cs               # Login/Register
│       │
│       ├── Services/
│       │   ├── IAuthService.cs
│       │   ├── AuthService.cs           # Lógica de autenticação
│       │   ├── IPedidoService.cs
│       │   └── PedidoService.cs         # Regras de negócio
│       │
│       ├── Endpoints/
│       │   ├── ClienteEndpoints.cs      # Endpoints de Cliente
│       │   ├── ProdutoEndpoints.cs      # Endpoints de Produto
│       │   ├── PedidoEndpoints.cs       # Endpoints de Pedido
│       │   └── AuthEndpoints.cs         # Endpoints de Auth
│       │
│       └── Validators/
│           ├── ClienteValidator.cs
│           ├── ProdutoValidator.cs
│           └── PedidoValidator.cs
│
├── tests/
│   └── EcommerceAPI.Tests/              # Testes unitários
│
└── docs/
    ├── POSTMAN_COLLECTION.json          # Collection do Postman
    └── DATABASE_SCHEMA.sql              # Script do banco
```

---

## 🚀 Como Executar

### Pré-requisitos

- .NET 8.0 SDK
- PostgreSQL (ou SQL Server)
- Visual Studio 2022 / VS Code / Rider

### Passo 1: Clone o Repositório

```bash
git clone https://github.com/seu-usuario/ecommerce-api.git
cd ecommerce-api/src/EcommerceAPI
```

### Passo 2: Configure a Connection String

Edite `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=ecommerce_db;Username=postgres;Password=sua_senha"
  }
}
```

### Passo 3: Execute as Migrations

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Passo 4: Execute a API

```bash
dotnet run
```

A API estará disponível em:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger**: `https://localhost:5001/swagger`

---

## 🔐 Autenticação

### Como Funciona o JWT

1. **Registro**: POST `/api/auth/register` cria um novo usuário
2. **Login**: POST `/api/auth/login` retorna um token JWT
3. **Uso**: Adicione o token no header `Authorization: Bearer {token}`

### Exemplo de Fluxo

```bash
# 1. Registrar um usuário
curl -X POST https://localhost:5001/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@exemplo.com",
    "senha": "Admin@123",
    "nome": "Administrador",
    "role": "Admin"
  }'

# 2. Fazer login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@exemplo.com",
    "senha": "Admin@123"
  }'

# Resposta:
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracao": "2024-12-23T10:30:00Z"
}

# 3. Usar o token em requisições protegidas
curl -X GET https://localhost:5001/api/produtos \
  -H "Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
```

### Roles Disponíveis

- **Admin**: Acesso total (CRUD em todas entidades)
- **User**: Apenas leitura de produtos e criação de pedidos próprios

---

## 📡 Endpoints

### 🔓 Autenticação (Públicos)

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | `/api/auth/register` | Registrar novo usuário |
| POST | `/api/auth/login` | Login e obter token JWT |

### 👥 Clientes (Requer autenticação)

| Método | Endpoint | Role | Descrição |
|--------|----------|------|-----------|
| GET | `/api/clientes` | User/Admin | Listar todos |
| GET | `/api/clientes/{id}` | User/Admin | Buscar por ID |
| POST | `/api/clientes` | Admin | Criar novo |
| PUT | `/api/clientes/{id}` | Admin | Atualizar |
| DELETE | `/api/clientes/{id}` | Admin | Deletar |

### 📦 Produtos (Requer autenticação)

| Método | Endpoint | Role | Descrição |
|--------|----------|------|-----------|
| GET | `/api/produtos` | User/Admin | Listar todos |
| GET | `/api/produtos/{id}` | User/Admin | Buscar por ID |
| POST | `/api/produtos` | Admin | Criar novo |
| PUT | `/api/produtos/{id}` | Admin | Atualizar |
| DELETE | `/api/produtos/{id}` | Admin | Deletar |

### 🛒 Pedidos (Requer autenticação)

| Método | Endpoint | Role | Descrição |
|--------|----------|------|-----------|
| GET | `/api/pedidos` | Admin | Listar todos |
| GET | `/api/pedidos/{id}` | User/Admin | Buscar por ID |
| POST | `/api/pedidos` | User/Admin | Criar novo |
| PUT | `/api/pedidos/{id}/status` | Admin | Atualizar status |
| DELETE | `/api/pedidos/{id}` | Admin | Cancelar |

### 🏥 Health Check

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/health` | Status da API e banco |

---

## ⚖️ Regras de Negócio

### Clientes

✅ Email deve ser único  
✅ CPF deve ser válido (11 dígitos)  
✅ Cliente inativo não pode fazer pedidos  
✅ Cliente com pedidos não pode ser deletado  

### Produtos

✅ Preço deve ser maior que zero  
✅ Estoque não pode ser negativo  
✅ Nome do produto é obrigatório  
✅ Produto com estoque zero não pode ser adicionado ao pedido  

### Pedidos

✅ Pedido deve ter pelo menos 1 item  
✅ Cliente deve estar ativo  
✅ Produtos devem ter estoque suficiente  
✅ Valor total é calculado automaticamente  
✅ Status inicial é sempre "Pendente"  
✅ Ao criar pedido, estoque é decrementado  

**Fluxo de Status do Pedido:**
```
Pendente → Confirmado → Em Separação → Enviado → Entregue
                  ↓
              Cancelado (apenas se Pendente)
```

---

## 🧪 Testes com Swagger/Postman

### Usando o Swagger (Recomendado para Desenvolvimento)

1. Acesse `https://localhost:5001/swagger`
2. Clique em **"Authorize"** no topo
3. Faça login no endpoint `/api/auth/login`
4. Copie o token retornado
5. Cole no campo "Value" como: `Bearer {seu_token}`
6. Teste os endpoints diretamente na interface

### Usando o Postman

1. Importe a collection em `docs/POSTMAN_COLLECTION.json`
2. Configure a variável `{{baseUrl}}` = `https://localhost:5001`
3. Execute a request "Login" primeiro
4. O token será salvo automaticamente nas variáveis
5. Teste os demais endpoints

### Exemplos de Requisições

#### Criar Cliente

```json
POST /api/clientes
Authorization: Bearer {token}

{
  "nome": "João Silva",
  "email": "joao@exemplo.com",
  "cpf": "12345678901",
  "telefone": "(11) 98765-4321",
  "ativo": true
}
```

#### Criar Produto

```json
POST /api/produtos
Authorization: Bearer {token}

{
  "nome": "Notebook Dell Inspiron",
  "descricao": "Intel Core i5, 8GB RAM, 256GB SSD",
  "preco": 3499.90,
  "estoque": 50,
  "ativo": true
}
```

#### Criar Pedido

```json
POST /api/pedidos
Authorization: Bearer {token}

{
  "clienteId": 1,
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 2,
      "precoUnitario": 3499.90
    },
    {
      "produtoId": 2,
      "quantidade": 1,
      "precoUnitario": 599.90
    }
  ]
}
```

**Resposta:**

```json
{
  "id": 1,
  "clienteId": 1,
  "clienteNome": "João Silva",
  "dataPedido": "2024-12-22T14:30:00",
  "status": "Pendente",
  "valorTotal": 7599.70,
  "itens": [
    {
      "id": 1,
      "produtoId": 1,
      "produtoNome": "Notebook Dell Inspiron",
      "quantidade": 2,
      "precoUnitario": 3499.90,
      "subtotal": 6999.80
    },
    {
      "id": 2,
      "produtoId": 2,
      "produtoNome": "Mouse Logitech",
      "quantidade": 1,
      "precoUnitario": 599.90,
      "subtotal": 599.90
    }
  ]
}
```

---

## 🔍 Como a API Funciona

### 1. Startup e Configuração (Program.cs)

```
Aplicação inicia
    ↓
Configura serviços (DI)
    ↓
Configura banco de dados (EF Core)
    ↓
Configura autenticação JWT
    ↓
Adiciona Swagger
    ↓
Mapeia endpoints
    ↓
Aplica middlewares
    ↓
API pronta para receber requisições
```

### 2. Fluxo de uma Requisição

```
Cliente faz request → Middleware de Auth → Valida JWT → Executa Endpoint
                                              ↓
                                        Chama Service
                                              ↓
                                    Valida regras de negócio
                                              ↓
                                    Acessa banco via EF Core
                                              ↓
                                    Retorna resposta (JSON)
```

### 3. Conexão com Banco de Dados

O Entity Framework Core gerencia tudo automaticamente:

```csharp
// No Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Para consultar
var clientes = await dbContext.Clientes.ToListAsync();

// Para inserir
dbContext.Clientes.Add(novoCliente);
await dbContext.SaveChangesAsync();

// Para atualizar
var cliente = await dbContext.Clientes.FindAsync(id);
cliente.Nome = "Novo Nome";
await dbContext.SaveChangesAsync();

// Para deletar
dbContext.Clientes.Remove(cliente);
await dbContext.SaveChangesAsync();
```

### 4. Sistema de Logs

Logs são salvos em:
- Console (desenvolvimento)
- Arquivo `logs/api-{data}.txt` (produção)

Exemplos de logs gerados:

```
[INF] Cliente ID 5 criado com sucesso
[WRN] Tentativa de criar pedido com estoque insuficiente - Produto ID: 10
[ERR] Erro ao processar pedido: Cliente inativo (ID: 3)
```

---

## 🎯 Melhorias Futuras (Opcional)

### Nível Intermediário

- [ ] **Paginação**: Adicionar suporte a `?page=1&pageSize=20`
- [ ] **Filtros**: Buscar produtos por categoria, preço, etc.
- [ ] **Ordenação**: `?orderBy=preco&direction=asc`
- [ ] **Soft Delete**: Não deletar fisicamente, apenas marcar como inativo
- [ ] **Auditoria**: Registrar quem criou/modificou cada registro

### Nível Avançado

- [ ] **Cache com Redis**: Melhorar performance em leituras
- [ ] **Rate Limiting**: Limitar requisições por usuário
- [ ] **Versionamento**: `/api/v1/clientes`, `/api/v2/clientes`
- [ ] **CQRS**: Separar comandos de queries
- [ ] **Event Sourcing**: Histórico completo de mudanças
- [ ] **Docker**: Containerizar aplicação e banco
- [ ] **CI/CD**: Pipeline automático (GitHub Actions)
- [ ] **Testes Automatizados**: Unitários e de integração

### Funcionalidades de Negócio

- [ ] **Carrinho de Compras**: Gerenciar itens antes do pedido
- [ ] **Cupons de Desconto**: Aplicar promoções
- [ ] **Histórico de Preços**: Rastrear mudanças de valores
- [ ] **Notificações**: Email/SMS ao mudar status do pedido
- [ ] **Relatórios**: Vendas por período, produtos mais vendidos
- [ ] **Integração com Pagamento**: Stripe, PagSeguro, etc.

---

## 📚 Recursos Adicionais

- [Documentação ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [Entity Framework Core](https://learn.microsoft.com/ef/core)
- [JWT.io](https://jwt.io) - Decodificar tokens
- [Postman Learning](https://learning.postman.com)

---

## 📄 Licença

Este projeto é open-source sob a licença MIT.

---

## 👨‍💻 Autor

Desenvolvido como exemplo educacional de API RESTful profissional.

**Dúvidas?** Abra uma issue no GitHub!

---

**Última atualização:** Dezembro 2024
