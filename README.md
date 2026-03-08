# 💎 Nexus Task Engine - API Loja de Semijoias

[![.NET 7](https://img.shields.io/badge/.NET-7.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql)](https://www.postgresql.org/)
[![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?logo=swagger)](https://swagger.io/)

API REST de alta performance em C# para gerenciamento de uma **loja de semijoias real**. Desenvolvida com arquitetura em camadas, validação FluentValidation, persistência em PostgreSQL e documentação Swagger profissional.

---

## 📖 A História do Projeto

O **Nexus Task Engine** nasceu da necessidade de ter uma API robusta e escalável para gerenciar o dia a dia de uma loja de semijoias. O sistema foi pensado para atender operações reais: cadastro de produtos (colares, brincos, pulseiras, anéis), gestão de clientes, pedidos e controle de estoque.

### Por que "Nexus"?

*Nexus* significa **ponto de conexão** — e é exatamente isso que esta API representa: o elo entre o negócio da loja e os sistemas que consomem seus dados (sites, aplicativos, PDVs). O motor (*Engine*) processa as tarefas do fluxo de trabalho: vendas, estoque, pedidos e entregas.

### Diferenciais do Projeto

| Diferencial | Descrição |
|-------------|-----------|
| **Banco Real** | PostgreSQL dockerizado para desenvolvimento e produção |
| **Arquitetura em Camadas** | Separação clara entre Modelos, DTOs, Services e Controllers |
| **Segurança & Validação** | FluentValidation impede dados inválidos de chegarem ao banco |
| **Documentação Profissional** | Swagger com comentários XML em português |
| **Clean Code & SOLID** | Código limpo, comentado e seguindo princípios SOLID |

---

## 🏗️ Arquitetura

```
NexusTaskEngine/
├── src/
│   ├── NexusTaskEngine.API/          # Controllers, Program.cs, configuração
│   ├── NexusTaskEngine.Application/  # DTOs, Services, Validators (FluentValidation)
│   ├── NexusTaskEngine.Domain/       # Entidades de domínio
│   └── NexusTaskEngine.Infrastructure/ # DbContext, Entity Framework, PostgreSQL
├── docker-compose.yml                # PostgreSQL em Docker
└── README.md
```

### Camadas

- **Domain**: Entidades puras (Categoria, Produto, Cliente, Pedido, ItemPedido)
- **Application**: DTOs, serviços de negócio e validadores FluentValidation
- **Infrastructure**: Persistência com Entity Framework Core e PostgreSQL
- **API**: Controllers REST e configuração da aplicação

---

## 🚀 Como Executar

### Pré-requisitos

- [.NET 7 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (para PostgreSQL)

### 1. Subir o PostgreSQL com Docker

```bash
docker-compose up -d
```

### 2. Criar o banco e aplicar migrações

```bash
cd src/NexusTaskEngine.API
dotnet ef database update --project ../NexusTaskEngine.Infrastructure
```

> **Nota**: Se não existir migração, crie com:
> ```bash
> dotnet ef migrations add InitialCreate --project ../NexusTaskEngine.Infrastructure --startup-project .
> dotnet ef database update --project ../NexusTaskEngine.Infrastructure
> ```

### 3. Executar a API

```bash
dotnet run
```

A API estará disponível em **http://localhost:5072**  
Documentação Swagger em **http://localhost:5072/swagger**

---

## 📡 Endpoints Principais

| Método | Rota | Descrição |
|--------|------|-----------|
| GET | `/api/categorias` | Lista categorias |
| POST | `/api/categorias` | Cria categoria |
| GET | `/api/produtos` | Lista produtos |
| POST | `/api/produtos` | Cria produto |
| GET | `/api/clientes` | Lista clientes |
| POST | `/api/clientes` | Cria cliente |
| GET | `/api/pedidos` | Lista pedidos |
| POST | `/api/pedidos` | Cria pedido |

---

## 🗄️ Modelo de Dados

- **Categoria**: Nome, descrição, ativo (ex: Colares, Brincos)
- **Produto**: Nome, SKU, preço, estoque, categoria
- **Cliente**: Nome, e-mail, telefone, CPF, endereço
- **Pedido**: Número, cliente, status (Pendente→Confirmado→Enviado→Entregue), itens
- **ItemPedido**: Produto, quantidade, preço unitário

---

## 🔧 Configuração

A connection string do PostgreSQL está em `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=nexus_semijoias;Username=postgres;Password=postgres"
  }
}
```

Para produção, use variáveis de ambiente ou secrets.

---

## 📚 Tecnologias

- **.NET 7** - Framework principal
- **Entity Framework Core 7** - ORM
- **Npgsql** - Provedor PostgreSQL
- **FluentValidation** - Validação de entrada
- **Swashbuckle (Swagger)** - Documentação OpenAPI

---

## 📝 Licença

Projeto desenvolvido para fins educacionais e portfólio.

---

**Nexus Task Engine** — *Conectando sua loja ao mundo digital* 💎
