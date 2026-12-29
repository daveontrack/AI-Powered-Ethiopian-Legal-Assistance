"""Internal AI engine HTTP service (stdlib only).
Endpoints:
  GET  /health  -> {"status":"ok"}
  POST /answer  {"question": str, "top_k": int} -> {"answer", "citations", "retrieved"}
"""
import json, os, sys
from http.server import BaseHTTPRequestHandler, HTTPServer

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
p = os.path.join(ROOT, ".env")
if os.path.exists(p):
    for line in open(p, encoding="utf-8"):
        line = line.strip()
        if line and not line.startswith("#") and "=" in line:
            k, v = line.split("=", 1)
            os.environ.setdefault(k.strip(), v.strip())
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
os.chdir(ROOT)
from rag.pipeline import answer_question

import utils.transport
import utils.session
class Handler(BaseHTTPRequestHandler):
    def _json(self, code, obj):
        body = json.dumps(obj, ensure_ascii=False).encode("utf-8")
        self.send_response(code)
        self.send_header("Content-Type", "application/json; charset=utf-8")
        self.send_header("Content-Length", str(len(body)))
        self.end_headers()
        self.wfile.write(body)

    def do_GET(self):
        if self.path == "/health":
            self._json(200, {"status": "ok"})
        else:
            self._json(404, {"error": "not found"})

    def do_POST(self):
        if self.path != "/answer":
            self._json(404, {"error": "not found"})
            return
        try:
            length = int(self.headers.get("Content-Length", 0))
            data = json.loads(self.rfile.read(length) or b"{}")
            q = (data.get("question") or "").strip()
            if not q:
                self._json(400, {"error": "question required"})
                return
            res = answer_question(q, top_k=int(data.get("top_k", 5)))
            self._json(200, res)
        except Exception as e:
            self._json(500, {"error": str(e)})

if __name__ == "__main__":
    port = int(os.getenv("AI_ENGINE_PORT", "8001"))
    print(f"AI engine listening on :{port}")
    HTTPServer(("0.0.0.0", port), Handler).serve_forever()