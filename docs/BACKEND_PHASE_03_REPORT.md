# Backend Phase 03 — Implementation Report

Project: AI-Powered Ethiopian Legal Assistance
Phase: Backend Phase 03 — Identity, authentication and authorization
Date: 2026-12-29

## 1. Scope

Phase 01 and the Supabase addendum already validate Supabase access tokens, read roles
from `app_metadata.role` and expose `GET /api/v1/auth/me` from token claims only.
Phase 03 completes the identity layer:

- The validated Supabase identity now links to the platform profile in
  `legal.user_profiles`. The profile is created on the first authenticated call.
- The stored role follows `app_metadata.role` from the token.
- Account status (active, suspended, deactivated) is owned by the platform, not the token.
  A suspended or deactivated account gets 403 on every business endpoint.
- New policy `SuperAdmin`; `Lawyer` now also admits `admin` and `super_admin`, matching the
  frontend route guards.
- `GET /api/v1/auth/me` returns the stored profile; new `PUT /api/v1/auth/me` lets a user
  update the display name and phone number.
- Profile creation, role sync and profile updates write rows to `platform.audit_entries`.

Out of scope: admin user-management endpoints, role editing (still done in the Supabase
dashboard), case, document, lawyer verification and other business modules, frontend
changes and commits.

## 2. Design

Identity has two parts:

1. **Who the caller is** comes from the validated Supabase token: user id (`sub`), email,
   display name (`name` claim or `user_metadata.full_name` / `name`) and role
   (`app_metadata.role`, never `user_metadata`). `ICurrentUser` now exposes these.
2. **What the platform allows** comes from the stored profile:
   - role: kept in sync with the token role on each authenticated call;
   - status: active, suspended or deactivated, set only by the platform;
   - display name and phone number.

Request flow on `/api/v1`:

```text
UseAuthentication -> Supabase JWT validation + claims transformation (role claim)
UserProvisioningMiddleware -> load profile, create if missing, sync role, check status
UseAuthorization -> policy check (Authenticated / Lawyer / Admin / SuperAdmin)
Controller
```

- Suspended or deactivated accounts get `403` with ProblemDetails
  (`code`: `account_suspended` or `account_deactivated`, `accountStatus`).
- A blocked user may still call `GET /api/v1/auth/me` to read the status. All other
  `/api/v1` calls are stopped.
- Health endpoints, OpenAPI and Swagger are outside `/api/v1` and are not affected.

Clean Architecture layers:

- Application: `UserAccountService` (use cases), `IUserProfileRepository`,
  `IAuditWriter`, extended `ICurrentUser`. No EF Core, no ASP.NET Core.
- Infrastructure: `UserProfileRepository` (EF Core), `AuditWriter` (writes
  `AuditEntry`), DI registration.
- API: provisioning middleware, updated controller, response and request models,
  policies.

## 3. API changes

| Method | Route | Auth | Result |
| --- | --- | --- | --- |
| GET | `/api/v1/auth/me` | any token | 200 profile: `id`, `email`, `displayName`, `phoneNumber`, `role`, `status`, `expiresAtUtc`; 401 without a valid token |
| PUT | `/api/v1/auth/me` | any token | 200 updated profile; 400 when a value breaks a rule (for example a blank name); 401 without a token |

`role` and `status` are snake_case strings: `public`, `lawyer_pending`, `lawyer`, `admin`,
`super_admin`; `active`, `suspended`, `deactivated`.

Policies:

| Policy | Roles |
| --- | --- |
| `Authenticated` | any authenticated user with an active account (status check is in the middleware) |
| `Lawyer` | `lawyer`, `admin`, `super_admin` |
| `Admin` | `admin`, `super_admin` |
| `SuperAdmin` | `super_admin` |

## 4. Files

Application:

- `Identity/UserAccountService.cs` (new)
- `Interfaces/IUserProfileRepository.cs`, `Interfaces/IAuditWriter.cs` (new)
- `Interfaces/ICurrentUser.cs` (extended with `Email`, `DisplayName`, `Role`)
- `DependencyInjection.cs` (registers `UserAccountService`)

Infrastructure:

- `Persistence/Repositories/UserProfileRepository.cs` (new)
- `Auditing/AuditWriter.cs` (new)
- `DependencyInjection.cs` (registers repository and audit writer)

API:

- `Middleware/UserProvisioningMiddleware.cs` (new)
- `Controllers/UpdateOwnProfileRequest.cs` (new)
- `Controllers/AuthController.cs`, `Controllers/AuthUserResponse.cs`
- `Authentication/HttpContextCurrentUser.cs`, `Authentication/AuthorizationPolicies.cs`,
  `Authentication/AuthenticationExtensions.cs`
- `Program.cs` (middleware registered after authentication)

Tests:

- Unit: `tests/EthiopianLegal.UnitTests/Identity/UserAccountServiceTests.cs` (new)
- Integration: `tests/EthiopianLegal.IntegrationTests/IdentityTests.cs` (new) with
  `TestSupport/TestAuthHandler.cs`, `TestSupport/IdentityApiFactory.cs`,
  `TestSupport/ProtectedProbeController.cs` (test host only)
- `tests/EthiopianLegal.IntegrationTests/EthiopianLegal.IntegrationTests.csproj` adds the
  already pinned `Microsoft.EntityFrameworkCore.InMemory` package for the test host.

Asset checks:

- `LegalAssistanceDbContext` source is unchanged in this phase.
- No new migration. The Phase 02 `legal.user_profiles` table already has every column
  this phase needs, so the database schema did not change.
- `InitialFoundation`, `CoreDomainModel`, `platform.audit_entries`,
  `AuditableEntityInterceptor`, `DesignTimeDbContextFactory`, health endpoints:
  untouched.
- Domain project: unchanged and still has no EF Core reference.

## 5. Security notes

- Roles come only from `app_metadata.role`. `user_metadata` is ignored for role decisions.
  An unknown role string falls back to `public`.
- Account status never comes from the token. A suspended user keeps a valid token but is
  still blocked.
- The profile id is always the token `sub`; the API never reads an identity from a request
  body or query string.
- Audit rows contain ids and the role value only, no tokens, passwords or secrets.
- The test authentication scheme exists only in the integration test project and is not
  part of the production API.

## 6. Tests

Before Phase 03: 106 tests — 81 unit, 25 integration.

After Phase 03:

- `EthiopianLegal.UnitTests`: 90 passed (81 existing + 9 new).
- `EthiopianLegal.IntegrationTests`: 36 passed (25 existing + 11 new).
- Total: 126 passed, 0 failed, 0 skipped.

New coverage:

| Area | Test |
| --- | --- |
| Profile provisioning | `UserAccountServiceTests` — create with token role, email normalisation, display-name fallback, unknown role, missing id, missing email |
| Role sync | `UserAccountServiceTests`, `IdentityTests.Me_TokenRoleChange_UpdatesStoredRole` |
| Profile update | `UserAccountServiceTests`, `IdentityTests.UpdateMe_*` (update, validation 400) |
| Audit | provisioning, role sync and profile update rows |
| Status enforcement | `IdentityTests.SuspendedUser_*` — can read own status, blocked elsewhere with `account_suspended` |
| Policies | `IdentityTests.Policies_EnforceRoleHierarchy` (public, lawyer, admin, super_admin) |
| Test host | in-memory database, test auth scheme with Supabase-shaped claims, test-only protected probe endpoint |

Integration tests use the real middleware pipeline, claims transformation and policies.
They replace only the database (in-memory) and the token source (test auth handler).

## 7. Build and checks

Run in `backend/` on 2026-12-29:

- `dotnet build EthiopianLegal.sln` — succeeded, 0 warnings, 0 errors.
- `dotnet test EthiopianLegal.sln` — 90 unit + 36 integration passed.
- Frontend: no change. Not built or tested in this phase.

## 8. Known limits and not verified

- Real Supabase sign-in was not exercised end to end. The project still requires email
  confirmation, and no confirmed test user or service-role key was available. The token
  validation path was verified earlier only with missing and malformed tokens.
- No live call with a real Supabase token was made to `PUT /api/v1/auth/me` or to the
  suspension block. Those paths are covered by the integration tests with the test host.
- Every authenticated `/api/v1` request reads the profile from PostgreSQL. A cache can be
  added later if needed.
- If PostgreSQL is unavailable, authenticated `/api/v1` requests fail with 500 before the
  controller runs. `/health/ready` reports the database state.
- Admin role changes are still made in Supabase `app_metadata`; the backend copies the
  role to the profile on the next authenticated call. An admin user-management module
  belongs to a later phase.
- Email address changes, account deletion and profile photos are not included.
- No commit was made and nothing was pushed. `datasets/manifests/checkpoint.json` was
  already modified before this work and was left untouched.
