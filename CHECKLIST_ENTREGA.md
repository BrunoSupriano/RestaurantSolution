# Checklist de Entrega do Projeto

Este documento serve como guia para conferência dos requisitos solicitados para o trabalho.

| Item | Requisito | Status | Localização/Evidência |
| :--- | :--- | :---: | :--- |
| **1** | Pelo menos três microsserviços | ✅ | `ProductService`, `InventoryService`, `OrderService` |
| **2.a** | Busca simples 1 entre serviços | ✅ | `OrderService` ➔ `ProductService` (Busca Nome/Preço) |
| **2.a** | Busca simples 2 entre serviços | ✅ | `OrderService` ➔ `InventoryService` (Consulta Qtd) |
| **2.b** | Alteração de dados entre serviços | ✅ | `OrderService` ➔ `InventoryService` (PUT /decrease) |
| **3** | Template estudado (.NET, SQLite, REST) | ✅ | Projetos em .NET 8, EF Core e SQLite (.db individuais) |
| **4.a** | Propósito do sistema no documento | ✅ | Arquivos `README.md` e `REQUISITOS.md` |
| **4.b** | Lista de usuários no documento | ✅ | Arquivos `README.md` e `REQUISITOS.md` |
| **4.c** | Lista de requisitos funcionais | ✅ | Arquivos `README.md` e `REQUISITOS.md` |
| **5** | Descritivo técnico dos microsserviços | ✅ | Seção "Descritivo Técnico" no `README.md` |
| **6** | GitHub e Documentação no Readme | ✅ | Projeto estruturado e `README.md` completo |
| **7** | Outros elementos (Diferenciais) | ✅ | Front-end interativo, Script `.bat` de auto-startup |

---

### Notas para a Apresentação:

*   **Demonstração das Buscas:** No Front-end, mostre que ao digitar apenas o ID do produto no "Criar Pedido", o sistema busca automaticamente o nome no outro serviço para exibir no histórico.
*   **Demonstração da Alteração:** Mostre a tabela de estoque antes e depois de um pedido aprovado para evidenciar a baixa automática.
*   **Demonstração do SQLite:** Mostre que na raiz de cada pasta de projeto existe um arquivo `.db` diferente (`products.db`, `inventory.db`, `orders.db`), provando a independência dos bancos.
