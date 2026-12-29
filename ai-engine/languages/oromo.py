"""Afaan Oromo text helpers (placeholder)."""
def normalize_oromo(text: str) -> str:
    return text.strip()

def clean_text(text: str) -> str:
    import re
    return re.sub(r'\s+', ' ', text).strip()