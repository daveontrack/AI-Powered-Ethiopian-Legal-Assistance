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

## Folders
- `src/` — Next.js app.
- `ai-engine/` — Python RAG, retrieval, embeddings, generation, legal processing, languages.
- `datasets/` — raw and processed legal datasets, manifests.
- `models/` — model cache (gitignored).
- `scripts/` — dataset download, processing, indexing.

## Environment
Copy `.env.example` to `.env` and fill values. Keep secrets out of git.