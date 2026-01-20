@echo off
setlocal enabledelayedexpansion

echo ========================================
echo   Financial Control API - Setup
echo ========================================
echo.

REM ============================================
REM [1/7] Verificando .NET SDK
REM ============================================
echo [1/7] Verificando dotnet...
dotnet --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ERRO: .NET SDK nao encontrado. Instale o .NET 9.0 SDK.
    echo Download: https://dotnet.microsoft.com/download/dotnet/9.0
    pause
    exit /b 1
)
dotnet --version
echo.

REM ============================================
REM [2/7] Verificando Docker
REM ============================================
echo [2/7] Verificando Docker...
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo AVISO: Docker nao encontrado.
    echo Voce precisara ter o PostgreSQL instalado localmente.
    echo.
    set DOCKER_AVAILABLE=0
) else (
    docker --version
    set DOCKER_AVAILABLE=1
)
echo.

REM ============================================
REM [3/7] Configurando PostgreSQL
REM ============================================
echo [3/7] Configurando PostgreSQL...

if !DOCKER_AVAILABLE!==1 (
    REM Verificar se container ja existe
    docker ps -a | findstr postgres-financialcontrol >nul 2>&1
    if %errorlevel% equ 0 (
        echo Container PostgreSQL encontrado.

        REM Verificar se esta rodando
        docker ps | findstr postgres-financialcontrol >nul 2>&1
        if %errorlevel% neq 0 (
            echo Iniciando container PostgreSQL...
            docker start postgres-financialcontrol
        ) else (
            echo Container PostgreSQL ja esta rodando.
        )
    ) else (
        echo Container PostgreSQL nao encontrado.
        echo.
        set /p CREATE_CONTAINER="Deseja criar o container PostgreSQL agora? (S/N): "
        if /i "!CREATE_CONTAINER!"=="S" (
            echo.
            echo Criando container PostgreSQL...
            docker run --name postgres-financialcontrol ^
                -e POSTGRES_USER=postgres ^
                -e POSTGRES_PASSWORD=postgres ^
                -e POSTGRES_DB=FinancialControlDB_Dev ^
                -p 5432:5432 ^
                -d postgres:16

            if %errorlevel% neq 0 (
                echo ERRO: Falha ao criar container PostgreSQL.
                pause
                exit /b 1
            )

            echo Aguardando PostgreSQL inicializar (10 segundos)...
            timeout /t 10 /nobreak >nul
        ) else (
            echo.
            echo AVISO: PostgreSQL nao configurado.
            echo Por favor, configure manualmente antes de continuar.
            pause
            exit /b 1
        )
    )

    REM Testar conexao PostgreSQL
    echo Testando conexao com PostgreSQL...
    docker exec postgres-financialcontrol psql -U postgres -c "SELECT version();" >nul 2>&1
    if %errorlevel% neq 0 (
        echo ERRO: Nao foi possivel conectar ao PostgreSQL.
        echo Verifique se o container esta rodando corretamente.
        pause
        exit /b 1
    )
    echo PostgreSQL conectado com sucesso!
) else (
    echo AVISO: Certifique-se de que o PostgreSQL esta rodando.
    echo Connection String esperada em appsettings.Development.json:
    echo   Host=localhost;Database=FinancialControlDB_Dev;Username=postgres;Password=postgres
)
echo.

REM ============================================
REM [4/7] Restaurando pacotes
REM ============================================
echo [4/7] Restaurando pacotes...
dotnet restore
if %errorlevel% neq 0 (
    echo ERRO: Falha ao restaurar pacotes.
    pause
    exit /b 1
)
echo.

REM ============================================
REM [5/7] Compilando solucao
REM ============================================
echo [5/7] Compilando solucao...
dotnet build --no-restore
if %errorlevel% neq 0 (
    echo ERRO: Falha ao compilar.
    pause
    exit /b 1
)
echo.

REM ============================================
REM [6/7] Configurando dotnet-ef
REM ============================================
echo [6/7] Configurando dotnet-ef...

REM Verificar versao do dotnet-ef
dotnet ef --version >nul 2>&1
if %errorlevel% neq 0 (
    echo dotnet-ef nao encontrado. Instalando versao 9.x...
    dotnet tool install --global dotnet-ef --version 9.0.*
) else (
    echo Atualizando dotnet-ef para versao 9.x...
    dotnet tool update --global dotnet-ef --version 9.0.* >nul 2>&1
)

REM Verificar instalacao
dotnet ef --version
if %errorlevel% neq 0 (
    echo ERRO: Falha ao instalar/atualizar dotnet-ef.
    pause
    exit /b 1
)
echo.

REM ============================================
REM [7/7] Criando e Aplicando Migrations
REM ============================================
echo [7/7] Criando e aplicando migrations...

cd src\FinancialControl.Infrastructure

REM Criar migration se nao existir
echo Criando migration InitialCreate...
dotnet ef migrations add InitialCreate --startup-project ..\FinancialControl.API >nul 2>&1
if %errorlevel% neq 0 (
    echo INFO: Migration InitialCreate ja existe ou houve erro (ignorando).
) else (
    echo Migration InitialCreate criada com sucesso!
)
echo.

REM Gerar script SQL
echo Gerando script SQL das migrations...
dotnet ef migrations script --startup-project ..\FinancialControl.API --idempotent --output migration.sql
if %errorlevel% neq 0 (
    echo ERRO: Falha ao gerar script SQL.
    cd ..\..
    pause
    exit /b 1
)
echo Script SQL gerado: src\FinancialControl.Infrastructure\migration.sql
echo.

REM Aplicar migrations
if !DOCKER_AVAILABLE!==1 (
    echo Aplicando migrations via Docker...
    docker exec -i postgres-financialcontrol psql -U postgres -d FinancialControlDB_Dev < migration.sql
    if %errorlevel% neq 0 (
        echo ERRO: Falha ao aplicar migrations.
        echo.
        echo Tente aplicar manualmente:
        echo   docker exec -i postgres-financialcontrol psql -U postgres -d FinancialControlDB_Dev ^< src\FinancialControl.Infrastructure\migration.sql
        cd ..\..
        pause
        exit /b 1
    )
    echo Migrations aplicadas com sucesso!
    echo.

    REM Verificar tabelas criadas
    echo Verificando tabelas criadas...
    docker exec postgres-financialcontrol psql -U postgres -d FinancialControlDB_Dev -c "\dt"
) else (
    echo.
    echo Script SQL gerado em: src\FinancialControl.Infrastructure\migration.sql
    echo.
    echo Por favor, aplique manualmente no PostgreSQL:
    echo   psql -U postgres -d FinancialControlDB_Dev -f src\FinancialControl.Infrastructure\migration.sql
    echo.
)

cd ..\..
echo.

REM ============================================
REM Sucesso!
REM ============================================
echo ========================================
echo   Setup concluido com sucesso!
echo ========================================
echo.
echo Proximos passos:
echo.
echo 1. Executar a API:
echo    cd src\FinancialControl.API
echo    dotnet run
echo.
echo 2. Acessar o Swagger:
echo    https://localhost:5001/swagger
echo.
echo 3. Testar endpoints:
echo    POST /api/auth/register - Registrar usuario
echo    POST /api/auth/login    - Fazer login
echo    GET  /api/users/{id}    - Buscar usuario (requer token)
echo.
if !DOCKER_AVAILABLE!==1 (
    echo Container PostgreSQL: postgres-financialcontrol
    echo   docker ps         - Ver status
    echo   docker stop/start - Parar/Iniciar
    echo.
)
pause
