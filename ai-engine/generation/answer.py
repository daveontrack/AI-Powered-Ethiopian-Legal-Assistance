"""Generate answers with citations using retrieved legal context."""

LEGAL_PROMPT = """You are a legal AI assistant trained on Ethiopian law.
Base your answer strictly on the provided legal context.
If context is insufficient, say: "The provided context does not contain a definitive answer."
Cite article numbers and source references.

Chat History:
{chat_history}

Legal Context:
{context}

User Question: {question}

Answer:
"""

def generate_answer(question: str, context: list, chat_history: str = ""):
    # Placeholder: call configured LLM provider with LEGAL_PROMPT.
    return {"answer": "", "citations": []}