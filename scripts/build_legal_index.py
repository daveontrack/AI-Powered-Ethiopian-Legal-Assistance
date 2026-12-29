"""Build BM25 + TF-IDF vector index from legal_chunks.jsonl."""
import json, os, pickle, re, math
import numpy as np

CHUNKS = "datasets/processed/legal_chunks.jsonl"
IDX_DIR = "datasets/processed/index"

def tokenize(text):
    return re.findall(r"\w+", (text or "").lower())

def main():
    os.makedirs(IDX_DIR, exist_ok=True)
    docs = []
    with open(CHUNKS, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if not line:
                continue
            try:
                docs.append(json.loads(line))
            except Exception:
                continue
    if not docs:
        print("no chunks found")
        return
    tokens = [tokenize((d.get("title") or "") + " " + (d.get("text") or "")) for d in docs]
    # BM25 corpus
    with open(os.path.join(IDX_DIR, "bm25_corpus.pkl"), "wb") as f:
        pickle.dump({"docs": docs, "tokens": tokens}, f)
    # TF-IDF vectors
    df = {}
    for t in tokens:
        for w in set(t):
            df[w] = df.get(w, 0) + 1
    N = len(docs)
    # keep words that appear in at least 2 docs, top 20000 by df
    items = sorted([(w, c) for w, c in df.items() if c >= 2], key=lambda x: x[1], reverse=True)[:20000]
    df = dict(items)
    vocab = {w: i for i, w in enumerate(df.keys())}
    idf = {w: math.log((N + 1) / (df[w] + 1)) + 1 for w in df}
    mat = np.zeros((N, len(vocab)), dtype=np.float32)
    for row, t in enumerate(tokens):
        if not t:
            continue
        tf = {}
        for w in t:
            tf[w] = tf.get(w, 0) + 1
        norm = math.sqrt(sum((1 + math.log(c)) ** 2 for c in tf.values())) or 1.0
        for w, c in tf.items():
            if w in vocab:
                mat[row, vocab[w]] = ((1 + math.log(c)) * idf[w]) / norm
    np.save(os.path.join(IDX_DIR, "tfidf_matrix.npy"), mat)
    with open(os.path.join(IDX_DIR, "tfidf_vocab.json"), "w", encoding="utf-8") as f:
        json.dump({"vocab": vocab, "idf": idf, "N": N}, f)
    with open(os.path.join(IDX_DIR, "docs.json"), "w", encoding="utf-8") as f:
        json.dump([{k: d.get(k) for k in ("id","title","article_number","jurisdiction","language","law_status","source","source_url","license")} for d in docs], f)
    print(f"indexed {N} chunks, vocab {len(vocab)}")

if __name__ == "__main__":
    main()