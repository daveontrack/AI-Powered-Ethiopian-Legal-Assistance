import { NextResponse } from "next/server";

export async function POST(req: Request) {
  const engine = process.env.AI_ENGINE_URL;
  if (!engine) {
    return NextResponse.json({ ok: false, error: "AI engine not configured" }, { status: 503 });
  }
  try {
    const body = await req.json();
    const res = await fetch(`${engine.replace(/\/$/, "")}/answer`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ question: body.question, top_k: body.top_k ?? 5 }),
    });
    const data = await res.json();
    return NextResponse.json({ ok: res.ok, ...data }, { status: res.status });
  } catch (e) {
    return NextResponse.json({ ok: false, error: String(e) }, { status: 502 });
  }
}