"""Gemini API client and extractive fallback."""
import json, os, urllib.request

def _key():
    return os.getenv("GEMINI_API_KEY", "")

def _model():
    return os.getenv("GEMINI_MODEL", "gemini-2.0-flash")

def _url():
    return os.getenv("GEMINI_API_URL", "https://generativelanguage.googleapis.com/v1beta/interactions")

def call_gemini(prompt):
    key = _key()
    if not key:
        return None
    body = json.dumps({"model": _model(), "input": prompt}).encode("utf-8")
    req = urllib.request.Request(_url(), data=body, method="POST")
    req.add_header("Content-Type", "application/json")
    req.add_header("x-goog-api-key", key)
    try:
        with urllib.request.urlopen(req, timeout=180) as r:
            data = json.load(r)
        # Interactions API: steps[].type == 'model_output' -> content[].text
        if isinstance(data, dict):
            texts = []
            for step in data.get("steps", []):
                if step.get("type") == "model_output":
                    for c in step.get("content", []):
                        if isinstance(c, dict) and c.get("text"):
                            texts.append(c["text"])
            if texts:
                return "".join(texts)
            for k in ("output", "output_text", "text", "response"):
                if k in data and isinstance(data[k], str):
                    return data[k]
        return None
    except Exception as e:
        print("gemini error:", e)
        return None

def extractive_answer(question, docs):
    if not docs:
        return "The provided context does not contain a definitive answer."
    parts = []
    for d in docs:
        title = d.get("title") or ""
        art = d.get("article_number") or ""
        text = (d.get("text") or "")[:400]
        parts.append(f"{title} {art}: {text}".strip())
    return "Based on the retrieved legal sources: " + " | ".join(parts)