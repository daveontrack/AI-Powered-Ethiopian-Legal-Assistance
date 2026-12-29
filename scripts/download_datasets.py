import json, os, time, urllib.request, urllib.parse

BASE = "https://datasets-server.huggingface.co/rows"
OUT = "datasets/raw"

def fetch_json(url):
    with urllib.request.urlopen(url) as r:
        return json.load(r)

def download_config(dataset, config, split, outdir):
    os.makedirs(outdir, exist_ok=True)
    offset = 0
    page = 100
    rows_all = []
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
        total = data.get("num_rows_total") or data.get("num_rows") or 0
        print(f"{dataset}/{config}: {offset}/{total}")
        if total and offset >= total:
            break
        if len(rows) < page:
            break
        time.sleep(0.5)
    path = os.path.join(outdir, f"{config}_{split}.jsonl")
    with open(path, "w", encoding="utf-8") as f:
        for r in rows_all:
            f.write(json.dumps(r, ensure_ascii=False) + "\n")
    print(f"saved {len(rows_all)} -> {path}")
    return len(rows_all)

def main():
    jobs = [
        ("endomorphosis/ipfs_ethiopia_laws", "ipfs_ethiopia_laws"),
        ("justicedao/ipfs_ethiopia_laws_ir", "ipfs_ethiopia_laws_ir"),
    ]
    # discover splits dynamically
    import urllib.request
    for dataset, folder in jobs:
        splits_url = f"https://datasets-server.huggingface.co/splits?dataset={urllib.parse.quote(dataset, safe='')}"
        info = fetch_json(splits_url)
        for s in info.get("splits", []):
            download_config(dataset, s["config"], s["split"], os.path.join(OUT, folder))

if __name__ == "__main__":
    main()