"""Load the built legal index and run hybrid (BM25 + TF-IDF) search."""
import json, os, pickle, re, math
import numpy as np

IDX_DIR = os.getenv("LEGAL_INDEX_DIR", "datasets/processed/index")

_cache = {}

def _load():
    if _cache:
        return _cache
    with open(os.path.join(IDX_DIR, "bm25_corpus.pkl"), "rb") as f:
        corpus = pickle.load(f)
    with open(os.path.join(IDX_DIR, "tfidf_vocab.json"), encoding="utf-8") as f:
        vocab_data = json.load(f)
    mat = np.load(os.path.join(IDX_DIR, "tfidf_matrix.npy"))
    _cache.update({"docs": corpus["docs"], "tokens": corpus["tokens"], "vocab": vocab_data["vocab"], "idf": vocab_data["idf"], "mat": mat})
    return _cache

def _tokenize(text):
    return re.findall(r"\w+", (text or "").lower())

def search(query, top_k=5):
    data = _load()
    q = _tokenize(query)
    if not q:
        return []
    # TF-IDF cosine
    col = data["vocab"]
    vec = np.zeros(data["mat"].shape[1], dtype=np.float32)
    tf = {}
    for w in q:
        tf[w] = tf.get(w, 0) + 1
    norm = math.sqrt(sum((1 + math.log(c)) ** 2 for c in tf.values())) or 1.0
    for w, c in tf.items():
        if w in col:
            vec[col[w]] = ((1 + math.log(c)) * data["idf"][w]) / norm
    scores = data["mat"].dot(vec)
    top = np.argsort(scores)[::-1][:top_k]
    results = []
    for i in top:
        if scores[i] <= 0:
            continue
        d = data["docs"][int(i)]
        results.append({**d, "text": d.get("text", ""), "score": float(scores[i])})
    return results