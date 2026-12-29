import json, os, glob

def dedup(path, out):
    seen = set()
    kept = 0
    total = 0
    with open(path, encoding="utf-8") as f, open(out, "w", encoding="utf-8") as o:
        for line in f:
            line = line.strip()
            if not line:
                continue
            total += 1
            try:
                obj = json.loads(line)
            except Exception:
                continue
            rid = obj.get("row", {}).get("id") if isinstance(obj.get("row"), dict) else None
            key = rid if rid is not None else line
            if key in seen:
                continue
            seen.add(key)
            o.write(json.dumps(obj, ensure_ascii=False) + "\n")
            kept += 1
    print(f"{path}: total={total} unique={kept} dup={total-kept}")

def main():
    os.makedirs("datasets/processed", exist_ok=True)
    for p in sorted(glob.glob("datasets/raw/**/*.jsonl", recursive=True)):
        rel = os.path.relpath(p, "datasets/raw")
        out = os.path.join("datasets/processed", rel)
        os.makedirs(os.path.dirname(out), exist_ok=True)
        dedup(p, out)

if __name__ == "__main__":
    main()