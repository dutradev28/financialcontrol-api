# Comandos Úteis

## Entity Framework Core Migrations

### Instalar ferramentas globais do EF Core (primeira vez)
```bash
dotnet tool install --global dotnet-ef
```

### Criar primeira migration
```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../FinancialControl.API
```

### Aplicar migrations ao banco de dados
```bash
cd src/FinancialControl.Infrastructure
dotnet ef database update --startup-project ../FinancialControl.API
```

### Criar nova migration
```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations add NomeDaMigracao --startup-project ../FinancialControl.API
```

### Remover última migration (se ainda não aplicada)
```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations remove --startup-project ../FinancialControl.API
```

### Ver script SQL de uma migration
```bash
cd src/FinancialControl.Infrastructure
dotnet ef migrations script --startup-project ../FinancialControl.API
```

### Reverter para migration específica
```bash
cd src/FinancialControl.Infrastructure
dotnet ef database update NomeDaMigracao --startup-project ../FinancialControl.API
```

## Build e Run

### Compilar toda a solution
```bash
dotnet build
```

### Compilar em Release
```bash
dotnet build --configuration Release
```

### Executar a API
```bash
cd src/FinancialControl.API
dotnet run
```

### Executar em modo watch (recarrega automaticamente)
```bash
cd src/FinancialControl.API
dotnet watch run
```

## Testes

### Executar todos os testes
```bash
dotnet test
```

### Executar testes com cobertura
```bash
dotnet test /p:CollectCoverage=true
```

## NuGet

### Restaurar pacotes
```bash
dotnet restore
```

### Limpar e restaurar
```bash
dotnet clean
dotnet restore
```

### Atualizar pacotes (cuidado com breaking changes)
```bash
dotnet list package --outdated
```

## Docker

### Subir PostgreSQL via Docker (Recomendado)
```bash
docker run --name postgres-financialcontrol -e POSTGRES_PASSWORD=postgres -p 5432:5432 -d postgres:16
```

### Verificar se o PostgreSQL está rodando
```bash
docker ps
docker logs postgres-financialcontrol
```

### Conectar ao PostgreSQL via docker
```bash
docker exec -it postgres-financialcontrol psql -U postgres
```

### Parar e iniciar o container
```bash
docker stop postgres-financialcontrol
docker start postgres-financialcontrol
```

### Connection String para Docker PostgreSQL
```
Host=localhost;Database=FinancialControlDB;Username=postgres;Password=postgres
```

## Git

### Criar commit inicial
```bash
git add .
git commit -m "feat: initial commit with DDD and Clean Architecture structure"
```

## Comandos de Desenvolvimento Rápido

### Setup completo do projeto (primeira vez)
```bash
# 1. Restaurar pacotes
dotnet restore

# 2. Instalar ferramentas do EF Core
dotnet tool install --global dotnet-ef

# 3. Criar e aplicar migrations
cd src/FinancialControl.Infrastructure
dotnet ef migrations add InitialCreate --startup-project ../FinancialControl.API
dotnet ef database update --startup-project ../FinancialControl.API

# 4. Voltar para raiz e executar
cd ../..
cd src/FinancialControl.API
dotnet run
```

### Rebuild completo
```bash
dotnet clean
dotnet restore
dotnet build
```

## URLs da Aplicação

Após executar `dotnet run`:
- **HTTP**: http://localhost:5000
- **HTTPS**: https://localhost:5001
- **Swagger**: https://localhost:5001/swagger

## Testar API com curl

### Registrar usuário
```bash
curl -X POST https://localhost:5001/api/auth/register ^
  -H "Content-Type: application/json" ^
  -d "{\"name\":\"João Silva\",\"email\":\"joao@email.com\",\"password\":\"senha123\"}" ^
  -k
```

### Login
```bash
curl -X POST https://localhost:5001/api/auth/login ^
  -H "Content-Type: application/json" ^
  -d "{\"email\":\"joao@email.com\",\"password\":\"senha123\"}" ^
  -k
```

### Buscar usuário (substitua {token} e {id})
```bash
curl -X GET https://localhost:5001/api/users/{id} ^
  -H "Authorization: Bearer {token}" ^
  -k
```

## Verificar versões instaladas

```bash
dotnet --version
dotnet ef --version
```
