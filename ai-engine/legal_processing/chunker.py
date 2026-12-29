"""Legal document chunking (adapted from Legal_AI_Assistant)."""
import re

def chunk_constitution(text):
    return [
        {
            "content": article.strip(),
            "metadata": {"source": "constitution", "article": (re.match(r"Article\s+\d+", article.strip()).group() if re.match(r"Article\s+\d+", article.strip()) else f"Article_{i}")}
        }
        for i, article in enumerate(re.split(r"(?=Article\s+\d+)", text))
        if article.strip()
    ]

def chunk_by_title(text, source):
    chunks = []
    for section in re.split(r"(?=Title\s+[IVXLCDM]+)", text):
        title_match = re.search(r"(Title\s+[IVXLCDM]+.*)", section)
        title = title_match.group(1).strip() if title_match else "Untitled"
        articles = re.findall(r"Article\s+(\d+)", section)
        if articles and section.strip():
            chunks.append({"content": section.strip(), "metadata": {"source": source, "title": title, "articles": f"{articles[0]}–{articles[-1]}"}})
    return chunks

def chunk_text(text, chunk_size=800, overlap=100):
    chunks = []
    i = 0
    n = len(text)
    while i < n:
        chunks.append(text[i:i + chunk_size])
        i += chunk_size - overlap
    return chunks