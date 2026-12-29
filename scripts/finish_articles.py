import os, json
p = ".env"
if os.path.exists(p):
    for line in open(p, encoding="utf-8"):
        line=line.strip()
        if line and not line.startswith("#") and "=" in line:
            k,v=line.split("=",1)
            os.environ.setdefault(k.strip(), v.strip())
os.environ["HF_TOKEN"] = os.getenv("HUGGINGFACE_TOKEN","")
from datasets import load_dataset
ds = load_dataset("endomorphosis/ipfs_ethiopia_laws", "articles", split="train")
print("total", len(ds))
out = "datasets/processed/ipfs_ethiopia_laws/articles_full.jsonl"
os.makedirs(os.path.dirname(out), exist_ok=True)
with open(out, "w", encoding="utf-8") as f:
    for row in ds:
        f.write(json.dumps({"row": row}, ensure_ascii=False, default=str) + "\n")
print("saved", len(ds))
