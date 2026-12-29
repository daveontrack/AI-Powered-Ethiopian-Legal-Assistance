import json, os, time, urllib.request, urllib.parse

def _load_env():
    p=os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), ".env")
    if os.path.exists(p):
        for line in open(p,encoding="utf-8"):
            line=line.strip()
            if line and not line.startswith("#") and "=" in line:
                k,v=line.split("=",1)
                os.environ.setdefault(k.strip(), v.strip())
_load_env()

BASE = "https://datasets-server.huggingface.co/rows"
OUT = "datasets/raw"

import os
HF_TOKEN = os.getenv("HUGGINGFACE_TOKEN", "")
def fetch_json(url, retries=2):
    req = urllib.request.Request(url)
    if HF_TOKEN:
        req.add_header("Authorization", f"Bearer {HF_TOKEN}")
    for i in range(retries):
        try:
            with urllib.request.urlopen(req) as r:
                return json.load(r)
        except Exception as e:
            print("retry", i+1, e)
            time.sleep(2 * (i+1))
    raise

def download_config(dataset, config, split, outdir):
    os.makedirs(outdir, exist_ok=True)
    path = os.path.join(outdir, f"{config}_{split}.jsonl")
    # resume: count existing lines
    existing = 0
    if os.path.exists(path):
        with open(path, encoding="utf-8") as f:
            existing = sum(1 for _ in f)
    if existing > 0:
        print(f"resume {dataset}/{config}: {existing} existing")
    offset = existing
    page = 50
    rows_all = []
    # load existing rows to avoid duplicates? We'll append new only.
    while True:
        url = f"{BASE}?dataset={urllib.parse.quote(dataset, safe='')}&config={config}&split={split}&offset={offset}&length={page}"
        try:
            data = fetch_json(url)
        except Exception as e:
            print("ERR", dataset, config, e)
            break
        rows = data.get("rows", [])
        if not rows:
            break
        rows_all.extend(rows)
        offset += len(rows)
        total = data.get("num_rows_total") or 0
        print(f"{dataset}/{config}: {offset}/{total}")
        if total and offset >= total:
            break
        if len(rows) < page:
            break
        time.sleep(1)
    # append
    with open(path, "a", encoding="utf-8") as f:
        for r in rows_all:
            f.write(json.dumps(r, ensure_ascii=False) + "\n")
    print(f"added {len(rows_all)} -> {path}")
    return len(rows_all)

def main():
    d1 = os.getenv("LEGAL_LAWS_DATASET", "endomorphosis/ipfs_ethiopia_laws")
    d2 = os.getenv("LEGAL_IR_DATASET", "justicedao/ipfs_ethiopia_laws_ir")
    for dataset, folder in [(d1, "ipfs_ethiopia_laws"), (d2, "ipfs_ethiopia_laws_ir")]:
        splits_url = f"https://datasets-server.huggingface.co/splits?dataset={urllib.parse.quote(dataset, safe='')}"
        try:
            info = fetch_json(splits_url)
        except Exception as e:
            print("splits err", e)
            continue
        for s in info.get("splits", []):
            download_config(dataset, s["config"], s["split"], os.path.join(OUT, folder))

if __name__ == "__main__":
    main()