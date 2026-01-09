# 🏗️ Gerenciamento Migração Monolito Para Microserviços

Este sistema é uma ferramenta de gestão estratégica e operacional para auxiliar arquitetos e gestores no complexo processo de decomposição de sistemas monolíticos em arquiteturas de microsserviços.

O projeto permite o mapeamento de domínios, definição de etapas de migração, acompanhamento de métricas e gestão de equipes, utilizando o padrão **Strangler Fig (Padrão Figo Estrangulador)** para uma transição segura.

## 🚀 Tecnologias Utilizadas

* **Linguagem:** C# (.NET 8)
* **ORM:** Entity Framework Core (EF Core)
* **Banco de Dados:** SQL Server
* **Containerização:** Docker & Docker Compose

---

## 📊 Arquitetura de Dados

O sistema baseia-se na entidade central **Projeto**, que governa os seguintes módulos:

| Entidade | Descrição / Estados |
| --- | --- |
| **Domínio de Negócio** | Identificado, Em Análise, Em Migração, Migrado. |
| **Microsserviços** | Planejado, Em Desenvolvimento, Em Teste, Em Produção (Strangler), Ativo, Descontinuado. |
| **Etapa de Migração** | Pendente, Em Progresso, Concluída, Atrasada. |
| **Objetivos** | Tipos: Performance, Escalabilidade, Custo, Agilidade, Segurança. |
| **Equipe** | Gestão de squads e membros vinculados. |

---

## 🛠️ Como Executar o Projeto

A aplicação foi totalmente configurada para rodar via **Docker**, facilitando a configuração do ambiente e garantindo que o banco de dados SQL Server suba com todas as migrações aplicadas automaticamente.

### Pré-requisitos

* [Docker Desktop](https://www.docker.com/products/docker-desktop/) instalado.
* Portas `8090` (API) e `1433` (SQL Server) disponíveis.

### Passo a Passo

1. **Clone o repositório:**
```bash
git clone https://github.com/seu-usuario/migration-manager.git
cd migration-manager

```


2. **Suba os containers:**
O comando abaixo irá buildar a imagem da aplicação, baixar a imagem do SQL Server, criar a rede e aplicar as **Entity Framework Migrations**.
```bash
docker-compose up --build

```


3. **Acesse a aplicação:**
Assim que o log do console indicar que o servidor está rodando, você poderá acessar o Swagger (se configurado) ou os endpoints em:
* API: `http://localhost:8090`
* Database: `localhost,1433` (User: `sa`, Password: `Your_Password_Here`)



---

## 📂 Estrutura do Projeto

* **`Domain/`**: Contém as entidades e Enums (Status do Projeto, Prioridades, Tipos de Objetivos).
* **`Data/`**: Contexto do EF Core e mapeamentos.
* **`Migrations/`**: Histórico de versões do banco de dados.
* **`Docker/`**: Arquivos de configuração de infraestrutura.

---

## 📈 Regras de Negócio Implementadas

* **Status do Projeto:** O fluxo segue a ordem: `Planejamento` ➔ `Em Andamento` ➔ `Pausado/Concluído/Cancelado`.
* **Priorização:** Objetivos possuem pesos (Alta, Média, Baixa) para cálculo de impacto.
* **Evolução do Microsserviço:** Suporte nativo ao status de `Strangler Fig`, permitindo identificar serviços que estão coexistindo com o monolito.

---

## 📝 Licença

---
