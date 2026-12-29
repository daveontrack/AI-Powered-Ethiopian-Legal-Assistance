import os, json
# load env
p = ".env"
if os.path.exists(p):
    for line in open(p, encoding="utf-8"):
        line=line.strip()
        if line and not line.startswith("#") and "=" in line:
            k,v=line.split("=",1)
            os.environ.setdefault(k.strip(), v.strip())
os.environ["HF_TOKEN"] = os.getenv("HUGGINGFACE_TOKEN","")
from datasets import load_dataset

jobs = [
    ("endomorphosis/ipfs_ethiopia_laws", "laws", "ipfs_ethiopia_laws", "laws_train.jsonl"),
    ("justicedao/ipfs_ethiopia_laws_ir", "bm25_documents", "ipfs_ethiopia_laws_ir", "bm25_documents_train.jsonl"),
    ("justicedao/ipfs_ethiopia_laws_ir", "corpus", "ipfs_ethiopia_laws_ir", "corpus_train.jsonl"),
]

for repo, config, folder, fname in jobs:
    outdir = os.path.join("datasets/raw", folder)
    os.makedirs(outdir, exist_ok=True)
    outpath = os.path.join(outdir, fname)
    if os.path.exists(outpath) and os.path.getsize(outpath) > 0:
        print(f"skip existing {outpath}")
        continue
    print(f"downloading {repo}/{config} ...")
    try:
        ds = load_dataset(repo, config, split="train")
    except Exception as e:
        print(f"  failed {repo}/{config}: {e}")
        continue
    with open(outpath, "w", encoding="utf-8") as f:
        for row in ds:
            f.write(json.dumps({"row": row}, ensure_ascii=False, default=str) + "\n")
    print(f"  saved {len(ds)} -> {outpath}")
