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

Inicie primeiro o PostgreSQL:

```bash
docker compose up -d postgres
```

Execute manualmente o arquivo `database/init.sql` no banco `brasileirao`, usando o usuário
`postgres` e a porta local `5433`. O Docker Compose não executa esse script automaticamente.

Depois, inicie a aplicação:

```bash
docker compose up --build
```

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

O arquivo `database/init.sql` cria o esquema no PostgreSQL. Com o banco saudável e o `dotnet-ef`
instalado, substitua `SUA_SENHA` pela senha do PostgreSQL e execute:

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
docker compose up -d postgres
# Execute novamente o arquivo database/init.sql.
docker compose up --build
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
- **Entidades anêmicas:** as entidades que representam o banco permanecem no projeto `Domain`,
  sem comportamentos. As regras de negócio e alterações de estatísticas ficam nos services.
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
