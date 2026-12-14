# ExoApi

API REST desenvolvida em ASP.NET Core para gerenciamento de projetos, utilizando C#, Entity Framework Core e SQL Server.

## Tecnologias utilizadas

- C#
- ASP.NET Core 10
- Entity Framework Core
- SQL Server
- JWT (JSON Web Token)
- Swagger

## Funcionalidades

- Listar todos os projetos.
- Buscar um projeto pelo ID.
- Cadastrar novos projetos.
- Atualizar projetos existentes.
- Excluir projetos.
- Autenticação utilizando JWT.
- Autorização baseada em funções (roles).

## Endpoints

| Método | Endpoint | Descrição | Autenticação |
|---|---|---|---|
| GET | `/api/Projetos` | Listar projetos | Não |
| GET | `/api/Projetos/{id}` | Buscar projeto por ID | Não |
| POST | `/api/Projetos` | Cadastrar projeto | JWT |
| PUT | `/api/Projetos/{id}` | Atualizar projeto | JWT |
| DELETE | `/api/Projetos/{id}` | Excluir projeto | JWT (Admin) |
| POST | `/api/Auth/login` | Realizar login | Não |

## Configuração e execução

### 1. Pré-requisitos

- .NET SDK 10
- SQL Server
- Entity Framework Core Tools

### 2. Configurar o banco de dados

Crie um banco de dados no SQL Server e configure a connection string no `appsettings.json`, utilizando sua própria instância.

### 3. Configurar os segredos

Configure as informações JWT utilizando User Secrets:

```bash
dotnet user-secrets init
```

Adicione os valores correspondentes às configurações utilizadas pela aplicação:

```bash
dotnet user-secrets set "Jwt:Key" "SUA_CHAVE_SECRETA"
dotnet user-secrets set "Jwt:Issuer" "SEU_ISSUER"
dotnet user-secrets set "Jwt:Audience" "SUA_AUDIENCE"
```

Configure também as credenciais utilizadas pelo endpoint de login, conforme os nomes definidos no código.

### 4. Executar a aplicação

```bash
dotnet restore
dotnet run
```

### 5. Acessar o Swagger

Após iniciar a aplicação, acesse:

`https://localhost:PORTA/swagger`

Substitua PORTA pela porta informada no terminal.

## Estrutura do projeto

```text
ExoApi/
├── Controllers/
├── Data/
│   ├── DTO/
│   └── AppDbContext.cs
├── Models/
├── Services/
├── Properties/
├── Program.cs
├── appsettings.json
└── README.md
```

## Autenticação

A API utiliza JWT para autenticação dos usuários.

As operações de cadastro e atualização exigem autenticação. A exclusão de projetos exige autenticação e a função Admin.

## Autor

Desenvolvido como atividade do curso de Desenvolvedor Backend.