import json, os, glob

def validate(path):
    n = 0
    bad = 0
    ids = set()
    dup = 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                obj = json.loads(line)
                n += 1
                rid = obj.get("row", {}).get("id") if isinstance(obj.get("row"), dict) else None
                if rid is not None:
                    if rid in ids:
                        dup += 1
                    ids.add(rid)
            except Exception:
                bad += 1
    return n, bad, dup

def main():
    for p in sorted(glob.glob("datasets/raw/**/*.jsonl", recursive=True)):
        n, bad, dup = validate(p)
        print(f"{p}: rows={n} bad={bad} dup={dup}")

if __name__ == "__main__":
    main()