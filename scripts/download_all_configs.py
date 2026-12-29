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

configs = {
 "endomorphosis/ipfs_ethiopia_laws": ["laws","articles"],
 "justicedao/ipfs_ethiopia_laws_ir": ["bm25_documents","bm25_keyword_index","bm25_postings","corpus","graph_edges","graph_incoming_adjacency","graph_nodes","graph_outgoing_adjacency","vector_meta_index","vectors"],
}
folder_map = {
 "endomorphosis/ipfs_ethiopia_laws": "ipfs_ethiopia_laws",
 "justicedao/ipfs_ethiopia_laws_ir": "ipfs_ethiopia_laws_ir",
}
for repo, cfgs in configs.items():
    folder = folder_map[repo]
    outdir = os.path.join("datasets/raw", folder)
    os.makedirs(outdir, exist_ok=True)
    for cfg in cfgs:
        outpath = os.path.join(outdir, f"{cfg}_train.jsonl")
        if os.path.exists(outpath) and os.path.getsize(outpath) > 0:
            print(f"skip {cfg}")
            continue
        print(f"downloading {repo}/{cfg} ...")
        try:
            ds = load_dataset(repo, cfg, split="train")
        except Exception as e:
            print(f"  failed: {e}")
            continue
        with open(outpath, "w", encoding="utf-8") as f:
            for row in ds:
                f.write(json.dumps({"row": row}, ensure_ascii=False, default=str) + "\n")
        print(f"  saved {len(ds)} -> {outpath}")
