# 🚀 GUIA DE INÍCIO RÁPIDO

## Passo a Passo para Executar a API

### 1️⃣ Pré-requisitos

Antes de começar, certifique-se de ter instalado:

- **.NET 8.0 SDK** → [Download](https://dotnet.microsoft.com/download)
- **PostgreSQL** → [Download](https://www.postgresql.org/download/)
  - *Alternativa*: SQL Server (ajuste a connection string)
- **Editor de código**: Visual Studio 2022, VS Code ou Rider

### 2️⃣ Configurar o Banco de Dados

#### Opção A: PostgreSQL (Recomendado)

1. Instale o PostgreSQL
2. Crie um banco de dados:
```sql
CREATE DATABASE ecommerce_db;
```

3. Edite `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=ecommerce_db;Username=postgres;Password=SUA_SENHA"
}
```

#### Opção B: SQL Server

1. No `Program.cs`, troque a linha:
```csharp
// De:
options.UseNpgsql(connectionString)

// Para:
options.UseSqlServer(connectionString)
```

2. No `.csproj`, descomente:
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.0" />
```

3. Use a connection string do SQL Server no `appsettings.json`

### 3️⃣ Restaurar Pacotes

```bash
cd EcommerceAPI
dotnet restore
```

### 4️⃣ Criar e Aplicar Migrations

```bash
# Instalar ferramenta EF Core (se não tiver)
dotnet tool install --global dotnet-ef

# Criar migration inicial
dotnet ef migrations add InitialCreate

# Aplicar no banco de dados
dotnet ef database update
```

**Nota**: O código já faz seed automático de dados de teste quando você executar!

### 5️⃣ Executar a API

```bash
dotnet run
```

Você verá:
```
🚀 E-Commerce API iniciada com sucesso!
📚 Documentação Swagger: https://localhost:5001/swagger
❤️  Health Check: https://localhost:5001/health
```

### 6️⃣ Acessar o Swagger

Abra seu navegador em: **https://localhost:5001/swagger**

### 7️⃣ Fazer Login no Swagger

1. Clique no endpoint **POST /api/auth/login**
2. Clique em **"Try it out"**
3. Use as credenciais padrão:
```json
{
  "email": "admin@ecommerce.com",
  "senha": "Admin@123"
}
```
4. Clique em **Execute**
5. Copie o `token` retornado
6. No topo da página, clique em **Authorize** 🔒
7. Digite: `Bearer {seu_token}`
8. Clique em **Authorize**

**Pronto!** Agora você pode testar todos os endpoints! 🎉

---

## 📋 Checklist de Testes

### ✅ Teste Básico

- [ ] Fazer login e obter token
- [ ] Listar clientes
- [ ] Listar produtos
- [ ] Criar um pedido

### ✅ Teste de Validações

- [ ] Tentar criar pedido sem itens → ❌ Deve falhar
- [ ] Tentar criar pedido com cliente inativo → ❌ Deve falhar
- [ ] Tentar criar pedido com estoque insuficiente → ❌ Deve falhar
- [ ] Criar pedido válido → ✅ Deve funcionar e decrementar estoque

### ✅ Teste de Permissões

- [ ] Fazer login como User (user@ecommerce.com / User@123)
- [ ] Tentar criar cliente → ❌ Deve retornar 403 Forbidden
- [ ] Listar produtos → ✅ Deve funcionar
- [ ] Fazer login como Admin
- [ ] Criar cliente → ✅ Deve funcionar

---

## 🔧 Comandos Úteis

```bash
# Ver todos os comandos do EF Core
dotnet ef

# Remover última migration
dotnet ef migrations remove

# Ver SQL que será executado
dotnet ef migrations script

# Limpar e recompilar
dotnet clean && dotnet build

# Executar em modo de desenvolvimento
dotnet run --environment Development

# Ver logs detalhados
dotnet run --verbosity detailed
```

---

## 🐛 Solução de Problemas

### Erro: "Cannot connect to database"
- Verifique se o PostgreSQL está rodando
- Confirme username e senha no `appsettings.json`
- Teste a conexão: `psql -U postgres -d ecommerce_db`

### Erro: "JWT token is invalid"
- Faça login novamente para obter novo token
- Verifique se copiou o token completo
- Use formato: `Bearer {token}` (com espaço)

### Erro: "Migration failed"
- Delete o banco: `DROP DATABASE ecommerce_db;`
- Crie novamente: `CREATE DATABASE ecommerce_db;`
- Delete pasta `Migrations/` e refaça: `dotnet ef migrations add InitialCreate`

### Porta 5001 já em uso
- Mude em `Properties/launchSettings.json`
- Ou execute: `dotnet run --urls "https://localhost:7000"`

---

## 📊 Dados de Teste Criados Automaticamente

Ao executar pela primeira vez, o sistema cria:

**Usuários:**
- Admin: `admin@ecommerce.com` / `Admin@123`
- User: `user@ecommerce.com` / `User@123`

**Clientes:**
- João Silva (CPF: 12345678901) - Ativo
- Maria Santos (CPF: 98765432109) - Ativo
- Pedro Oliveira (CPF: 45678912303) - **Inativo** ⚠️

**Produtos:**
- Notebook Dell (R$ 3.499,90) - Estoque: 15
- Mouse Logitech (R$ 599,90) - Estoque: 50
- Teclado Redragon (R$ 299,90) - Estoque: 30
- Monitor LG (R$ 1.299,90) - Estoque: 8
- Webcam Logitech (R$ 449,90) - **Sem estoque** ⚠️
- SSD Kingston (R$ 279,90) - Estoque: 100

**Pedidos:**
- 1 pedido confirmado para João Silva

---

## 📚 Próximos Passos

1. **Teste no Postman**: Importe `postman-collection.json`
2. **Leia o README.md**: Documentação completa
3. **Explore o código**: Veja como as regras de negócio funcionam
4. **Customize**: Adicione suas próprias funcionalidades
5. **Suba no GitHub**: Compartilhe seu projeto!

---

## 💡 Dicas Extras

- Use `Ctrl + C` para parar a API
- Logs ficam salvos na pasta `logs/`
- Configure CORS se for usar com frontend
- Em produção, use variáveis de ambiente para senhas
- Considere adicionar rate limiting para APIs públicas

---

**Dúvidas?** Consulte o README.md ou abra uma issue! 🚀
