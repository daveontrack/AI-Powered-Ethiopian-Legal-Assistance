# Backend Phase 04 — Implementation Report

Project: AI-Powered Ethiopian Legal Assistance
Phase: Backend Phase 04 — Lawyer profiles and licence verification
Date: 2026-12-29

## 1. Scope

Phase 04 builds on the Phase 02 domain (`LawyerLicenceApplication`, `UserProfile`) and
the Phase 03 identity layer. It adds the lawyer licence workflow:

- A signed-in user submits a licence application; the profile becomes `lawyer_pending`.
- The applicant can read the current licence status and the latest application.
- Administrators list, read, approve, reject or ask for more information.
- Approval promotes the applicant profile to `lawyer`; rejection returns a pending
  applicant to `public`.
- Submissions, resubmissions, approvals, rejections and information requests write audit
  rows to `platform.audit_entries`.

Out of scope: file upload and storage (multipart licence documents), lawyer directory,
revoking an approved lawyer, case module, frontend changes and commits.

## 2. Endpoints

Lawyer (`/api/v1/lawyers`, policy `Authenticated`):

| Method | Route | Result |
| --- | --- | --- |
| POST | `/licence-application` | 201 with the application in `submitted` status; 400 for a rule break (for example an expired licence); 409 when an application is already in progress or rejected; 422 for invalid body |
| GET | `/licence-status` | 200 `{ status, application }`; `status` is `not_submitted` with `application: null` when there is none |

Admin (`/api/v1/admin/licence-applications`, policy `Admin`):

| Method | Route | Result |
| --- | --- | --- |
| GET | `/?status=&page=&pageSize=` | 200 paged list, newest first; `status` accepts `submitted`, `under_review`, `additional_info_requested`, `approved`, `rejected` or the PascalCase names; paging uses the existing `PageRequest` rules; unknown status returns 422 |
| GET | `/{id}` | 200 or 404 |
| POST | `/{id}/approve` | 200 approved application; 400 when the application is not submitted or under review |
| POST | `/{id}/reject` body `{ "reason": "..." }` | 200 rejected application with the reason in `reviewNotes`; 422 when the reason is missing |
| POST | `/{id}/request-info` body `{ "note": "..." }` | 200 application in `additional_info_requested` with the note |

## 3. Workflow

```text
submit -> submitted -> under_review -> approved
                    |               |-> rejected
                    |               |-> additional_info_requested -> resubmit -> submitted
```

- `POST /lawyers/licence-application` creates the draft and submits it in one step.
- While `submitted`, `under_review` or `approved`, a new submission returns 409.
- When status is `additional_info_requested`, the same endpoint updates the details and
  resubmits the same application; the review note is cleared.
- A `rejected` application cannot be resubmitted (409). A future admin action can reopen
  the case.
- Admin actions accept `submitted` directly: the service moves the application to
  `under_review` and applies the decision in one transaction.

## 4. Role lifecycle change

Phase 03 copied the token role into the profile on every call. That would undo a licence
approval, because the Supabase token still says `public` or `lawyer_pending` without a
service-role call to Supabase. The sync rule is now:

| Token role | Current profile role | Resulting profile role |
| --- | --- | --- |
| `admin`, `super_admin` | any | token role |
| `public`, `lawyer_pending`, `lawyer` | `admin`, `super_admin` | token role (demotion) |
| `lawyer` | any non-admin | `lawyer` |
| `public`, `lawyer_pending` | `lawyer` | `lawyer` (approval is kept) |
| `public` | `lawyer_pending` | `lawyer_pending` (pending is kept) |
| `lawyer` | `lawyer_pending` | `lawyer` |
| `public` | `public` | `public` |

So administrative roles are owned by Supabase `app_metadata`, and the lawyer lifecycle
is owned by the platform. Revoking an approved lawyer is not part of this phase.

## 5. Files

Application:

- `Lawyers/LawyerLicenceService.cs`, `SubmitLicenceApplicationInput` (new)
- `Interfaces/ILawyerLicenceRepository.cs` (new)
- `Common/Exceptions/NotFoundException.cs`, `ConflictException.cs` (new)
- `Identity/UserAccountService.cs` (role sync rule)
- `DependencyInjection.cs` (registers `LawyerLicenceService`)

Domain:

- `Entities/LawyerLicenceApplication.cs` — added `UpdateDetails` for resubmission while
  draft or `additional_info_requested`

Infrastructure:

- `Persistence/Repositories/LawyerLicenceRepository.cs` (new; translates PostgreSQL
  unique violation on the licence number to 409)
- `DependencyInjection.cs` (registers the repository)

API:

- `Controllers/LawyersController.cs` (new)
- `Controllers/AdminLicenceApplicationsController.cs` (new)
- `Controllers/LawyerLicenceApplicationResponse.cs`, `Controllers/LawyerRequestModels.cs` (new)
- `ExceptionHandling/GlobalExceptionHandler.cs` — maps `NotFoundException` to 404 and
  `ConflictException` to 409

Tests:

- Unit: `tests/EthiopianLegal.UnitTests/Lawyers/LawyerLicenceServiceTests.cs` (new),
  `Identity/UserAccountServiceTests.cs` (role lifecycle cases added)
- Integration: `tests/EthiopianLegal.IntegrationTests/LawyerLicenceTests.cs` (new; uses the
  existing `IdentityApiFactory` test host with in-memory database and test auth scheme)

Asset checks:

- No migration. `legal.lawyer_licence_applications` already has all needed columns.
  `dotnet ef migrations has-pending-model-changes` reports no changes.
- `LegalAssistanceDbContext` source, migrations, `platform.audit_entries`,
  `AuditableEntityInterceptor`, `DesignTimeDbContextFactory`, health endpoints:
  untouched.
- Domain stays free of EF Core and ASP.NET Core references.
- Frontend untouched.

## 6. Tests

Before Phase 04: 126 tests — 90 unit, 36 integration.

After Phase 04:

- `EthiopianLegal.UnitTests`: 111 passed (90 existing + 21 new cases).
- `EthiopianLegal.IntegrationTests`: 48 passed (36 existing + 12 new).
- Total: 159 passed, 0 failed, 0 skipped.

New coverage:

| Area | Test |
| --- | --- |
| Submission | new application, pending role, profile email default, expired licence, conflict while in progress or rejected |
| Resubmission | details updated after an information request, note cleared, status back to submitted |
| Admin review | approve promotes applicant, reject returns applicant to public, request-info, approve after reject fails, missing application is 404 |
| Listing | status filter, paging normalisation |
| Role lifecycle | 8 theory cases for token and platform role combinations |
| HTTP behaviour | 201/400/401/403/404/409/422 on the real pipeline with the test host |

## 7. Build and checks

Run in `backend/` on 2026-12-29:

- `dotnet build EthiopianLegal.sln` — succeeded, 0 warnings, 0 errors.
- `dotnet test EthiopianLegal.sln` — 111 unit + 48 integration passed.
- Frontend not built or tested; no change.

## 8. Known limits and not verified

- The frontend API specification lists `POST /lawyers/licence-application` as multipart.
  This phase accepts JSON metadata only. Licence file upload needs the storage module.
- Integration tests run on the in-memory provider. The PostgreSQL unique-violation
  translation for duplicate licence numbers was not exercised against PostgreSQL.
- No live call with a real Supabase token was made. The full flow was verified with the
  test host (test auth scheme plus in-memory database on the real middleware and
  controllers).
- Rejected applicants cannot reapply until an admin reopens the case; that action is not
  in this phase.
- Revoking an approved lawyer is not in this phase (no admin action yet).
- Every admin request authorises with the `Admin` policy; an admin also passes the
  `Lawyer` policy as designed in Phase 03.
- No commit was made and nothing was pushed. `datasets/manifests/checkpoint.json` was
  already modified before this work and was left untouched.
