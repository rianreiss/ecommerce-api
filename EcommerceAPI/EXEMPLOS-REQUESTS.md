# 📨 EXEMPLOS DE REQUESTS E RESPONSES

## 🔐 Autenticação

### 1. Registrar Novo Usuário

**Request:**
```http
POST /api/auth/register HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "nome": "Carlos Admin",
  "email": "carlos@empresa.com",
  "senha": "Senha@Forte123",
  "role": "Admin"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI1IiwibmFtZSI6IkNhcmxvcyBBZG1pbiIsImVtYWlsIjoiY2FybG9zQGVtcHJlc2EuY29tIiwicm9sZSI6IkFkbWluIiwiZXhwIjoxNzM1MDQ1MjAwfQ.abc123xyz",
  "expiracao": "2024-12-22T15:30:00Z",
  "nomeUsuario": "Carlos Admin",
  "email": "carlos@empresa.com",
  "role": "Admin"
}
```

**Response (400 Bad Request) - Email já existe:**
```json
{
  "message": "Não foi possível registrar o usuário. Email pode já estar em uso."
}
```

---

### 2. Fazer Login

**Request:**
```http
POST /api/auth/login HTTP/1.1
Host: localhost:5001
Content-Type: application/json

{
  "email": "admin@ecommerce.com",
  "senha": "Admin@123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiracao": "2024-12-22T15:30:00Z",
  "nomeUsuario": "Administrador",
  "email": "admin@ecommerce.com",
  "role": "Admin"
}
```

**Response (401 Unauthorized) - Credenciais inválidas:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401
}
```

---

## 👥 Clientes

### 3. Listar Todos os Clientes

**Request:**
```http
GET /api/clientes HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "nome": "João Silva",
    "email": "joao.silva@email.com",
    "cpf": "12345678901",
    "telefone": "(11) 98765-4321",
    "endereco": "Rua das Flores, 123 - São Paulo/SP",
    "ativo": true,
    "dataCadastro": "2024-12-20T10:30:00Z",
    "totalPedidos": 2
  },
  {
    "id": 2,
    "nome": "Maria Santos",
    "email": "maria.santos@email.com",
    "cpf": "98765432109",
    "telefone": "(21) 97654-3210",
    "endereco": "Av. Atlântica, 456 - Rio de Janeiro/RJ",
    "ativo": true,
    "dataCadastro": "2024-12-20T10:35:00Z",
    "totalPedidos": 0
  },
  {
    "id": 3,
    "nome": "Pedro Oliveira",
    "email": "pedro.oliveira@email.com",
    "cpf": "45678912303",
    "telefone": "(31) 96543-2109",
    "endereco": "Praça da Liberdade, 789 - Belo Horizonte/MG",
    "ativo": false,
    "dataCadastro": "2024-12-20T10:40:00Z",
    "totalPedidos": 0
  }
]
```

---

### 4. Buscar Cliente por ID

**Request:**
```http
GET /api/clientes/1 HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
{
  "id": 1,
  "nome": "João Silva",
  "email": "joao.silva@email.com",
  "cpf": "12345678901",
  "telefone": "(11) 98765-4321",
  "endereco": "Rua das Flores, 123 - São Paulo/SP",
  "ativo": true,
  "dataCadastro": "2024-12-20T10:30:00Z",
  "totalPedidos": 2
}
```

**Response (404 Not Found):**
```json
{
  "message": "Cliente não encontrado"
}
```

---

### 5. Criar Novo Cliente

**Request:**
```http
POST /api/clientes HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "nome": "Ana Costa",
  "email": "ana.costa@email.com",
  "cpf": "11122233344",
  "telefone": "(41) 99988-7766",
  "endereco": "Rua XV de Novembro, 100 - Curitiba/PR",
  "ativo": true
}
```

**Response (201 Created):**
```json
{
  "id": 4,
  "nome": "Ana Costa",
  "email": "ana.costa@email.com",
  "cpf": "11122233344",
  "telefone": "(41) 99988-7766",
  "endereco": "Rua XV de Novembro, 100 - Curitiba/PR",
  "ativo": true,
  "dataCadastro": "2024-12-22T14:25:00Z",
  "totalPedidos": 0
}
```

**Response (400 Bad Request) - CPF já existe:**
```json
{
  "message": "CPF já cadastrado"
}
```

**Response (403 Forbidden) - Usuário sem permissão:**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "Forbidden",
  "status": 403
}
```

---

### 6. Atualizar Cliente

**Request:**
```http
PUT /api/clientes/4 HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "nome": "Ana Costa Silva",
  "email": "ana.costa@email.com",
  "telefone": "(41) 99988-7766",
  "endereco": "Rua XV de Novembro, 100 - Apto 501 - Curitiba/PR",
  "ativo": true
}
```

**Response (204 No Content)**

---

## 📦 Produtos

### 7. Listar Produtos (Apenas Ativos)

**Request:**
```http
GET /api/produtos?apenasAtivos=true HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "nome": "Notebook Dell Inspiron 15",
    "descricao": "Intel Core i5 11ª geração, 8GB RAM, 256GB SSD, Tela 15.6\"",
    "preco": 3499.90,
    "estoque": 15,
    "categoria": "Informática",
    "ativo": true,
    "dataCadastro": "2024-12-20T10:00:00Z",
    "emEstoque": true
  },
  {
    "id": 2,
    "nome": "Mouse Logitech MX Master 3",
    "descricao": "Mouse wireless ergonômico, 7 botões programáveis",
    "preco": 599.90,
    "estoque": 50,
    "categoria": "Periféricos",
    "ativo": true,
    "dataCadastro": "2024-12-20T10:05:00Z",
    "emEstoque": true
  }
]
```

---

### 8. Criar Produto

**Request:**
```http
POST /api/produtos HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "nome": "Headset Gamer HyperX Cloud II",
  "descricao": "7.1 Surround Sound, Drivers 53mm, Microfone removível",
  "preco": 499.90,
  "estoque": 25,
  "categoria": "Periféricos",
  "ativo": true
}
```

**Response (201 Created):**
```json
{
  "id": 7,
  "nome": "Headset Gamer HyperX Cloud II",
  "descricao": "7.1 Surround Sound, Drivers 53mm, Microfone removível",
  "preco": 499.90,
  "estoque": 25,
  "categoria": "Periféricos",
  "ativo": true,
  "dataCadastro": "2024-12-22T14:30:00Z",
  "emEstoque": true
}
```

**Response (400 Bad Request) - Preço inválido:**
```json
{
  "message": "Preço deve ser maior que zero"
}
```

---

## 🛒 Pedidos

### 9. Criar Pedido

**Request:**
```http
POST /api/pedidos HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "clienteId": 1,
  "itens": [
    {
      "produtoId": 1,
      "quantidade": 1
    },
    {
      "produtoId": 2,
      "quantidade": 2
    },
    {
      "produtoId": 3,
      "quantidade": 1
    }
  ],
  "observacoes": "Entregar no período da manhã, antes das 12h"
}
```

**Response (201 Created):**
```json
{
  "id": 2,
  "clienteId": 1,
  "clienteNome": "João Silva",
  "dataPedido": "2024-12-22T14:35:00Z",
  "status": "Pendente",
  "valorTotal": 4999.60,
  "observacoes": "Entregar no período da manhã, antes das 12h",
  "itens": [
    {
      "id": 4,
      "produtoId": 1,
      "produtoNome": "Notebook Dell Inspiron 15",
      "quantidade": 1,
      "precoUnitario": 3499.90,
      "subtotal": 3499.90
    },
    {
      "id": 5,
      "produtoId": 2,
      "produtoNome": "Mouse Logitech MX Master 3",
      "quantidade": 2,
      "precoUnitario": 599.90,
      "subtotal": 1199.80
    },
    {
      "id": 6,
      "produtoId": 3,
      "produtoNome": "Teclado Mecânico Redragon K552",
      "quantidade": 1,
      "precoUnitario": 299.90,
      "subtotal": 299.90
    }
  ]
}
```

**Response (400 Bad Request) - Cliente inativo:**
```json
{
  "message": "Cliente inativo não pode realizar pedidos"
}
```

**Response (400 Bad Request) - Estoque insuficiente:**
```json
{
  "message": "Estoque insuficiente para 'Webcam Logitech'. Disponível: 0"
}
```

**Response (400 Bad Request) - Pedido sem itens:**
```json
{
  "message": "Pedido deve conter pelo menos um item"
}
```

---

### 10. Buscar Pedido por ID

**Request:**
```http
GET /api/pedidos/2 HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
{
  "id": 2,
  "clienteId": 1,
  "clienteNome": "João Silva",
  "dataPedido": "2024-12-22T14:35:00Z",
  "status": "Pendente",
  "valorTotal": 4999.60,
  "observacoes": "Entregar no período da manhã, antes das 12h",
  "itens": [
    {
      "id": 4,
      "produtoId": 1,
      "produtoNome": "Notebook Dell Inspiron 15",
      "quantidade": 1,
      "precoUnitario": 3499.90,
      "subtotal": 3499.90
    },
    {
      "id": 5,
      "produtoId": 2,
      "produtoNome": "Mouse Logitech MX Master 3",
      "quantidade": 2,
      "precoUnitario": 599.90,
      "subtotal": 1199.80
    },
    {
      "id": 6,
      "produtoId": 3,
      "produtoNome": "Teclado Mecânico Redragon K552",
      "quantidade": 1,
      "precoUnitario": 299.90,
      "subtotal": 299.90
    }
  ]
}
```

---

### 11. Listar Todos os Pedidos (Admin)

**Request:**
```http
GET /api/pedidos HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "clienteId": 1,
    "clienteNome": "João Silva",
    "dataPedido": "2024-12-20T12:00:00Z",
    "status": "Confirmado",
    "valorTotal": 4699.70,
    "totalItens": 2
  },
  {
    "id": 2,
    "clienteId": 1,
    "clienteNome": "João Silva",
    "dataPedido": "2024-12-22T14:35:00Z",
    "status": "Pendente",
    "valorTotal": 4999.60,
    "totalItens": 3
  }
]
```

---

### 12. Atualizar Status do Pedido

**Request:**
```http
PUT /api/pedidos/2/status HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "novoStatus": "Confirmado"
}
```

**Response (200 OK):**
```json
{
  "message": "Status atualizado com sucesso"
}
```

**Outros status válidos:**
- Pendente
- Confirmado
- Em Separação
- Enviado
- Entregue
- Cancelado

**Response (400 Bad Request) - Status inválido:**
```json
{
  "message": "Status 'EmAndamento' inválido. Use: Pendente, Confirmado, Em Separação, Enviado, Entregue, Cancelado"
}
```

**Response (400 Bad Request) - Pedido já cancelado:**
```json
{
  "message": "Não é possível alterar o status de um pedido cancelado"
}
```

---

### 13. Cancelar Pedido

**Request:**
```http
DELETE /api/pedidos/2 HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
{
  "message": "Pedido cancelado com sucesso"
}
```

**Response (400 Bad Request) - Pedido não pode ser cancelado:**
```json
{
  "message": "Apenas pedidos pendentes podem ser cancelados"
}
```

---

### 14. Listar Pedidos de um Cliente

**Request:**
```http
GET /api/pedidos/cliente/1 HTTP/1.1
Host: localhost:5001
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response (200 OK):**
```json
[
  {
    "id": 1,
    "clienteId": 1,
    "clienteNome": "João Silva",
    "dataPedido": "2024-12-20T12:00:00Z",
    "status": "Confirmado",
    "valorTotal": 4699.70,
    "totalItens": 2
  },
  {
    "id": 2,
    "clienteId": 1,
    "clienteNome": "João Silva",
    "dataPedido": "2024-12-22T14:35:00Z",
    "status": "Cancelado",
    "valorTotal": 4999.60,
    "totalItens": 3
  }
]
```

---

## 🏥 Sistema

### 15. Health Check

**Request:**
```http
GET /health HTTP/1.1
Host: localhost:5001
```

**Response (200 OK) - Sistema saudável:**
```json
{
  "status": "Healthy",
  "totalDuration": "00:00:00.0234567",
  "entries": {
    "database": {
      "data": {},
      "description": "Connection to database is OK",
      "duration": "00:00:00.0123456",
      "status": "Healthy",
      "tags": []
    }
  }
}
```

**Response (503 Service Unavailable) - Banco offline:**
```json
{
  "status": "Unhealthy",
  "totalDuration": "00:00:05.1234567",
  "entries": {
    "database": {
      "data": {},
      "description": "Unable to connect to database",
      "duration": "00:00:05.0123456",
      "exception": "Npgsql.NpgsqlException: ...",
      "status": "Unhealthy",
      "tags": []
    }
  }
}
```

---

### 16. Informações da API

**Request:**
```http
GET / HTTP/1.1
Host: localhost:5001
```

**Response (200 OK):**
```json
{
  "message": "🚀 E-Commerce API está online!",
  "version": "1.0.0",
  "documentation": "/swagger",
  "healthCheck": "/health",
  "endpoints": {
    "auth": "/api/auth",
    "clientes": "/api/clientes",
    "produtos": "/api/produtos",
    "pedidos": "/api/pedidos"
  }
}
```

---

## 🔒 Erros de Autenticação Comuns

### Token Expirado

**Response (401 Unauthorized):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "The token expired at '12/22/2024 14:30:00'"
}
```

### Token Inválido

**Response (401 Unauthorized):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401
}
```

### Token Não Fornecido

**Response (401 Unauthorized):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401
}
```

---

## 💡 Dicas de Uso

### Como Testar no Swagger

1. Faça login no endpoint `/api/auth/login`
2. Copie o token da resposta
3. Clique em **Authorize** no topo
4. Cole: `Bearer {token}`
5. Teste os endpoints protegidos

### Como Testar no Postman

1. Importe a collection `postman-collection.json`
2. Execute a request "Login"
3. O token é salvo automaticamente
4. Todas as outras requests usarão o token

### Formato do Token no Header

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Importante:**
- Use a palavra "Bearer" seguida de um espaço
- Cole o token completo (não corte)
- Token expira em 1 hora (padrão)

---

## 📚 Códigos de Status HTTP

| Código | Significado | Quando Usar |
|--------|-------------|-------------|
| 200 OK | Sucesso | GET, PUT retornou dados |
| 201 Created | Criado | POST criou recurso |
| 204 No Content | Sem conteúdo | PUT, DELETE sem retorno |
| 400 Bad Request | Requisição inválida | Validação falhou |
| 401 Unauthorized | Não autenticado | Token inválido/ausente |
| 403 Forbidden | Sem permissão | Role insuficiente |
| 404 Not Found | Não encontrado | ID não existe |
| 500 Internal Server Error | Erro do servidor | Exception não tratada |

---

**Pronto para testar!** 🚀 Use estes exemplos como base para suas requisições.
