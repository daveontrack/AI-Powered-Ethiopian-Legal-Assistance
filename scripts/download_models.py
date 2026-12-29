# Configure models via environment; do not vendor weights.
# Embeddings: BAAI/bge-m3 (download on first use with sentence-transformers)
# LLM: set LLM_MODEL and provider credentials in .env
print("Models are configured via .env; weights are not vendored.")