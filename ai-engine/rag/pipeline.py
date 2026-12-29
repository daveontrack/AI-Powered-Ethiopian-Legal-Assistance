"""RAG pipeline: retrieve then generate with citations."""
from retrieval.search_index import search
from generation.answer import generate_answer

def answer_question(question, top_k=5):
    docs = search(question, top_k=top_k)
    result = generate_answer(question, docs)
    result["retrieved"] = docs
    return result