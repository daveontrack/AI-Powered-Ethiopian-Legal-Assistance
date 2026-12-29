import json, os, time, urllib.request, urllib.parse, urllib.error

BASE = "https://datasets-server.huggingface.co/rows"
SPLITS_URL = "https://datasets-server.huggingface.co/splits"
OUT = "datasets/raw"
CKPT = "datasets/manifests/checkpoint.json"
MANIFEST = "datasets/manifests/download_manifest.json"

def _load_env():
    p = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), ".env")
    if os.path.exists(p):
        for line in open(p, encoding="utf-8"):
            line = line.strip()
            if line and not line.startswith("#") and "=" in line:
                k, v = line.split("=", 1)
                os.environ.setdefault(k.strip(), v.strip())
_load_env()

HF_TOKEN = os.getenv("HUGGINGFACE_TOKEN", "")

def _request(url):
    req = urllib.request.Request(url)
    if HF_TOKEN:
        req.add_header("Authorization", f"Bearer {HF_TOKEN}")
    return req

def fetch_json(url, retries=6):
    delay = 2
    for i in range(retries):
        try:
            with urllib.request.urlopen(_request(url)) as r:
                return json.load(r)
        except urllib.error.HTTPError as e:
            if e.code == 429:
                ra = e.headers.get("Retry-After")
                wait = int(ra) if ra and ra.isdigit() else delay
                print(f"  429 rate limited; waiting {wait}s")
                time.sleep(wait)
                delay = min(delay * 2, 60)
            else:
                print(f"  HTTP {e.code}: {e.reason}")
                time.sleep(delay)
                delay = min(delay * 2, 60)
        except Exception as e:
            print(f"  error: {e}")
            time.sleep(delay)
            delay = min(delay * 2, 60)
    raise RuntimeError("max retries exceeded")

def load_ckpt():
    if os.path.exists(CKPT):
        try:
            return json.load(open(CKPT, encoding="utf-8"))
        except Exception:
            return {}
    return {}

def save_ckpt(ckpt):
    os.makedirs(os.path.dirname(CKPT), exist_ok=True)
    with open(CKPT, "w", encoding="utf-8") as f:
        json.dump(ckpt, f, indent=2, ensure_ascii=False)

def download_config(dataset, config, split, folder, ckpt):
    key = f"{dataset}/{config}/{split}"
    outdir = os.path.join(OUT, folder)
    os.makedirs(outdir, exist_ok=True)
    path = os.path.join(outdir, f"{config}_{split}.jsonl")
    offset = ckpt.get(key, {}).get("offset", 0)
    # if file exists but ckpt missing, count lines
    if os.path.exists(path) and offset == 0:
        with open(path, encoding="utf-8") as f:
            offset = sum(1 for _ in f)
        ckpt[key] = {"offset": offset, "total": ckpt.get(key, {}).get("total")}
        save_ckpt(ckpt)
    print(f"[{key}] resume offset={offset}")
    # get total
    total = None
    try:
        url = f"{BASE}?dataset={urllib.parse.quote(dataset, safe='')}&config={config}&split={split}&offset=0&length=1"
        data = fetch_json(url)
        total = data.get("num_rows_total")
    except Exception as e:
        print(f"  cannot get total: {e}")
    ckpt.setdefault(key, {})["total"] = total
    save_ckpt(ckpt)
    page = 50
    while True:
        if total is not None and offset >= total:
            break
        url = f"{BASE}?dataset={urllib.parse.quote(dataset, safe='')}&config={config}&split={split}&offset={offset}&length={page}"
        try:
            data = fetch_json(url)
        except Exception as e:
            print(f"  fetch failed: {e}; stopping")
            break
        rows = data.get("rows", [])
        if not rows:
            break
        with open(path, "a", encoding="utf-8") as f:
            for r in rows:
                f.write(json.dumps(r, ensure_ascii=False) + "\n")
        offset += len(rows)
        ckpt[key]["offset"] = offset
        ckpt[key]["total"] = data.get("num_rows_total", total)
        total = ckpt[key]["total"]
        save_ckpt(ckpt)
        print(f"  {offset}/{total if total else '?'}")
        if total is not None and offset >= total:
            break
        if len(rows) < page:
            break
        time.sleep(0.5)
    # status
    status = "completed" if (total is not None and offset >= total) else "partial"
    ckpt[key]["status"] = status
    save_ckpt(ckpt)
    print(f"  -> {status}: {offset} rows")
    return status, offset, total

def main():
    os.makedirs(OUT, exist_ok=True)
    os.makedirs("datasets/manifests", exist_ok=True)
    d1 = os.getenv("LEGAL_LAWS_DATASET", "endomorphosis/ipfs_ethiopia_laws")
    d2 = os.getenv("LEGAL_IR_DATASET", "justicedao/ipfs_ethiopia_laws_ir")
    jobs = [(d1, "ipfs_ethiopia_laws"), (d2, "ipfs_ethiopia_laws_ir")]
    ckpt = load_ckpt()
    results = {}
    for dataset, folder in jobs:
        splits_url = f"{SPLITS_URL}?dataset={urllib.parse.quote(dataset, safe='')}"
        try:
            info = fetch_json(splits_url)
        except Exception as e:
            print(f"splits error {dataset}: {e}")
            continue
        for s in info.get("splits", []):
            st, off, tot = download_config(dataset, s["config"], s["split"], folder, ckpt)
            results[f"{dataset}/{s['config']}/{s['split']}"] = {"status": st, "rows": off, "total": tot}
    # write manifest
    manifest = {"datasets": results, "checkpoint": CKPT}
    with open(MANIFEST, "w", encoding="utf-8") as f:
        json.dump(manifest, f, indent=2, ensure_ascii=False)
    print("manifest written")

if __name__ == "__main__":
    main()