-- ============================================================================
-- SCRIPT DE CRIAÇÃO DO BANCO DE DADOS - E-COMMERCE API
-- ============================================================================
-- Database: PostgreSQL
-- Execute este script para criar o banco manualmente (opcional)
-- O Entity Framework também pode criar automaticamente via migrations
-- ============================================================================

-- Criar banco de dados
CREATE DATABASE ecommerce_db;

-- Conectar ao banco
\c ecommerce_db;

-- ============================================================================
-- TABELA: Usuarios
-- ============================================================================
CREATE TABLE "Usuarios" (
    "Id" SERIAL PRIMARY KEY,
    "Nome" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(100) NOT NULL UNIQUE,
    "SenhaHash" TEXT NOT NULL,
    "Role" VARCHAR(20) NOT NULL DEFAULT 'User',
    "Ativo" BOOLEAN NOT NULL DEFAULT true,
    "DataCriacao" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_usuarios_email ON "Usuarios"("Email");

-- ============================================================================
-- TABELA: Clientes
-- ============================================================================
CREATE TABLE "Clientes" (
    "Id" SERIAL PRIMARY KEY,
    "Nome" VARCHAR(100) NOT NULL,
    "Email" VARCHAR(100) NOT NULL UNIQUE,
    "Cpf" VARCHAR(11) NOT NULL UNIQUE,
    "Telefone" VARCHAR(20),
    "Endereco" VARCHAR(200),
    "Ativo" BOOLEAN NOT NULL DEFAULT true,
    "DataCadastro" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_clientes_email ON "Clientes"("Email");
CREATE INDEX idx_clientes_cpf ON "Clientes"("Cpf");

-- ============================================================================
-- TABELA: Produtos
-- ============================================================================
CREATE TABLE "Produtos" (
    "Id" SERIAL PRIMARY KEY,
    "Nome" VARCHAR(150) NOT NULL,
    "Descricao" VARCHAR(500),
    "Preco" DECIMAL(18,2) NOT NULL CHECK ("Preco" > 0),
    "Estoque" INTEGER NOT NULL DEFAULT 0 CHECK ("Estoque" >= 0),
    "Categoria" VARCHAR(50),
    "Ativo" BOOLEAN NOT NULL DEFAULT true,
    "DataCadastro" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_produtos_nome ON "Produtos"("Nome");
CREATE INDEX idx_produtos_categoria ON "Produtos"("Categoria");

-- ============================================================================
-- TABELA: Pedidos
-- ============================================================================
CREATE TABLE "Pedidos" (
    "Id" SERIAL PRIMARY KEY,
    "ClienteId" INTEGER NOT NULL,
    "DataPedido" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    "Status" VARCHAR(50) NOT NULL DEFAULT 'Pendente',
    "ValorTotal" DECIMAL(18,2) NOT NULL DEFAULT 0,
    "Observacoes" VARCHAR(300),
    
    CONSTRAINT fk_pedidos_clientes 
        FOREIGN KEY ("ClienteId") 
        REFERENCES "Clientes"("Id") 
        ON DELETE RESTRICT
);

CREATE INDEX idx_pedidos_cliente ON "Pedidos"("ClienteId");
CREATE INDEX idx_pedidos_data ON "Pedidos"("DataPedido");
CREATE INDEX idx_pedidos_status ON "Pedidos"("Status");

-- ============================================================================
-- TABELA: PedidoItens
-- ============================================================================
CREATE TABLE "PedidoItens" (
    "Id" SERIAL PRIMARY KEY,
    "PedidoId" INTEGER NOT NULL,
    "ProdutoId" INTEGER NOT NULL,
    "Quantidade" INTEGER NOT NULL CHECK ("Quantidade" > 0),
    "PrecoUnitario" DECIMAL(18,2) NOT NULL,
    "Subtotal" DECIMAL(18,2) NOT NULL,
    
    CONSTRAINT fk_pedidoitens_pedidos 
        FOREIGN KEY ("PedidoId") 
        REFERENCES "Pedidos"("Id") 
        ON DELETE CASCADE,
    
    CONSTRAINT fk_pedidoitens_produtos 
        FOREIGN KEY ("ProdutoId") 
        REFERENCES "Produtos"("Id") 
        ON DELETE RESTRICT
);

CREATE INDEX idx_pedidoitens_pedido ON "PedidoItens"("PedidoId");
CREATE INDEX idx_pedidoitens_produto ON "PedidoItens"("ProdutoId");

-- ============================================================================
-- DADOS INICIAIS (SEED)
-- ============================================================================

-- Inserir usuários de teste
INSERT INTO "Usuarios" ("Nome", "Email", "SenhaHash", "Role", "Ativo")
VALUES 
    ('Administrador', 'admin@ecommerce.com', '$2a$11$exemplo_hash_admin', 'Admin', true),
    ('Usuário Teste', 'user@ecommerce.com', '$2a$11$exemplo_hash_user', 'User', true);

-- Inserir clientes de exemplo
INSERT INTO "Clientes" ("Nome", "Email", "Cpf", "Telefone", "Endereco", "Ativo")
VALUES 
    ('João Silva', 'joao.silva@email.com', '12345678901', '(11) 98765-4321', 'Rua das Flores, 123 - São Paulo/SP', true),
    ('Maria Santos', 'maria.santos@email.com', '98765432109', '(21) 97654-3210', 'Av. Atlântica, 456 - Rio de Janeiro/RJ', true);

-- Inserir produtos de exemplo
INSERT INTO "Produtos" ("Nome", "Descricao", "Preco", "Estoque", "Categoria", "Ativo")
VALUES 
    ('Notebook Dell Inspiron 15', 'Intel Core i5, 8GB RAM, 256GB SSD', 3499.90, 15, 'Informática', true),
    ('Mouse Logitech MX Master 3', 'Mouse wireless ergonômico', 599.90, 50, 'Periféricos', true),
    ('Teclado Mecânico Redragon K552', 'Switch Outemu Blue, RGB', 299.90, 30, 'Periféricos', true);

-- ============================================================================
-- VIEWS ÚTEIS (OPCIONAL)
-- ============================================================================

-- View: Resumo de vendas por produto
CREATE VIEW vw_vendas_por_produto AS
SELECT 
    p."Id" AS "ProdutoId",
    p."Nome" AS "ProdutoNome",
    COUNT(DISTINCT pi."PedidoId") AS "TotalPedidos",
    SUM(pi."Quantidade") AS "QuantidadeVendida",
    SUM(pi."Subtotal") AS "ReceitaTotal"
FROM "Produtos" p
LEFT JOIN "PedidoItens" pi ON p."Id" = pi."ProdutoId"
GROUP BY p."Id", p."Nome";

-- View: Resumo de pedidos por cliente
CREATE VIEW vw_pedidos_por_cliente AS
SELECT 
    c."Id" AS "ClienteId",
    c."Nome" AS "ClienteNome",
    COUNT(p."Id") AS "TotalPedidos",
    COALESCE(SUM(p."ValorTotal"), 0) AS "ValorTotalGasto"
FROM "Clientes" c
LEFT JOIN "Pedidos" p ON c."Id" = p."ClienteId"
GROUP BY c."Id", c."Nome";

-- ============================================================================
-- COMENTÁRIOS NAS TABELAS
-- ============================================================================

COMMENT ON TABLE "Usuarios" IS 'Usuários do sistema para autenticação';
COMMENT ON TABLE "Clientes" IS 'Clientes que realizam pedidos';
COMMENT ON TABLE "Produtos" IS 'Catálogo de produtos disponíveis';
COMMENT ON TABLE "Pedidos" IS 'Pedidos realizados pelos clientes';
COMMENT ON TABLE "PedidoItens" IS 'Itens individuais de cada pedido';

-- ============================================================================
-- FIM DO SCRIPT
-- ============================================================================
-- Para usar o Entity Framework, você NÃO precisa executar este script.
-- Basta rodar: dotnet ef migrations add InitialCreate && dotnet ef database update
-- ============================================================================
