# Brasileirão 2026

Solução do desafio em .NET 10 para importar a classificação via Selenium, persistir em PostgreSQL
e registrar partidas por uma Minimal API.

## Executar

Requisitos: Docker com Compose.

Copie o arquivo de exemplo e preencha as credenciais apenas no `.env`, que não é versionado:

```bash
cp .env.example .env
```

A única variável sensível é `POSTGRES_PASSWORD`. O projeto usa o usuário padrão `postgres` da
imagem oficial; banco, usuário, host e porta permanecem explícitos.

Inicie o PostgreSQL e a API:

```bash
docker compose up --build -d
```

Na primeira inicialização do volume, o Docker Compose executa automaticamente
`database/init.sql` e cria o schema no PostgreSQL.

A API estará em `http://localhost:8080`.

A interface Swagger estará disponível em `http://localhost:8080/swagger`.

A coleta inicial é deliberadamente sob demanda e usa um profile separado:

```bash
docker compose --profile collector run --rm collector
```

O coletor pode ser executado novamente: a restrição única de nome no banco e o upsert impedem
duplicatas. O profile inicia um container Selenium Chrome isolado, e o collector acessa o navegador
por `RemoteWebDriver`.

## Database-first

A persistência foi implementada com database-first: o arquivo `database/init.sql` foi executado
primeiro para criar o schema no PostgreSQL e, em seguida, o seguinte comando de scaffold foi
executado para gerar a entidade e o `DbContext`:

```powershell
dotnet ef dbcontext scaffold `
  "Host=localhost;Port=5433;Database=brasileirao;Username=postgres;Password=SUA_SENHA" `
  Npgsql.EntityFrameworkCore.PostgreSQL `
  --project src/Brasileirao.Infrastructure/Brasileirao.Infrastructure.csproj `
  --startup-project src/Brasileirao.Infrastructure/Brasileirao.Infrastructure.csproj `
  --context BrasileiraoDbContext `
  --context-dir Data `
  --output-dir ../Brasileirao.Domain/Entities `
  --namespace Brasileirao.Domain.Entities `
  --context-namespace Brasileirao.Infrastructure.Data `
  --no-onconfiguring `
  --table teams `
  --force
```

O comando gera:

- `Domain/Entities/Team.cs`;
- `Infrastructure/Data/BrasileiraoDbContext.cs`.

A conexão de scaffold usa o PostgreSQL exposto localmente na porta `5433`. Não são utilizadas
migrations.

Para limpar a base e executar uma nova coleta desde zero:

```bash
docker compose down -v
docker compose up --build -d
docker compose --profile collector run --rm collector
```

## API

- `POST /api/matches`
- `GET /api/standings`
- `GET /api/standings/libertadores`
- `GET /api/standings/sudamericana`
- `GET /api/standings/relegation`

Exemplo:

```bash
curl -X POST http://localhost:8080/api/matches \
  -H "Content-Type: application/json" \
  -d '{"homeTeamId":1,"awayTeamId":2,"homeTeamGoals":2,"awayTeamGoals":1}'
```

## Testes

```bash
dotnet test
```

Os testes cobrem vitória, empate, derrota, estatísticas, gols negativos, limite de 38 partidas,
partida contra o mesmo time, atualização dos dois participantes e todos os critérios de ordenação.

## Decisões técnicas

- **Clean Architecture pragmática:** `Domain` não depende de frameworks; `Application` orquestra
  casos de uso; `Infrastructure` implementa PostgreSQL/EF Core; API e Collector são adaptadores.
- **FluentValidation:** valida os identificadores e gols recebidos antes da execução das regras
  que dependem da consulta ao banco.
- **Result Pattern:** falhas esperadas não usam exceções e são traduzidas para HTTP 400/404.
- **Database-first:** o schema é criado por `database/init.sql`; entidade e `DbContext` são gerados
  pelo `dotnet ef dbcontext scaffold`. A aplicação não cria nem executa migrations.
- **Consistência:** os dois times são validados antes da alteração e gravados em uma única transação.
- **Idempotência da coleta:** nome é único no PostgreSQL e o repositório ignora times existentes.

## Estrutura

```text
src/
  Brasileirao.Domain/
    Common/
    Entities/
  Brasileirao.Application/
    Abstractions/
    DTOs/
    Mappings/
    Services/
    Validators/
  Brasileirao.Infrastructure/
    Data/
    Repositories/
  Brasileirao.Api/
    Extensions/
  Brasileirao.Collector/
    Abstractions/
    Configuration/
    Models/
    Parsers/
    Selenium/
    Services/
tests/Brasileirao.UnitTests/
database/init.sql
```
