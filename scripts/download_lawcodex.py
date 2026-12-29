"""Selectively download LawCodex/et markdown legal documents (no clone, no .git)."""
import json, os, urllib.request, time

REPO = os.getenv("LAWCODEX_REPO", "https://github.com/LawCodex/et.git").rstrip("/").replace(".git", "")
API = "https://api.github.com/repos/LawCodex/et/git/trees/HEAD?recursive=1"
RAW = "https://raw.githubusercontent.com/LawCodex/et/master/"
OUT = "datasets/raw/lawcodex"
MAX_FILES = int(os.getenv("LAWCODEX_MAX_FILES", "200"))

def fetch(url):
    req = urllib.request.Request(url, headers={"User-Agent": "legal-assistant-downloader"})
    return urllib.request.urlopen(req, timeout=60).read()

def main():
    os.makedirs(OUT, exist_ok=True)
    try:
        tree = json.loads(fetch(API))
        paths = [t["path"] for t in tree.get("tree", []) if t["type"] == "blob" and t["path"].endswith(".md")]
    except Exception as e:
        print("GitHub API unavailable:", e)
        print("Tip: retry later or set a GITHUB_TOKEN.")
        return
    paths = [p for p in paths if p.startswith("constitution/") or p.startswith("proclamations/")]
    paths.sort()
    paths = paths[:MAX_FILES]
    for i, p in enumerate(paths, 1):
        dest = os.path.join(OUT, p)
        if os.path.exists(dest) and os.path.getsize(dest) > 0:
            continue
        os.makedirs(os.path.dirname(dest), exist_ok=True)
        try:
            data = fetch(RAW + p)
            with open(dest, "wb") as f:
                f.write(data)
            print(f"{i}/{len(paths)} {p}")
        except Exception as e:
            print("fail", p, e)
        time.sleep(0.1)
    print("done")

if __name__ == "__main__":
    main()