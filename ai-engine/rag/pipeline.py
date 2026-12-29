"""RAG pipeline: retrieve then generate with citations."""
from ai_engine.retrieval.hybrid import hybrid_search
from ai_engine.generation.answer import generate_answer

def answer_question(question, bm25_index=None, vector_store=None):
    retrieved = hybrid_search(question, bm25_index, vector_store)
    context = [r["doc"] for r in retrieved]
    result = generate_answer(question, context)
    result["retrieved"] = retrieved
    return result