# Ethiopian Legal Assistance — Backend (Phase 01)

ASP.NET Core 10 Web API foundation for the AI-Powered Ethiopian Legal Assistance
platform. It is a modular monolith built with Clean Architecture. This phase contains
the foundation only; business modules arrive in later phases.

## Required SDK

- .NET SDK 10.0.405 or newer .NET 10 SDK (`dotnet --list-sdks`)
- PostgreSQL 16 or newer (local or Docker) for database work
- Docker only if you use `compose.yaml`

## Architecture

```text
backend/
  EthiopianLegal.sln
  Directory.Build.props            shared compiler settings
  Directory.Packages.props         every package version in one file
  .env.example                     configuration template
  compose.yaml                     PostgreSQL + API
  Dockerfile
  dotnet-tools.json                pinned dotnet-ef 10.0.16
  src/
    EthiopianLegal.Domain/         Entities/ Enums/ ValueObjects/ Common/
    EthiopianLegal.Application/    Common/ Interfaces/ DependencyInjection.cs
    EthiopianLegal.Infrastructure/ Persistence/ Configuration/ Logging/ DependencyInjection.cs
    EthiopianLegal.API/            Controllers/ Middleware/ Extensions/ Configuration/ Program.cs
  tests/
    EthiopianLegal.UnitTests/          domain, options, persistence helpers
    EthiopianLegal.IntegrationTests/   real host through WebApplicationFactory
```

References point inward only:

```text
EthiopianLegal.API  ->  EthiopianLegal.Infrastructure  ->  EthiopianLegal.Application  ->  EthiopianLegal.Domain
        |                                                                                        ^
        +---------------------------------------------------------------------------------------+
```

- **Domain**: entities, enums, value objects, domain rules. Depends on nothing.
- **Application**: use cases, interfaces (`IClock`, `ICurrentUser`), pagination and
  error contracts. Depends on Domain.
- **Infrastructure**: EF Core, Npgsql, migrations, health checks, Serilog. Depends on
  Application and Domain.
- **API**: controllers, middleware, configuration, DI wiring. Entry point.
- **API must never be referenced by other layers.**

## Restore, build, test

```bash
cd backend
dotnet restore
dotnet build
dotnet test
```

Restore the pinned EF tool once:

```bash
dotnet tool restore
```

## Run

Option A, .NET only (PostgreSQL must already be running):

PowerShell:

```powershell
cd backend
$env:ASPNETCORE_ENVIRONMENT = "Development"
$env:ASPNETCORE_URLS = "http://localhost:5080"
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=ethiopian_legal;Username=postgres;Password=postgres"
$env:Frontend__AllowedOrigins = "http://localhost:3000"
dotnet run --project src/EthiopianLegal.API
```

Bash:

```bash
cd backend
export ASPNETCORE_ENVIRONMENT=Development
export ASPNETCORE_URLS=http://localhost:5080
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=ethiopian_legal;Username=postgres;Password=postgres"
export Frontend__AllowedOrigins="http://localhost:3000"
dotnet run --project src/EthiopianLegal.API
```

Option B, Docker Compose (database and API):

```bash
cd backend
cp .env.example .env      # change the password
docker compose up --build
```

The API starts even when PostgreSQL is not reachable. Readiness reports the problem.

## URLs

| Purpose | URL |
| --- | --- |
| API base | `http://localhost:5080` |
| Versioned endpoints | `http://localhost:5080/api/v1/...` |
| System info | `http://localhost:5080/api/v1/system/info` |
| Swagger UI | `http://localhost:5080/swagger` |
| OpenAPI document | `http://localhost:5080/openapi/v1.json` |
| Liveness | `http://localhost:5080/health/live` |
| Readiness | `http://localhost:5080/health/ready` |

## Environment configuration

Every setting can come from `appsettings.json`, `appsettings.{Environment}.json`,
user secrets or environment variables. Environment variables use `__` for nesting.

| Variable | Default | Meaning |
| --- | --- | --- |
| `ASPNETCORE_ENVIRONMENT` | `Production` | host environment |
| `ASPNETCORE_URLS` | profile value | listen addresses |
| `ConnectionStrings__DefaultConnection` | — | PostgreSQL connection string (required) |
| `Frontend__AllowedOrigins` | — | one origin, or comma-separated origins |
| `Frontend__AllowedOrigins__0` | — | origin by index (use for several) |
| `Database__ApplyMigrationsOnStartup` | `false` | run migrations at startup |
| `Database__CommandTimeoutSeconds` | `30` | command timeout |
| `Database__MaxRetryCount` | `5` | transient failure retries |
| `RateLimiting__PermitLimit` | `120` | requests per client per window |
| `RateLimiting__WindowSeconds` | `60` | window length |
| `Serilog__*` | see appsettings | log levels and sinks |

Invalid values stop the application at startup with a clear message. The API never
uses a CORS wildcard. At least one explicit frontend origin is required.

Keep secrets out of git: use user secrets (`dotnet user-secrets`) or environment
variables. Do not put real credentials in `.env.example` or `appsettings`.

## PostgreSQL and migrations

Connection string precedence:

1. `ConnectionStrings:DefaultConnection` (`ConnectionStrings__DefaultConnection`)
2. `Database:ConnectionString`

PostgreSQL URL form is also accepted, for example
`postgres://user:pass@host:5432/db?sslmode=require`; it is converted to an Npgsql
connection string.

Phase 01 schema is deliberately small: one `platform` schema with
`platform.audit_entries` (the audit trail used by the Administration module) and the EF
history table `platform.__ef_migrations_history`. The business schema belongs to Phase 02.

Create a migration (Infrastructure is both project and startup project because it
contains `DesignTimeDbContextFactory`):

```bash
dotnet tool run dotnet-ef migrations add <Name> \
  --project src/EthiopianLegal.Infrastructure \
  --startup-project src/EthiopianLegal.Infrastructure \
  --output-dir Persistence/Migrations
```

Apply migrations:

```bash
dotnet tool run dotnet-ef database update \
  --project src/EthiopianLegal.Infrastructure \
  --startup-project src/EthiopianLegal.Infrastructure
```

In development you may set `Database__ApplyMigrationsOnStartup=true`. Never rely on
that in production; run `database update` as a deployment step.

## API conventions

- All business endpoints live under `/api/v1`.
- JSON is camelCase with camelCase enum names; UTC `DateTimeOffset` values.
- Identifiers are GUIDs (`Guid`).
- Errors are RFC 9457 ProblemDetails with `application/problem+json` and a `requestId`.
- Validation failures return 422 with an `errors` object keyed by field name.
- List endpoints use `PageRequest` / `PagedResult<T>` (`page`, `pageSize`, `items`,
  `totalCount`).
- Every response carries `X-Request-Id`; the same value is logged.
- Controllers use `[ApiController]`, route constants from `ApiRoutes.Base`, and
  `[ProducesResponseType]`.

The frontend integration spec (`docs/API_INTEGRATION_SPEC.md`) maps to this API by
setting `NEXT_PUBLIC_API_BASE_URL=http://localhost:5080/api/v1` and using paths such as
`/auth/sign-in`. Those endpoints do not exist yet.

## Security foundations

- HTTPS redirection and HSTS outside Development; the API does not disable TLS.
- Explicit CORS origins only; wildcard rejected at startup.
- Stack traces never leave the process; 500 responses carry a request id only.
- Secrets come from configuration and never appear in responses or logs.
- Client input is validated with DataAnnotations; user identity will come from tokens
  in Phase 03, never from request bodies.
- Global rate limit returns 429 with ProblemDetails.

## Tests

```bash
dotnet test                                  # all tests
dotnet test tests/EthiopianLegal.UnitTests
dotnet test tests/EthiopianLegal.IntegrationTests
```

Integration tests start the real API with `WebApplicationFactory`. They use no real
personal data and need no PostgreSQL; readiness is checked without assuming a database
is present.

## Add a module (later phases)

1. Add entities to `Domain/Entities` (plus `Enums`, `ValueObjects` when needed).
2. Add use cases and interfaces to `Application`; register them in
   `Application/DependencyInjection.cs`.
3. Add a module DbContext with its own schema under `Infrastructure/Persistence`;
   register it in `Infrastructure/DependencyInjection.cs` with a health check.
4. Add controllers under `API/Controllers` with routes from `ApiRoutes.Base`.
5. Add tests to both test projects.

## Known limitations (Phase 01)

- No authentication or authorization, no JWT issuance, no user endpoints.
- No business modules: lawyer cases, public chatbot, administration, documents.
- No file storage, OCR or AI integration.
- No CI pipeline and no production deployment manifests.
- The Docker image and Compose file were written but not run in this environment
  (Docker is not installed here).
