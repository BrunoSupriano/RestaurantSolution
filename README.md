# Restaurante Microservices Solution

## 1. Documento de Requisitos

### a. Propósito do Sistema
O sistema tem como objetivo gerenciar pedidos de um restaurante de forma distribuída, garantindo que o cardápio (produtos) e o estoque sejam consultados e atualizados automaticamente a cada novo pedido. O foco é demonstrar a comunicação síncrona entre microsserviços.

### b. Usuários
*   **Atendentes/Operadores:** Criam pedidos e monitoram o histórico.
*   **Gerentes de Estoque:** Consultam a disponibilidade de itens.
*   **Administradores de Sistema:** Gerenciam o catálogo de produtos.

### c. Requisitos Funcionais (RF)
*   **RF01 - Gerenciar Produtos:** O sistema deve permitir listar e consultar produtos.
*   **RF02 - Gerenciar Estoque:** O sistema deve manter o saldo atualizado de cada produto.
*   **RF03 - Criar Pedido:** O sistema deve validar se o produto existe e se há estoque antes de aprovar um pedido.
*   **RF04 - Atualização Automática de Estoque:** Ao aprovar um pedido, o estoque do produto deve ser decrementado automaticamente.
*   **RF05 - Histórico de Pedidos:** O sistema deve listar todos os pedidos com status (APPROVED/REJECTED).

---

## 2. Descritivo Técnico

A solução é composta por 3 microsserviços desenvolvidos em **.NET 8** utilizando **Entity Framework Core** e **SQLite**.

### Microsserviços:
1.  **ProductService (Porta 5001):** Gerencia o catálogo de produtos (Hambúrguer, Pizza, etc.).
2.  **InventoryService (Porta 5002):** Gerencia a quantidade disponível de cada item.
3.  **OrderService (Porta 5003):** Orquestra a criação de pedidos e realiza a comunicação com os outros dois serviços.

### Integrações Demonstradas:
*   **Busca Simples 1 (Order -> Product):** O OrderService consulta os detalhes do produto (nome e preço) para compor o pedido.
*   **Busca Simples 2 (Order -> Inventory):** O OrderService verifica a disponibilidade de estoque antes de confirmar a venda.
*   **Alteração de Dados (Order -> Inventory):** Após validar o estoque, o OrderService solicita a baixa (decremento) da quantidade vendida no InventoryService.

---

## 3. Como Rodar o Projeto

1.  Abra a pasta `RestaurantSolution`.
2.  Execute o arquivo `run_backends.bat`.
3.  Abra o arquivo `Frontend/index.html` no navegador.
4.  O Swagger de cada serviço abrirá automaticamente nas portas 5001, 5002 e 5003.
