# AI-Powered Ethiopian Legal Assistance

Next.js frontend for Ethiopian legal assistance (Lawyer, Public, Administration modules).

## Run
```bash
npm install
npm run dev
```

## Checks
```bash
npm run typecheck
npm run lint
npm test
npm run build
```

## Backend
ASP.NET Core 10 Web API in `backend/` (modular monolith, Clean Architecture, PostgreSQL).
See `backend/README.md` for setup, migrations and configuration.

```bash
cd backend
cp .env.example .env
# start PostgreSQL, then:
dotnet run --project src/EthiopianLegal.API
```

The API listens on http://localhost:5080. Endpoints are under `/api/v1`.
Swagger UI: http://localhost:5080/swagger. Health: `/health/live`, `/health/ready`.
Phase 01 report: `docs/BACKEND_PHASE_01_REPORT.md`.

## Authentication
Supabase Auth issues the tokens. The API validates them and enforces roles
(`public`, `lawyer`, `admin`). The frontend uses `@supabase/supabase-js` when
`NEXT_PUBLIC_USE_MOCKS=false`; mock mode stays the default.

Set these values in `.env` (not committed):

```text
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY=
Supabase__Url=
ConnectionStrings__DefaultConnection=
```

See `backend/README.md` for role setup and database connection options.

## Folders
- `backend/` — ASP.NET Core Web API (the backend).
- `src/` — Next.js app.
- `ai-engine/` — Python RAG, retrieval, embeddings, generation, legal processing, languages.
- `datasets/` — raw and processed legal datasets, manifests.
- `models/` — model cache (gitignored).
- `scripts/` — dataset download, processing, indexing.

## Environment
Copy `.env.example` to `.env` and fill values. Keep secrets out of git.