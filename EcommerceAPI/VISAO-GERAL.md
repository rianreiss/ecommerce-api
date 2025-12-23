# 🎯 VISÃO GERAL DO PROJETO - E-COMMERCE API

## ✅ O Que Foi Criado

Uma **API RESTful completa e profissional** em ASP.NET Core 8.0 com:

### 🏗️ Arquitetura

```
EcommerceAPI/
├── 📄 Documentação (README, guias, exemplos)
├── 🗂️ Models/ (5 entidades + relacionamentos)
├── 📦 DTOs/ (Objetos de transferência)
├── 🔌 Endpoints/ (4 grupos de APIs)
├── ⚙️ Services/ (Lógica de negócio)
├── 💾 Data/ (DbContext + Seed)
└── 🔧 Configuração (Program.cs, appsettings)
```

---

## 📊 Entidades do Banco de Dados

### Diagrama ER Simplificado

```
┌─────────────┐         ┌─────────────┐
│  Usuario    │         │   Cliente   │
│─────────────│         │─────────────│
│ Id          │         │ Id          │
│ Nome        │         │ Nome        │
│ Email       │         │ Email       │
│ SenhaHash   │         │ Cpf         │
│ Role        │         │ Telefone    │
└─────────────┘         │ Ativo       │
                        └──────┬──────┘
                               │ 1
                               │
                               │ N
                        ┌──────▼──────┐         ┌─────────────┐
                        │   Pedido    │         │   Produto   │
                        │─────────────│         │─────────────│
                        │ Id          │         │ Id          │
                        │ ClienteId   │         │ Nome        │
                        │ DataPedido  │         │ Preco       │
                        │ Status      │         │ Estoque     │
                        │ ValorTotal  │         │ Categoria   │
                        └──────┬──────┘         └──────┬──────┘
                               │ 1                     │ 1
                               │                       │
                               │ N                     │ N
                        ┌──────▼───────────────────────▼──────┐
                        │         PedidoItem                  │
                        │─────────────────────────────────────│
                        │ Id                                  │
                        │ PedidoId                            │
                        │ ProdutoId                           │
                        │ Quantidade                          │
                        │ PrecoUnitario                       │
                        │ Subtotal                            │
                        └─────────────────────────────────────┘
```

---

## 🔐 Sistema de Autenticação

### Fluxo JWT

```
1. POST /api/auth/login → Token JWT (válido por 1h)
2. Usar token em todas as requisições protegidas
3. Header: Authorization: Bearer {token}
```

### Roles e Permissões

| Endpoint | User | Admin |
|----------|------|-------|
| Login/Register | ✅ | ✅ |
| Listar Clientes | ✅ | ✅ |
| Criar Cliente | ❌ | ✅ |
| Listar Produtos | ✅ | ✅ |
| Criar Produto | ❌ | ✅ |
| Criar Pedido | ✅ | ✅ |
| Listar Todos Pedidos | ❌ | ✅ |

---

## ⚖️ Regras de Negócio Implementadas

### ✅ Clientes
- Email e CPF únicos
- Cliente com pedidos não pode ser deletado
- Cliente inativo não pode fazer pedidos

### ✅ Produtos
- Preço > 0
- Estoque ≥ 0
- Produto em uso não pode ser deletado

### ✅ Pedidos
- Mínimo 1 item
- Cliente deve estar ativo
- Produtos devem ter estoque
- Estoque é decrementado automaticamente
- Valor total calculado automaticamente
- Status: Pendente → Confirmado → Em Separação → Enviado → Entregue
- Cancelamento devolve estoque (apenas se Pendente)

---

## 📡 API Endpoints

### 🔓 Públicos (Autenticação)
- `POST /api/auth/register` - Criar conta
- `POST /api/auth/login` - Fazer login

### 🔒 Protegidos (Requer Token)

#### Clientes
- `GET /api/clientes` - Listar
- `GET /api/clientes/{id}` - Buscar
- `POST /api/clientes` - Criar (Admin)
- `PUT /api/clientes/{id}` - Atualizar (Admin)
- `DELETE /api/clientes/{id}` - Deletar (Admin)

#### Produtos
- `GET /api/produtos` - Listar
- `GET /api/produtos/{id}` - Buscar
- `POST /api/produtos` - Criar (Admin)
- `PUT /api/produtos/{id}` - Atualizar (Admin)
- `DELETE /api/produtos/{id}` - Deletar (Admin)

#### Pedidos
- `GET /api/pedidos` - Listar todos (Admin)
- `GET /api/pedidos/{id}` - Buscar
- `POST /api/pedidos` - Criar
- `PUT /api/pedidos/{id}/status` - Atualizar status (Admin)
- `DELETE /api/pedidos/{id}` - Cancelar (Admin)
- `GET /api/pedidos/cliente/{id}` - Pedidos do cliente

#### Sistema
- `GET /health` - Status da API e banco
- `GET /` - Informações da API

---

## 📚 Documentação Incluída

| Arquivo | Conteúdo |
|---------|----------|
| **README.md** | Documentação completa do projeto |
| **QUICKSTART.md** | Guia de início rápido (5 minutos) |
| **EXPLICACAO-DETALHADA.md** | Como tudo funciona internamente |
| **EXEMPLOS-REQUESTS.md** | Exemplos práticos de uso |
| **database-schema.sql** | Script SQL do banco |
| **postman-collection.json** | Collection para testes |

---

## 🚀 Como Começar

### Opção 1: Início Rápido (5 minutos)

```bash
# 1. Configure o banco no appsettings.json
# 2. Restaure pacotes
dotnet restore

# 3. Crie o banco
dotnet ef migrations add InitialCreate
dotnet ef database update

# 4. Execute
dotnet run

# 5. Acesse o Swagger
# https://localhost:5001/swagger
```

### Opção 2: Com Docker (futuro)

```bash
docker-compose up
```

---

## 🧪 Testar a API

### 1. Swagger (Recomendado)
- Acesse: `https://localhost:5001/swagger`
- Interface visual para todos os endpoints
- Teste diretamente no navegador

### 2. Postman
- Importe: `postman-collection.json`
- Collection com todas as requisições prontas
- Token salvo automaticamente

### 3. cURL (Terminal)
```bash
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@ecommerce.com","senha":"Admin@123"}' \
  -k
```

---

## 💾 Dados de Teste (Seed)

Ao executar pela primeira vez, o sistema cria automaticamente:

### Usuários
- **Admin**: `admin@ecommerce.com` / `Admin@123`
- **User**: `user@ecommerce.com` / `User@123`

### 3 Clientes
- João Silva (ativo)
- Maria Santos (ativo)
- Pedro Oliveira (**inativo** - para testar validação)

### 6 Produtos
- Notebook Dell (R$ 3.499,90) - Estoque: 15
- Mouse Logitech (R$ 599,90) - Estoque: 50
- Teclado Redragon (R$ 299,90) - Estoque: 30
- Monitor LG (R$ 1.299,90) - Estoque: 8
- Webcam Logitech (R$ 449,90) - **Sem estoque** (para testar validação)
- SSD Kingston (R$ 279,90) - Estoque: 100

### 1 Pedido
- Pedido confirmado para João Silva

---

## 📈 Próximos Passos Sugeridos

### Funcionalidades Adicionais
- [ ] Paginação nas listagens
- [ ] Filtros e busca avançada
- [ ] Carrinho de compras
- [ ] Sistema de cupons/descontos
- [ ] Histórico de preços
- [ ] Notificações por email
- [ ] Integração com gateway de pagamento

### Melhorias Técnicas
- [ ] Testes unitários (xUnit)
- [ ] Testes de integração
- [ ] Cache com Redis
- [ ] Rate limiting
- [ ] Versionamento da API (v1, v2)
- [ ] CQRS pattern
- [ ] Docker + Docker Compose
- [ ] CI/CD (GitHub Actions)
- [ ] Monitoramento (Application Insights)
- [ ] Logs estruturados (Serilog)

---

## 🎓 Conceitos Aplicados

### Clean Architecture
- Separação de responsabilidades
- Models, DTOs, Services, Endpoints
- Fácil de testar e manter

### Design Patterns
- Repository Pattern (DbContext)
- Dependency Injection
- DTOs (Data Transfer Objects)
- Service Layer

### Boas Práticas
- Validações em múltiplas camadas
- Transações para operações complexas
- Logs estruturados
- Tratamento de erros
- Documentação automática (Swagger)
- Health checks

---

## 🔧 Tecnologias Utilizadas

- **ASP.NET Core 8.0** - Framework web
- **Entity Framework Core 8.0** - ORM
- **PostgreSQL** - Banco de dados
- **JWT Bearer** - Autenticação
- **BCrypt** - Hash de senhas
- **Swagger/OpenAPI** - Documentação
- **Minimal APIs** - Endpoints modernos

---

## 📖 Comandos Úteis

```bash
# Criar migration
dotnet ef migrations add NomeDaMigration

# Aplicar migrations
dotnet ef database update

# Remover última migration
dotnet ef migrations remove

# Ver SQL das migrations
dotnet ef migrations script

# Limpar e recompilar
dotnet clean && dotnet build

# Executar em modo watch (reload automático)
dotnet watch run

# Publicar para produção
dotnet publish -c Release
```

---

## 🐛 Troubleshooting

### Porta 5001 em uso
```bash
dotnet run --urls "https://localhost:7000"
```

### Erro de conexão com banco
- Verifique se PostgreSQL está rodando
- Confirme username/senha no `appsettings.json`

### Token expirado
- Faça login novamente
- Token JWT expira em 1 hora

### Migration com erro
- Delete a pasta `Migrations/`
- Delete o banco de dados
- Recrie: `dotnet ef migrations add InitialCreate`

---

## 📞 Suporte

- **Documentação Oficial**: https://docs.microsoft.com/aspnet/core
- **Entity Framework**: https://docs.microsoft.com/ef/core
- **Stack Overflow**: Tag `asp.net-core`

---

## 📄 Licença

Este projeto é um exemplo educacional e pode ser usado livremente para aprendizado e projetos pessoais.

---

## ✨ Conclusão

Você agora tem uma **API RESTful completa e profissional** pronta para:
- ✅ Estudar e aprender
- ✅ Usar como base para projetos reais
- ✅ Customizar e expandir
- ✅ Apresentar em portfólio
- ✅ Subir no GitHub

**Boa sorte com seu projeto!** 🚀

---

**Desenvolvido como projeto educacional completo de API REST em ASP.NET Core**
