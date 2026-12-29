# Backend Phase 01 — Implementation Report

Project: AI-Powered Ethiopian Legal Assistance
Phase: Backend Phase 01 — ASP.NET Core 10 Foundation
Date: 2026-12-29

## 1. Files and projects created

All backend files are new and live under `backend/`. No existing backend existed before.

| Project | Path | Purpose |
| --- | --- | --- |
| Solution | `backend/EthiopianLegal.sln` | solution file |
| Domain | `backend/src/EthiopianLegal.Domain` | entities, domain rules |
| Application | `backend/src/EthiopianLegal.Application` | abstractions, common models, DI hook |
| Infrastructure | `backend/src/EthiopianLegal.Infrastructure` | PostgreSQL, EF Core, logging, health |
| API | `backend/src/EthiopianLegal.API` | controllers, middleware, start-up wiring |
| Unit tests | `backend/tests/EthiopianLegal.UnitTests` | options, connection string, audit, pagination |
| Integration tests | `backend/tests/EthiopianLegal.IntegrationTests` | real host tests |

Build and tooling files:

- `backend/Directory.Build.props` — nullable, warnings as errors, XML docs.
- `backend/Directory.Packages.props` — central package management.
- `backend/dotnet-tools.json` — pinned `dotnet-ef` 10.0.16.
- `backend/Dockerfile`, `backend/.dockerignore`, `backend/compose.yaml`.
- `backend/.env.example`, `backend/README.md`.

Source files (new):

- Domain: `Common/Entity.cs`, `Common/DomainException.cs`, `Entities/AuditEntry.cs`,
  `Enums/.gitkeep`, `ValueObjects/.gitkeep`.
- Application: `Interfaces/IClock.cs`, `Interfaces/ICurrentUser.cs`,
  `Common/Exceptions/ValidationException.cs`, `Common/Models/PageRequest.cs`,
  `Common/Models/PagedResult.cs`, `DependencyInjection.cs`.
- Infrastructure: `Configuration/DatabaseConnection.cs`, `DatabaseOptions.cs`,
  `DatabaseOptionsValidator.cs`; `Logging/StructuredLogging.cs`;
  `Persistence/LegalAssistanceDbContext.cs`, `DatabaseHealthCheck.cs`,
  `DatabaseMigrationExtensions.cs`, `DesignTimeDbContextFactory.cs`,
  `Configurations/AuditEntryConfiguration.cs`,
  `Interceptors/AuditableEntityInterceptor.cs`,
  `Migrations/20261229122709_InitialFoundation.cs` (+ designer, snapshot);
  `Security/AnonymousCurrentUser.cs`, `Time/SystemClock.cs`, `DependencyInjection.cs`.
- API: `Program.cs`; `Configuration/ApiRoutes.cs`, `FrontendOptions.cs`,
  `FrontendOptionsValidator.cs`, `RateLimitingOptions.cs`,
  `RateLimitingOptionsValidator.cs`; `Controllers/SystemController.cs`,
  `Controllers/SystemInfoResponse.cs`; `ExceptionHandling/GlobalExceptionHandler.cs`;
  `Extensions/ServiceCollectionExtensions.cs`; `Middleware/CorrelationIdMiddleware.cs`,
  `Middleware/SecurityHeadersMiddleware.cs`; `appsettings.json`,
  `appsettings.Development.json`, `Properties/launchSettings.json`.

Tests (new):

- Unit: `Configuration/DatabaseConnectionTests.cs`, `Configuration/OptionsValidatorTests.cs`,
  `Common/PageRequestTests.cs`, `Persistence/AuditableEntityInterceptorTests.cs`,
  `Persistence/DatabaseHealthCheckTests.cs`.
- Integration: `ApiHostTests.cs`, `ExceptionHandlingTests.cs`, `ConfigurationTests.cs`,
  `ValidationTests.cs`, `TestSupport/ThrowingStartupFilter.cs`,
  `TestSupport/ValidationProbeController.cs`.

Modified existing files (documentation and repo settings only):

- `README.md` — added a Backend section.
- `.gitignore` — ignores backend build output and logs.
- `.env.example` — added the local backend URL as a comment only.

## 2. Architecture explanation

Modular monolith with Clean Architecture layers and one-way dependencies.

```text
EthiopianLegal.API  ──▶  EthiopianLegal.Infrastructure  ──▶  EthiopianLegal.Application  ──▶  EthiopianLegal.Domain
        │                                                                                        ▲
        └────────────────────────────────────────────────────────────────────────────────────────┘
```

- Domain has no package or project references.
- Application depends on Domain only.
- Infrastructure depends on Application and Domain.
- API is the entry point and references Application and Infrastructure.
- Controllers depend on Application interfaces (`IClock`) and framework services only.
- No circular references. `EthiopianLegal.API` is referenced only by the integration test project.

Business modules are not implemented. `SystemController` is the single foundation
controller and proves routing, DI and JSON conventions. Health endpoints are minimal
endpoints mapped in `Program.cs`.

## 3. Dependency and package versions

All versions are verified on NuGet and pinned in `backend/Directory.Packages.props`.

Runtime / build:

| Package | Version | Used by |
| --- | --- | --- |
| Microsoft.AspNetCore.OpenApi | 10.0.16 | API |
| Swashbuckle.AspNetCore.SwaggerUI | 10.3.1 | API |
| Microsoft.EntityFrameworkCore | 10.0.16 | Infrastructure |
| Microsoft.EntityFrameworkCore.Relational | 10.0.16 | Infrastructure |
| Microsoft.EntityFrameworkCore.Design | 10.0.16 | Infrastructure (design time) |
| Npgsql.EntityFrameworkCore.PostgreSQL | 10.0.4 | Infrastructure |
| Microsoft.Extensions.Configuration.Abstractions / Binder | 10.0.16 | Application, Infrastructure |
| Microsoft.Extensions.Configuration.EnvironmentVariables / FileExtensions / Json | 10.0.16 | Infrastructure |
| Microsoft.Extensions.DependencyInjection.Abstractions | 10.0.16 | Application, Infrastructure |
| Microsoft.Extensions.Diagnostics.HealthChecks | 10.0.16 | Infrastructure |
| Microsoft.Extensions.Hosting.Abstractions | 10.0.16 | Infrastructure |
| Microsoft.Extensions.Logging.Abstractions | 10.0.16 | Infrastructure |
| Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.16 | Application, Infrastructure |
| Serilog.AspNetCore | 10.0.0 | Infrastructure |
| Serilog.Sinks.Console | 6.1.2 | Infrastructure |
| Serilog.Sinks.File | 7.0.0 | Infrastructure (required by Serilog.AspNetCore 10) |
| Serilog.Enrichers.Environment | 3.0.1 | Infrastructure |

Tests:

| Package | Version | Used by |
| --- | --- | --- |
| xunit.v3 | 3.2.2 | both test projects |
| xunit.runner.visualstudio | 3.1.5 | both test projects |
| Microsoft.NET.Test.Sdk | 18.13.0 | both test projects |
| Microsoft.EntityFrameworkCore.InMemory | 10.0.16 | UnitTests |
| Microsoft.AspNetCore.Mvc.Testing | 10.0.16 | IntegrationTests |

Compatibility check: EF Core 10.0.16 is the current 10.x patch; Npgsql provider 10.0.4
targets EF Core 10; all `Microsoft.Extensions.*` and `Microsoft.AspNetCore.*` packages
are on the same 10.0.16 patch. `dotnet restore` resolved the graph with no downgrade or
conflict warnings.

## 4. Project reference diagram

```text
EthiopianLegal.Domain
  ▲
  │
EthiopianLegal.Application
  ▲
  │
EthiopianLegal.Infrastructure
  ▲
  │
EthiopianLegal.API

EthiopianLegal.UnitTests        ──▶ Application, Infrastructure
EthiopianLegal.IntegrationTests ──▶ API
```

Verified with `grep ProjectReference` on every `.csproj`.

## 5. PostgreSQL configuration

- Provider: Npgsql through `UseNpgsql(NpgsqlDataSource, ...)`.
- One pooled `NpgsqlDataSource` is registered as a singleton and shared by the context.
- `LegalAssistanceDbContext` uses default schema `platform`; the first migration creates
  `platform.audit_entries` with indexes and the history table
  `platform.__ef_migrations_history`.
- `AuditableEntityInterceptor` sets `CreatedAt` and `UpdatedAt` on save.
- Readiness health check `DatabaseHealthCheck` opens one connection with a 5-second
  timeout; a dead database returns 503 in about 4 seconds.
- Connection string comes from configuration only. Precedence:
  `ConnectionStrings:DefaultConnection` then `Database:ConnectionString`.
  `postgres://` URLs are converted to Npgsql connection strings.
- No credentials are hardcoded in code. `appsettings.Development.json` contains only the
  local placeholder (`postgres`/`postgres`) for a developer database; `.env.example`
  uses `CHANGE_ME`.
- Migrations are not applied automatically unless
  `Database__ApplyMigrationsOnStartup=true` (development only).
- No production data and no business schema were created. The migration SQL was
  generated and reviewed offline; no database server was available in this environment,
  so `database update` was not executed.

## 6. Environment variables

Defined in `backend/.env.example`:

- `ASPNETCORE_ENVIRONMENT`
- `ASPNETCORE_URLS`
- `ConnectionStrings__DefaultConnection`
- `Frontend__AllowedOrigins` (one value) or `Frontend__AllowedOrigins__N` (indexed list)

Optional: `Database__ApplyMigrationsOnStartup`, `Database__CommandTimeoutSeconds`,
`Database__MaxRetryCount`, `RateLimiting__PermitLimit`, `RateLimiting__WindowSeconds`,
`Serilog__*`.

PowerShell and Bash examples are in `backend/README.md`. `.env` is git-ignored.

## 7. API endpoints created

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/v1/system/info` | API name, version, environment, UTC server time |
| GET | `/health/live` | liveness, always 200 when the process runs |
| GET | `/health/ready` | readiness, includes the PostgreSQL check |
| GET | `/openapi/v1.json` | OpenAPI document |
| GET | `/swagger/index.html` | Swagger UI (development) |

Conventions: `/api/v1` base, camelCase JSON, UTC timestamps, GUID identifiers,
ProblemDetails errors with `requestId`, 422 for model validation, `X-Request-Id`
response header.

## 8. Security foundations

- CORS: explicit origins from `Frontend:AllowedOrigins`; `*` is rejected at startup;
  empty list fails startup. No `AllowAnyOrigin` in code.
- HTTPS: HSTS and HTTPS redirection outside Development; never disabled in production.
- Errors: stack traces, exception types and internals never leave the process; 500
  responses contain only a generic message and `requestId`.
- Secrets: configuration only; not logged, not returned by any endpoint.
- Client-supplied identity is not trusted; `ICurrentUser` is a placeholder and anonymous.
- Security headers on every response: `X-Content-Type-Options`, `X-Frame-Options`,
  `Referrer-Policy`, `Permissions-Policy`, `Cross-Origin-Opener-Policy`,
  `Content-Security-Policy` (API responses only, not Swagger UI).
- Global rate limit (120 requests per 60 seconds per client IP) returns 429 with
  ProblemDetails.
- No authentication, JWT or authorization shortcuts were added (Phase 03).

## 9. Test results

Command: `dotnet test` in `backend/`, run on 2026-12-29.

- `EthiopianLegal.UnitTests`: 19 passed, 0 failed, 0 skipped.
- `EthiopianLegal.IntegrationTests`: 16 passed, 0 failed, 0 skipped.
- Total: 35 passed, 0 failed, 0 skipped.

Coverage against the phase requirements:

| Requirement | Test |
| --- | --- |
| API startup | `ApiHostTests.Api_StartsAndServesLiveness` |
| Health endpoints | `ApiHostTests.Readiness_ReturnsJsonStatus`, `ApiHostTests.Api_StartsAndServesLiveness` |
| OpenAPI in development | `ApiHostTests.OpenApi_IsAvailableInDevelopment`, `SwaggerUi_IsServed` |
| Global exception handling | `ExceptionHandlingTests` (500, 422, 400; no leaks) |
| Dependency injection | `ConfigurationTests.Container_RegistersInfrastructureServices` |
| Database configuration validation | `ConfigurationTests.InvalidDatabaseOptions_StopStartup`, `MissingFrontendOrigins_StopStartup`, `DatabaseConnectionTests`, `OptionsValidatorTests`, `DatabaseHealthCheckTests` |
| Standard API response behaviour | `SystemInfo_ReturnsCamelCaseJsonAndUtcTime`, `Response_CarriesSecurityHeadersAndRequestId`, `Api_AllowsConfiguredFrontendOrigin`, `UnknownRoute_ReturnsProblemDetails`, `ValidationTests.InvalidBody_Returns422ProblemDetails` |

Tests use no personal or production data and do not need PostgreSQL. The 422 test
controller is registered only inside the test host through an application part and is
not part of the production API.

## 10. Build results

Commands run in `backend/` on 2026-12-29:

- `dotnet restore EthiopianLegal.sln` — succeeded.
- `dotnet build EthiopianLegal.sln` — succeeded, 0 warnings, 0 errors.
- `dotnet build` also runs `TreatWarningsAsErrors=true`.
- `dotnet tool restore` — restored `dotnet-ef` 10.0.16.
- `dotnet tool run dotnet-ef migrations add InitialFoundation ...` — succeeded; the
  generated SQL was reviewed via `migrations script --idempotent`.

## 11. Commands used to run the backend

```bash
cd backend
dotnet run --project src/EthiopianLegal.API --launch-profile http
```

Live check on `http://localhost:5080` with `curl`:

| Check | Result |
| --- | --- |
| `/health/live` | 200 `{"status":"healthy"}` |
| `/api/v1/system/info` | 200 with camelCase JSON and `+00:00` timestamp |
| `/health/ready` | 503 (no PostgreSQL here) in 4.41 s, JSON body |
| `/openapi/v1.json` | 200 |
| `/swagger/index.html` | 200 |
| `/api/v1/nope` | 404 `application/problem+json` with security headers and `X-Request-Id` |
| CORS preflight from `http://localhost:3000` | 204 with `Access-Control-Allow-Origin` |

## 12. Known issues and limitations

- PostgreSQL is not installed on this machine and Docker is unavailable. Therefore
  `dotnet ef database update` was not run, the `Dockerfile` was not built, and
  `compose.yaml` was not started.
- Docker Compose currently uses PostgreSQL 18; any PostgreSQL 16 or newer works.
- No authentication, authorization, business modules, file storage or AI integration.
- `Enums/` and `ValueObjects/` are placeholders (`.gitkeep`) until Phase 02.
- Rate limiting is per client IP and in-process; a multi-instance deployment will need
  shared state.
- Health readiness wait is up to 5 seconds when PostgreSQL is unreachable (by design).
- `README.md`, `.gitignore` and `.env.example` at the repository root were edited for
  backend documentation and ignore rules.

## 13. Confirmation that the frontend was not modified

The Next.js frontend under `src/` and all frontend configuration files
(`package.json`, `next.config.ts`, `tsconfig.json`, `vitest.config.ts`,
`playwright.config.ts`, `src/**`) were not changed. `git status` shows changes only in
`backend/`, `docs/BACKEND_PHASE_01_REPORT.md`, `README.md`, `.gitignore` and
`.env.example`. `datasets/manifests/checkpoint.json` was already modified before this
phase and was left untouched.

## 14. Confirmation that no real personal or legal data was introduced

No real personal, case or legal data was added. Tests use synthetic values only. The
only persisted foundation table is an empty audit trail (`platform.audit_entries`),
which stores no private data by itself.

## Addendum — Supabase Auth and database (added after the report review)

Supabase Auth is now wired into the API and the frontend.

Backend (`EthiopianLegal.API`):

- `Authentication/AuthenticationExtensions.cs` — JWT bearer validation against the
  Supabase OpenID Connect metadata, 401/403 ProblemDetails, policies (`Authenticated`,
  `Lawyer`, `Admin`), `ICurrentUser` from the token.
- `Authentication/SupabaseClaimsTransformation.cs` — reads `app_metadata.role` (never
  `user_metadata`).
- `Authentication/HttpContextCurrentUser.cs`, `Configuration/SupabaseOptions.cs`,
  `Configuration/SupabaseOptionsValidator.cs`, `Controllers/AuthController.cs`
  (`GET /api/v1/auth/me`), `Controllers/AuthUserResponse.cs`.
- Packages: `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.16;
  `Microsoft.Bcl.Cryptography` pinned to 10.0.16 (fixes NU1903 advisory
  GHSA-jhxf-6qff-p2jg).
- Configuration: `Supabase__Url`, `Supabase__Audience`, `Supabase__RequireHttpsMetadata`.

Frontend:

- `src/lib/supabase/client.ts` — public browser client from
  `NEXT_PUBLIC_SUPABASE_URL` and `NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY`.
- `src/features/auth/supabase-user.ts` — maps Supabase users and roles.
- `src/features/auth/auth-context.tsx` — uses Supabase Auth when
  `NEXT_PUBLIC_USE_MOCKS=false`; mock mode stays the default.
- `src/app/[locale]/(auth)/auth/sign-in/page.tsx` — shows server error messages and
  adapts the description to the mode.
- Package: `@supabase/supabase-js` 2.121.0.

Database:

- Migration `20261229122709_InitialFoundation` was applied to the Supabase project
  through the IPv4 pooler `aws-1-ap-south-1.pooler.supabase.com:5432` (the direct
  `db.<project>.supabase.co` host is IPv6-only and unreachable from the build machine).
  `platform.audit_entries` and `platform.__ef_migrations_history` now exist.

Verification after the addendum:

- `dotnet build` — succeeded, 0 warnings.
- `dotnet test` — 19 unit + 25 integration passed.
- `npx tsc --noEmit` — passed.
- `npm test` — 22 passed (5 files).
- `npx eslint src` — 0 errors; one pre-existing warning (`react-hooks/incompatible-library`
  in `case-form.tsx`).

Auth UI follow-up:

- Registration pages show "check your email" and do not redirect when Supabase
  requires email confirmation.
- Forgot password calls `supabase.auth.resetPasswordForEmail` (redirect to the
  localized reset page); reset password calls `supabase.auth.updateUser`.
- Demo mode keeps the old behaviour and wording.

Known limits: sign-in and sign-up were not exercised against a real Supabase user
(email confirmation is enabled in the project; a synthetic unconfirmed test user exists),
and the confirmation link landing page still depends on the Supabase Site URL setting.
