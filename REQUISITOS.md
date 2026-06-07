# Documento de Requisitos - Sistema de Restaurante

## 1. Propósito do Sistema
Desenvolver uma solução distribuída para o gerenciamento de pedidos de um restaurante. O sistema automatiza a verificação de informações de produtos e a disponibilidade de estoque em tempo real, garantindo a integridade dos dados através de microsserviços independentes que se comunicam via REST.

## 2. Usuários
*   **Atendente:** Responsável por realizar o lançamento dos pedidos dos clientes.
*   **Estoquista:** Responsável por monitorar a quantidade de produtos disponíveis.
*   **Administrador:** Responsável pela manutenção do catálogo de produtos (preços e categorias).

## 3. Requisitos Funcionais
*   **RF01:** O sistema deve listar todos os produtos cadastrados no `ProductService`.
*   **RF02:** O sistema deve permitir a consulta individual de um produto para obtenção de nome e preço.
*   **RF03:** O sistema deve consultar o `InventoryService` para verificar se há saldo suficiente antes de processar um pedido.
*   **RF04:** O sistema deve registrar pedidos com status 'APPROVED' caso haja estoque e 'REJECTED' caso contrário.
*   **RF05:** O sistema deve realizar a baixa automática no estoque (`InventoryService`) sempre que um pedido for aprovado.
*   **RF06:** O sistema deve manter um histórico de todos os pedidos realizados para auditoria.

---

## 4. Análise Técnica de Integrações (Critério 2)

As operações implementadas no `OrderManager.cs` do **OrderService** atendem plenamente aos requisitos:

1.  **Busca Simples 1 (Atende 2.a):** O `OrderService` faz um `GET` no `ProductService` para buscar `Nome` e `Preço`. É uma busca de dados simples entre serviços.
2.  **Busca Simples 2 (Atende 2.a):** O `OrderService` faz um `GET` no `InventoryService` para buscar a `Quantidade`. É a segunda busca de dados simples exigida.
3.  **Alteração de Dados (Atende 2.b):** O `OrderService` faz um `PUT` no `InventoryService` enviando o comando de decremento. Esta é a operação de alteração disparada por um serviço para o outro.
