# Oficina Mecânica — Trabalho Prático C# / .NET Core

Trabalho prático da disciplina **Desenvolvimento em C# e .NET Core** — Sistemas de Informação, UNIPAM.

## 1. Identificação

| | |
|---|---|
| **Integrante** | Lucas Moraes |
| **Domínio escolhido** | Oficina Mecânica |
| **Entidade pai (1)** | `Cliente` |
| **Entidade filha (N)** | `OrdemServico` |

Um **Cliente** pode possuir várias **Ordens de Serviço**, e cada Ordem de Serviço pertence a um único Cliente (relacionamento **1:N**).

### Entidades

**Cliente** (pai)

| Propriedade | Tipo | Observação |
|---|---|---|
| `Id` | `int` | Chave primária |
| `Nome` | `string` | Obrigatório, 3 a 100 caracteres |
| `Telefone` | `string` | Obrigatório |
| `Email` | `string` | Obrigatório e único |
| `DataCadastro` | `DateOnly` | Preenchida automaticamente na criação |
| `OrdensServico` | `ICollection<OrdemServico>` | Navegação 1:N |

**OrdemServico** (filha)

| Propriedade | Tipo | Observação |
|---|---|---|
| `Id` | `int` | Chave primária |
| `Descricao` | `string` | Obrigatório, até 250 caracteres |
| `Valor` | `decimal(10,2)` | Maior que zero e até R$ 100.000,00 |
| `DataEntrada` | `DateOnly` | Não pode ser retroativa |
| `ClienteId` | `int` | Chave estrangeira para `Cliente` |
| `Cliente` | `Cliente` | Navegação |

## 2. Arquitetura em camadas

```
OficinaMecanica.sln
└── src/
    ├── OficinaMecanica.Domain          → Entidades, interfaces de repositório (IRepository) e exceções de negócio
    ├── OficinaMecanica.Infrastructure  → AppDbContext, mapeamentos (Fluent API), Migrations e repositórios
    ├── OficinaMecanica.Application     → Serviços com as regras de negócio e validações
    └── OficinaMecanica.Web             → ASP.NET Core MVC (Razor), ViewModels/DTOs e API REST
```

Dependências entre projetos:

```
Web ──► Application ──► Domain
 └────► Infrastructure ─┘
```

O projeto **Domain** não depende de nenhum outro projeto.

## 3. Regras de negócio (camada Application)

Todas ficam nos serviços (`ClienteService` e `OrdemServicoService`) e lançam `BusinessException` quando violadas. Os controllers tratam essa exceção: o MVC mostra a mensagem na tela e a API retorna **400 Bad Request**.

1. **Não é permitido excluir um cliente que tenha ordens de serviço vinculadas.**
2. **O e-mail do cliente não pode se repetir** entre clientes cadastrados.
3. **O valor da ordem de serviço deve ser maior que zero** e no máximo R$ 100.000,00.
4. **A data de entrada da OS não pode ser retroativa** (anterior à data de hoje). Na edição a regra só vale se a data for alterada.
5. **A OS precisa estar vinculada a um cliente existente.**

Registros inexistentes lançam `NotFoundException`, que vira **404 Not Found** na API.

## 4. Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- PostgreSQL rodando localmente

A string de conexão fica em `src/OficinaMecanica.Web/appsettings.json`:

```
Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres
```

Se o seu PostgreSQL usar outra porta ou senha, altere essa linha (ou defina a variável de ambiente `ConnectionStrings__DefaultConnection`).

## 5. Comandos de execução

Execute os comandos a partir da **raiz do repositório** (onde fica o `OficinaMecanica.sln`).

**1. Restaurar as ferramentas locais (instala o `dotnet-ef` definido em `.config/dotnet-tools.json`):**

```bash
dotnet tool restore
```

> Alternativa: instalar globalmente com `dotnet tool install --global dotnet-ef --version 8.0.11`.

**2. Restaurar os pacotes e compilar:**

```bash
dotnet build
```

**3. Aplicar as migrations (cria o banco `trabalho_dotnet` e as tabelas):**

```bash
dotnet ef database update --project src/OficinaMecanica.Infrastructure --startup-project src/OficinaMecanica.Web
```

**4. Iniciar a aplicação:**

```bash
dotnet run --project src/OficinaMecanica.Web
```

**5. Acessar no navegador:**

- Interface web (MVC): <http://localhost:5080>
- Swagger (API REST): <http://localhost:5080/swagger>

> Para criar uma nova migration após alterar as entidades:
> `dotnet ef migrations add NomeDaMigration --project src/OficinaMecanica.Infrastructure --startup-project src/OficinaMecanica.Web --output-dir Data/Migrations`

## 6. Interface Web (MVC)

| Tela | Rota |
|---|---|
| Início (resumo) | `/` |
| Clientes — listar, cadastrar, editar, detalhes e excluir | `/Clientes` |
| Ordens de Serviço — listar, cadastrar, editar, detalhes e excluir | `/OrdensServico` |

- As views usam Tag Helpers (`asp-for`, `asp-action`, `asp-controller`, `asp-items`, `asp-validation-for`).
- A listagem de Ordens de Serviço mostra o **nome do cliente**, carregado com `.Include(o => o.Cliente)` no repositório.
- Os formulários de criação e edição de OS usam um `<select>` preenchido por um `SelectList` de clientes.

## 7. API REST

Rota base: `api/[controller]`.

### Ordens de Serviço (entidade filha)

| Método | Rota | Retorno |
|---|---|---|
| GET | `/api/ordensservico` | 200 OK — lista todas |
| GET | `/api/ordensservico/{id}` | 200 OK ou 404 Not Found |
| POST | `/api/ordensservico` | 201 Created ou 400 Bad Request |
| PUT | `/api/ordensservico/{id}` | 200 OK, 400 Bad Request ou 404 Not Found |
| DELETE | `/api/ordensservico/{id}` | 204 No Content ou 404 Not Found |

### Clientes (entidade pai — opcional)

Mesmos endpoints em `/api/clientes`. O `DELETE` retorna **400** se o cliente tiver ordens de serviço.

## 8. Exemplos de requisição JSON

Também há um arquivo pronto para testar no Visual Studio / VS Code / Rider: [`src/OficinaMecanica.Web/OficinaMecanica.Web.http`](src/OficinaMecanica.Web/OficinaMecanica.Web.http).

Antes de criar uma OS é preciso existir um cliente:

**POST `/api/clientes`**

```json
{
  "nome": "João da Silva",
  "telefone": "(34) 99999-1234",
  "email": "joao.silva@email.com"
}
```

**POST `/api/ordensservico`** → `201 Created`

> A `dataEntrada` deve ser **hoje ou uma data futura** (regra de negócio de data não retroativa).

```json
{
  "descricao": "Troca de óleo e filtro",
  "valor": 250.00,
  "dataEntrada": "2026-12-15",
  "clienteId": 1
}
```

Resposta:

```json
{
  "id": 1,
  "descricao": "Troca de óleo e filtro",
  "valor": 250.00,
  "dataEntrada": "2026-12-15",
  "clienteId": 1,
  "clienteNome": "João da Silva"
}
```

**PUT `/api/ordensservico/1`** → `200 OK`

```json
{
  "descricao": "Troca de óleo, filtro de óleo e filtro de ar",
  "valor": 320.50,
  "dataEntrada": "2026-12-15",
  "clienteId": 1
}
```

**Exemplo de erro de regra de negócio** (valor negativo) → `400 Bad Request`

```json
{
  "mensagem": "O valor da ordem de serviço deve ser maior que zero."
}
```

## 9. Tecnologias

- .NET 8 / ASP.NET Core MVC (Razor)
- Entity Framework Core 8 (Code-First + Migrations)
- PostgreSQL (Npgsql.EntityFrameworkCore.PostgreSQL)
- Swagger (Swashbuckle)
- Bootstrap 5
