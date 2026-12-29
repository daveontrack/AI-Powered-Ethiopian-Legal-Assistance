"""Qdrant vector store helpers."""
from ai_engine.config import QDRANT_URL, QDRANT_COLLECTION

def get_qdrant_client():
    from qdrant_client import QdrantClient
    return QdrantClient(url=QDRANT_URL)

def init_vector_store(texts, metadata):
    from langchain.vectorstores import Qdrant
    from ai_engine.embeddings.bge import get_embeddings
    embeddings = get_embeddings()
    return Qdrant.from_texts(texts, embeddings, url=QDRANT_URL, collection_name=QDRANT_COLLECTION)

def search_similar(query, store, top_k=5):
    return store.similarity_search(query, k=top_k)