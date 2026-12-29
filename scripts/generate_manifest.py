import json, os, glob
manifest = {"datasets": {}, "github": [{"repo":"Abenezer-Baheru/Legal_AI_Assistant"},{"repo":"nahomWM/Ethiopian-Legal-Answer-RAG"},{"repo":"LawCodex/et"}]}
for p in sorted(glob.glob("datasets/processed/**/*.jsonl", recursive=True)):
    rel = os.path.relpath(p, "datasets/processed").replace("\\","/")
    parts = rel.split("/")
    folder = parts[0]
    config = parts[1].replace("_train.jsonl","")
    n = sum(1 for _ in open(p, encoding="utf-8"))
    raw = p.replace("processed","raw")
    rawn = sum(1 for _ in open(raw, encoding="utf-8")) if os.path.exists(raw) else 0
    manifest["datasets"][f"{folder}/{config}"] = {"rows": n, "raw_rows": rawn, "status": "partial" if n < rawn or config=="articles" else "completed"}
json.dump(manifest, open("datasets/manifests/download_manifest.json","w",encoding="utf-8"), indent=2)
print("manifest updated")
