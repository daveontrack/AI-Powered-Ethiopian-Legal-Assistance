"use client";

import { useState } from "react";
import { useTranslations } from "next-intl";
import { Card, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { sendPublicMessage, type ChatMessage } from "@/services/chat.service";
import { mockConversations } from "@/mocks/data";

export default function PublicChatPage() {
  const t = useTranslations("public");
  const tCommon = useTranslations("common");
  const [input, setInput] = useState("");
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [sending, setSending] = useState(false);

  async function handleSend() {
    if (!input.trim()) return;
    const userMsg: ChatMessage = { id: `u-${Date.now()}`, role: "user", content: input };
    setMessages((m) => [...m, userMsg]);
    setInput("");
    setSending(true);
    try {
      const reply = await sendPublicMessage(null, userMsg.content);
      setMessages((m) => [...m, reply]);
    } finally {
      setSending(false);
    }
  }

  return (
    <div className="grid gap-6 md:grid-cols-[240px_1fr]">
      <aside className="space-y-2">
        <h2 className="text-sm font-semibold">Conversations (mock)</h2>
        {mockConversations.map((c) => (
          <div key={c.id} className="rounded-md border p-2 text-sm">
            {c.title}
          </div>
        ))}
      </aside>
      <div>
      <Card className="mb-4 border-amber-300 bg-amber-50">
        <CardContent className="py-4 text-sm text-amber-900">{t("chatDisclaimer")}</CardContent>
      </Card>

      <div className="mb-4 space-y-3">
        {messages.map((m) => (
          <div
            key={m.id}
            className={
              m.role === "user"
                ? "ml-auto max-w-xl rounded-lg bg-primary p-3 text-primary-foreground"
                : "max-w-xl rounded-lg bg-muted p-3"
            }
          >
            <p className="whitespace-pre-wrap text-sm">{m.content}</p>
            {m.aiGenerated && (
              <span className="mt-2 block text-xs text-muted-foreground">{tCommon("aiGenerated")}</span>
            )}
            {m.sources && m.sources.length > 0 && (
              <div className="mt-2 text-xs text-muted-foreground">
                {tCommon("source")}: {m.sources.join(", ")}
              </div>
            )}
          </div>
        ))}
      </div>

      <div className="flex gap-2">
        <Input
          value={input}
          onChange={(e) => setInput(e.target.value)}
          onKeyDown={(e) => e.key === "Enter" && handleSend()}
          placeholder="Describe your situation..."
          disabled={sending}
        />
        <Button onClick={handleSend} disabled={sending || !input.trim()}>
          {sending ? tCommon("loading") : "Send"}
        </Button>
      </div>
      </div>
    </div>
  );
}