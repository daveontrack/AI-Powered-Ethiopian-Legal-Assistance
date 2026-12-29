"""Chunk legal documents into retrievable pieces."""

def chunk_text(text: str, chunk_size: int = 800, overlap: int = 100):
    chunks = []
    i = 0
    n = len(text)
    while i < n:
        chunks.append(text[i:i + chunk_size])
        i += chunk_size - overlap
    return chunks