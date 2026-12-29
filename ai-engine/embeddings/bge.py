"""Multilingual embeddings (BAAI/bge-m3) adapted from Ethiopian-Legal-Answer-RAG."""
from ai_engine.config import EMBEDDING_MODEL

def get_embeddings():
    # Lazy import to avoid heavy deps at import time.
    from langchain.embeddings import HuggingFaceBgeEmbeddings
    return HuggingFaceBgeEmbeddings(model_name=EMBEDDING_MODEL)