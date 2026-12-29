# Backend Phase 05 — Legal Library and Legal Source Management

Date: 2026-12-29.

## Scope

Phase 05 adds the legal library: official federal and Oromia sources, source
versions, articles, verification, publication, withdrawal, repeal and research
indexing. It follows the Phase 01 foundation, Phase 02 domain model, Phase 03
identity and Phase 04 lawyer licence verification. The Next.js frontend was not
changed.

## Database

New migration `20261229212009_LegalLibrary` (incremental; does not change
`InitialFoundation` or `CoreDomainModel`). It adds three tables to the `legal`
schema:

- `legal.legal_sources` — source metadata, jurisdiction, type, reference number,
  issuing body, language, publication/effective dates, status, index status,
  verification and publication audit fields, and foreign keys to
  `legal.user_profiles` for verifier and publisher (`ON DELETE SET NULL`).
- `legal.legal_source_versions` — version number, change note, effective date,
  foreign key to `legal.legal_sources` (`ON DELETE CASCADE`).
- `legal.legal_articles` — article number, heading, text, sequence, foreign key to
  `legal.legal_source_versions` (`ON DELETE CASCADE`).

Unique indexes:

- `(Jurisdiction, SourceType, ReferenceNumber)` on `legal_sources`.
- `(SourceId, VersionNumber)` on `legal_source_versions`.
- `(VersionId, Sequence)` and `(VersionId, ArticleNumber)` on `legal_articles`.

The migration was generated, its SQL was inspected, and it was applied to the
Supabase database. `dotnet ef migrations has-pending-model-changes` reports none.
The `platform.audit_entries` table and both earlier migrations are unchanged.

## Domain

Enums:

- `LegalSourceType`: constitution, proclamation, regulation, directive,
  guideline, other.
- `LegalSourceStatus`: draft, in_review, verified, published, withdrawn,
  repealed.
- `LegalIndexStatus`: not_indexed, pending, indexed, failed.

Entities:

- `LegalSource` owns `LegalSourceVersion` items. It validates metadata, enforces
  edit rules (draft or withdrawn only), requires at least one version with
  articles before review, and controls transitions: submit for review, verify,
  publish, withdraw, repeal, mark indexed, mark index failed.
- `LegalSourceVersion` owns `LegalArticle` items and validates article numbers,
  headings, text and sequence uniqueness.
- `LegalArticle` stores the article text.

## Application

`LegalLibraryService` uses `ICurrentUser`, `ILegalLibraryRepository`,
`IAuditWriter` and `IClock`. It provides:

- Administration: create source, update metadata, add version, submit for review,
  verify, publish, withdraw, repeal, index, list, get.
- Public read: list published sources, get one published source, search articles
  of published and indexed sources.

Audit actions recorded:

`library.source-created`, `library.source-updated`,
`library.source-version-added`, `library.source-submitted`,
`library.source-verified`, `library.source-published`,
`library.source-withdrawn`, `library.source-repealed`,
`library.source-indexed`, `library.source-index-failed`.

## API

All routes use `/api/v1`.

Administration, policy `Admin`:

- `POST /api/v1/admin/library/sources`
- `GET /api/v1/admin/library/sources`
- `GET /api/v1/admin/library/sources/{id}`
- `PUT /api/v1/admin/library/sources/{id}`
- `POST /api/v1/admin/library/sources/{id}/versions`
- `POST /api/v1/admin/library/sources/{id}/submit-review`
- `POST /api/v1/admin/library/sources/{id}/verify`
- `POST /api/v1/admin/library/sources/{id}/publish`
- `POST /api/v1/admin/library/sources/{id}/withdraw`
- `POST /api/v1/admin/library/sources/{id}/repeal`
- `POST /api/v1/admin/library/sources/{id}/index`
- `GET /api/v1/admin/library/sources/{id}/indexing-status`

Public read, anonymous:

- `GET /api/v1/library/sources`
- `GET /api/v1/library/sources/{id}`
- `GET /api/v1/library/search`

The admin list accepts snake_case or PascalCase values for `status`,
`jurisdiction` and `type`. Invalid values return HTTP 422. Only published
sources are visible through the public routes; unpublished sources return 404.

## Tests

Added:

- `LegalSourceTests` (unit, domain): 12 tests.
- `LegalLibraryServiceTests` (unit, application): 13 tests.
- `LegalLibraryTests` (integration): 13 tests.
- `LibraryModelConfigurationTests` (unit, persistence): 6 tests.

Full test run after Phase 05: 149 unit tests and 60 integration tests, all
passing. Build: 0 warnings, 0 errors.

## Verification

- Supabase database contains `legal.legal_sources`, `legal.legal_source_versions`
  and `legal.legal_articles`.
- Migration history contains `20261229122709_InitialFoundation`,
  `20261229193806_CoreDomainModel` and `20261229212009_LegalLibrary`.
- `platform.audit_entries` is unchanged.
- No pending model changes.

## Known limits

- Source files are not uploaded in this phase; metadata and article text are
  submitted as JSON.
- Research indexing is a metadata state and PostgreSQL text search over
  published and indexed articles. It does not use a separate search engine or
  vector index.
- Repeal is final; a repealed source cannot be published again.
- No commit was made for this phase; the changes are in the working tree.
