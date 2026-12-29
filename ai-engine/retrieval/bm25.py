"""BM25 keyword retrieval."""
try:
    from rank_bm25 import BM25Okapi
except Exception:
    BM25Okapi = None

class BM25Index:
    def __init__(self, corpus):
        self.corpus = corpus
        self.tokenized = [doc.split() for doc in corpus]
        self.bm25 = BM25Okapi(self.tokenized) if BM25Okapi else None

    def search(self, query, top_k=5):
        if not self.bm25:
            return []
        scores = self.bm25.get_scores(query.split())
        ranked = sorted(range(len(scores)), key=lambda i: scores[i], reverse=True)[:top_k]
        return [(self.corpus[i], scores[i]) for i in ranked]