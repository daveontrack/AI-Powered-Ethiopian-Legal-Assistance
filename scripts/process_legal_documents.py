"""Build unified legal chunks from processed datasets for RAG."""
import json, os, re

OUT = "datasets/processed/legal_chunks.jsonl"

def clean(text):
    if not text:
        return ""
    text = re.sub(r"\s+", " ", str(text)).strip()
    return text

def chunks_from_corpus(path):
    with open(path, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                obj = json.loads(line)
            except Exception:
                continue
            row = obj.get("row", obj)
            body = clean(row.get("body") or row.get("text") or "")
            if not body:
                continue
            yield {
                "id": f"corpus:{row.get('law_id','')}:{row.get('article_number','')}:{row.get('source_id','')}",
                "text": body,
                "title": row.get("instrument_title") or row.get("article_title") or row.get("title") or "",
                "article_number": row.get("article_number"),
                "article_title": row.get("article_title"),
                "jurisdiction": row.get("jurisdiction"),
                "language": row.get("language"),
                "law_status": row.get("law_status"),
                "source": "justicedao/corpus",
                "source_url": row.get("source_url"),
                "license": row.get("license"),
            }

def chunks_from_laws(path):
    with open(path, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                obj = json.loads(line)
            except Exception:
                continue
            row = obj.get("row", obj)
            text = clean(row.get("text") or row.get("body") or "")
            if not text:
                continue
            yield {
                "id": f"laws:{row.get('id') or row.get('identifier') or ''}",
                "text": text,
                "title": row.get("title") or "",
                "article_number": None,
                "jurisdiction": row.get("jurisdiction"),
                "language": row.get("language"),
                "law_status": row.get("law_status"),
                "date": row.get("date") or row.get("date_issued"),
                "source": "endomorphosis/laws",
                "source_url": row.get("source_url"),
                "license": row.get("license"),
            }

def main():
    os.makedirs("datasets/processed", exist_ok=True)
    seen = set()
    n = 0
    sources = [
        ("datasets/processed/ipfs_ethiopia_laws_ir/corpus_train.jsonl", chunks_from_corpus),
        ("datasets/processed/ipfs_ethiopia_laws/laws_train.jsonl", chunks_from_laws),
    ]
    with open(OUT, "w", encoding="utf-8") as o:
        for path, fn in sources:
            if not os.path.exists(path):
                print("missing", path)
                continue
            count = 0
            for ch in fn(path):
                key = ch["id"]
                if key in seen:
                    continue
                seen.add(key)
                o.write(json.dumps(ch, ensure_ascii=False) + "\n")
                count += 1
                n += 1
            print(f"{path}: {count} chunks")
    print(f"total chunks: {n}")

if __name__ == "__main__":
    main()