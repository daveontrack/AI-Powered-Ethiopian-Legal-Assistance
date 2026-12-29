"""Generate answers with citations using retrieved legal context."""
from generation.gemini import call_gemini, extractive_answer

LEGAL_PROMPT = """You are a legal AI assistant for Ethiopian law.
Use ONLY the provided legal context. Do not invent laws or citations.
If context is insufficient, say: "The provided context does not contain a definitive answer."
Cite the source title and article number when available.
This is general legal information, not legal advice.

Legal Context:
{context}

User Question: {question}

Answer:
"""

def generate_answer(question, docs, chat_history=""):
    context = "\n\n".join(
        f"[{i+1}] {d.get('title','')} {d.get('article_number','')} ({d.get('source','')})\n{(d.get('text') or '')[:1500]}"
        for i, d in enumerate(docs)
    )
    prompt = LEGAL_PROMPT.format(context=context, question=question)
    text = call_gemini(prompt)
    if not text:
        text = extractive_answer(question, docs)
    citations = [
        {"id": d.get("id"), "title": d.get("title"), "article_number": d.get("article_number"),
         "source": d.get("source"), "source_url": d.get("source_url"), "jurisdiction": d.get("jurisdiction")}
        for d in docs
    ]
    return {"answer": text, "citations": citations}