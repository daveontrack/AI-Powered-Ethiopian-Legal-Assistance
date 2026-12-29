"""Hybrid legal search combining BM25 and vector retrieval."""
from ai_engine.retrieval.bm25 import BM25Index

def hybrid_search(query, bm25_index=None, vector_store=None, top_k=5):
    results = []
    if bm25_index:
        for doc, score in bm25_index.search(query, top_k):
            results.append({"doc": doc, "score": score, "source": "bm25"})
    if vector_store:
        try:
            for d in vector_store.similarity_search(query, k=top_k):
                results.append({"doc": getattr(d, "page_content", str(d)), "score": 1.0, "source": "vector"})
        except Exception:
            pass
    return results[:top_k]