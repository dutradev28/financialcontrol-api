# Financial Control API

API REST desenvolvida com .NET 9.0 seguindo os princípios de **Domain-Driven Design (DDD)** e **Clean Architecture**, com autenticação JWT.

## Arquitetura

O projeto está organizado em camadas seguindo os princípios da Clean Architecture:

### Camadas

```
src/
├── FinancialControl.Domain/          # Camada de Domínio
│   ├── Entities/                     # Entidades do domínio
│   ├── ValueObjects/                 # Objetos de valor
│   ├── Interfaces/                   # Interfaces de repositórios
│   ├── Exceptions/                   # Exceções de domínio
│   └── Common/                       # Classes base (Entity, ValueObject)
│
├── FinancialControl.Application/     # Camada de Aplicação
│   ├── DTOs/                         # Data Transfer Objects
│   ├── UseCases/                     # Casos de uso
│   ├── Interfaces/                   # Interfaces de serviços
│   └── Common/                       # Classes comuns (Result pattern)
│
├── FinancialControl.Infrastructure/  # Camada de Infraestrutura
│   ├── Data/                         # DbContext, UnitOfWork
│   ├── Repositories/                 # Implementação de repositórios
│   ├── Identity/                     # JWT, PasswordHasher
│   └── Persistence/                  # Configurações do EF Core
│
└── FinancialControl.API/             # Camada de Apresentação
    ├── Controllers/                  # Controllers da API
    ├── Middlewares/                  # Middlewares customizados
    └── Program.cs                    # Configuração da aplicação
```

## Princípios Aplicados

- **Domain-Driven Design (DDD)**: Entidades, Value Objects, Agregados
- **Clean Architecture**: Separação de responsabilidades em camadas
- **SOLID**: Princípios de design orientado a objetos
- **Repository Pattern**: Abstração da camada de dados
- **Unit of Work**: Gerenciamento de transações
- **Result Pattern**: Tratamento de erros sem exceções

## Tecnologias Utilizadas

- **.NET 9.0**
- **Entity Framework Core 9.0**
- **PostgreSQL** (via Npgsql)
- **JWT Bearer Authentication**
- **BCrypt** para hash de senhas
- **Swagger/OpenAPI**

## Pré-requisitos

- .NET 9.0 SDK
- PostgreSQL 12+ (ou Docker)
- Visual Studio 2022 / VS Code / Rider

## Configuração

### 1. Clone o repositório

```bash
git clone <repository-url>
cd financialcontrol-api
```

### 2. Instale o PostgreSQL

#### Opção A: Docker (Recomendado)
```bash
docker run --name postgres-financialcontrol -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16
```

#### Opção B: Instalação Local
Baixe e instale o PostgreSQL: https://www.postgresql.org/download/

### 3. Configure a Connection String

Edite o arquivo `src/FinancialControl.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=FinancialControlDB;Username=postgres;Password=postgres"
  }
}
```

**Importante**: Troque a senha `postgres` por uma senha forte em produção!

### 4. Configure o JWT Secret

No mesmo arquivo `appsettings.json`, configure uma chave secreta forte:

```json
{
  "JwtSettings": {
    "Secret": "sua-chave-secreta-muito-forte-com-pelo-menos-32-caracteres",
    "Issuer": "FinancialControl.API",
    "Audience": "FinancialControl.Client",
    "ExpiryMinutes": 60
  }
}
```

### 5. Crie o banco de dados

```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../FinancialControl.API
dotnet ef database update --startup-project ../FinancialControl.API
```

### 6. Execute a aplicação

```bash
cd src/FinancialControl.API
dotnet run
```

A API estará disponível em:
- HTTPS: `https://localhost:5001`
- HTTP: `http://localhost:5000`
- Swagger: `https://localhost:5001/swagger`

## Endpoints Disponíveis

### Autenticação

#### Registrar novo usuário
```http
POST /api/auth/register
Content-Type: application/json

{
  "name": "João Silva",
  "email": "joao@email.com",
  "password": "senha123"
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "joao@email.com",
  "password": "senha123"
}
```

Resposta:
```json
{
  "userId": "guid",
  "name": "João Silva",
  "email": "joao@email.com",
  "token": "eyJhbGciOiJIUzI1NiIs..."
}
```

### Usuários (Requer autenticação)

#### Buscar usuário por ID
```http
GET /api/users/{id}
Authorization: Bearer {token}
```

## Estrutura de Exemplo

### Entidade User

```csharp
// Domain/Entities/User.cs
public class User : Entity
{
    public string Name { get; private set; }
    public Email Email { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; }
}
```

### Value Object Email

```csharp
// Domain/ValueObjects/Email.cs
public sealed class Email : ValueObject
{
    public string Value { get; private set; }

    public static Email Create(string email)
    {
        // Validação
        return new Email(email);
    }
}
```

### Use Case

```csharp
// Application/UseCases/Auth/LoginUseCase.cs
public class LoginUseCase
{
    public async Task<Result<LoginResponse>> ExecuteAsync(LoginRequest request)
    {
        // Lógica de negócio
    }
}
```

## Como Estender

### Adicionar nova entidade

1. Crie a entidade em `Domain/Entities/`
2. Crie a interface do repositório em `Domain/Interfaces/`
3. Crie a configuração do EF em `Infrastructure/Persistence/Configurations/`
4. Implemente o repositório em `Infrastructure/Repositories/`
5. Crie os DTOs em `Application/DTOs/`
6. Crie os casos de uso em `Application/UseCases/`
7. Crie o controller em `API/Controllers/`
8. Registre as dependências no `Program.cs`

### Criar nova migração

```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations add NomeDaMigracao --startup-project ../FinancialControl.API
dotnet ef database update --startup-project ../FinancialControl.API
```

## Boas Práticas Implementadas

- Validação de domínio nas entidades
- Encapsulamento de lógica de negócio
- Imutabilidade em Value Objects
- Tratamento centralizado de exceções
- Repository pattern para abstração de dados
- Unit of Work para transações
- Result pattern para tratamento de erros
- Autenticação e autorização com JWT
- Dependency Injection
- Logging estruturado

## Segurança

- Senhas hasheadas com BCrypt
- Autenticação JWT
- HTTPS habilitado
- Validação de entrada em todos os endpoints
- Proteção contra SQL Injection (EF Core)

## Licença

Este projeto está sob a licença MIT.
