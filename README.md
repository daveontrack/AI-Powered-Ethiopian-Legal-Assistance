<p align="center">
  <img src="https://readme-typing-svg.demolab.com?font=Fira+Code&weight=600&size=28&pause=1000&color=2F80ED&center=true&vCenter=true&width=760&lines=AI-Powered+Ethiopian+Legal+Assistance;Modern+Legal+Tech+for+Lawyers+and+Public;Next.js+%2B+ASP.NET+Core+%2B+Supabase" alt="Typing SVG" />
</p>

<p align="center">
  <a href="https://nextjs.org"><img src="https://img.shields.io/badge/Next.js-16-black?logo=next.js" alt="Next.js" /></a>
  <a href="https://dotnet.microsoft.com"><img src="https://img.shields.io/badge/ASP.NET_Core-10-512BD4?logo=dotnet" alt="ASP.NET Core" /></a>
  <a href="https://www.postgresql.org"><img src="https://img.shields.io/badge/PostgreSQL-16-336791?logo=postgresql&logoColor=white" alt="PostgreSQL" /></a>
  <a href="https://supabase.com"><img src="https://img.shields.io/badge/Supabase-Auth_%26_DB-3ECF8E?logo=supabase&logoColor=white" alt="Supabase" /></a>
  <a href="https://www.typescriptlang.org"><img src="https://img.shields.io/badge/TypeScript-Strict-3178C6?logo=typescript&logoColor=white" alt="TypeScript" /></a>
</p>

<p align="center">
  <b>A full-stack legal assistance platform for Ethiopian law.</b><br/>
  Built for lawyers, citizens, and administrators with real backend integration.
</p>

---

## ✨ Highlights

- ⚖️ Case, document, and evidence management
- 📚 Ethiopian legal library and source tracking
- 🔍 Legal research and saved references
- ✍️ AI-assisted drafting with version history
- 📅 Appointments and availability scheduling
- ✅ Tasks, contacts, and notifications
- 🛡️ Role-based access with Supabase Auth
- 🗄️ PostgreSQL with EF Core migrations

---

## 🏗️ Architecture

```mermaid
flowchart LR
    U[User] --> F[Next.js Frontend]
    F -->|REST /api/v1| A[ASP.NET Core API]
    A --> D[(PostgreSQL / Supabase)]
    F --> S[Supabase Auth]
    A --> S
    A --> L[Legal Library]
    A --> E[AI Engine]
```

---

## 🚀 Quick Start

### Frontend

```bash
npm install
npm run dev
```

Open `http://localhost:3000`.

### Backend

```bash
cd backend
dotnet run --project src/EthiopianLegal.API
```

The API runs on `http://localhost:5080`.  
Swagger UI: `http://localhost:5080/swagger`  
Health: `http://localhost:5080/health/live`

---

## 🔐 Environment

Copy `.env.example` to `.env` and fill the values. Keep secrets out of git.

```text
NEXT_PUBLIC_API_BASE_URL=http://localhost:5080
NEXT_PUBLIC_USE_MOCKS=false
NEXT_PUBLIC_SUPABASE_URL=
NEXT_PUBLIC_SUPABASE_PUBLISHABLE_KEY=
Supabase__Url=
ConnectionStrings__DefaultConnection=
```

See `backend/README.md` for database and role setup.

---

## ✅ Checks

```bash
npm run typecheck
npm run lint
npm test
npm run build
```

Backend checks:

```bash
cd backend
dotnet build
dotnet test tests/EthiopianLegal.UnitTests
dotnet test tests/EthiopianLegal.IntegrationTests
```

---

## 📁 Folders

| Folder | Purpose |
|---|---|
| `backend/` | ASP.NET Core Web API (Clean Architecture) |
| `src/` | Next.js application |
| `ai-engine/` | Python RAG, retrieval, embeddings, generation |
| `datasets/` | Legal datasets and manifests |
| `models/` | Model cache (gitignored) |
| `scripts/` | Dataset download, processing, indexing |

---

## 🗄️ Database

- Schema: `legal`
- Migration history: `platform.__ef_migrations_history`
- All 4 migrations are applied
- 34 tables cover all modules

---

## 📸 Screenshots

Add screenshots to `public/screenshots/` and reference them here.

---

## 🤝 Contributing

1. Create a feature branch.
2. Keep changes focused.
3. Run checks before opening a pull request.
4. Do not commit secrets or `.env` files.

---

<p align="center">
  <img src="https://readme-typing-svg.demolab.com?font=Fira+Code&size=16&pause=1000&color=888888&center=true&vCenter=true&width=500&lines=Built+with+care+for+Ethiopian+legal+work" alt="Footer typing" />
</p>
