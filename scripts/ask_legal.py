"""CLI: ask a legal question using the RAG pipeline."""
import os, sys, json
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
p = os.path.join(ROOT, ".env")
if os.path.exists(p):
    for line in open(p, encoding="utf-8"):
        line = line.strip()
        if line and not line.startswith("#") and "=" in line:
            k, v = line.split("=", 1)
            os.environ.setdefault(k.strip(), v.strip())
sys.path.insert(0, os.path.join(ROOT, "ai-engine"))
os.chdir(ROOT)
from rag.pipeline import answer_question

if __name__ == "__main__":
    q = " ".join(sys.argv[1:]) or "What does the Ethiopian constitution say about human rights?"
    res = answer_question(q)
    print("Q:", q)
    print("A:", res["answer"][:800])
    print("Citations:", json.dumps(res["citations"][:3], ensure_ascii=False, indent=2))