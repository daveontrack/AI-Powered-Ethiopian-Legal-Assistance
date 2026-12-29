"use client";

import Image from "next/image";

import { useState } from "react";
import { useTranslations } from "next-intl";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Badge } from "@/components/ui/badge";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { sendPublicMessage, type ChatMessage } from "@/services/chat.service";
import { mockConversations } from "@/mocks/data";
import { LegalDisclaimer } from "@/components/public/disclaimer";
import { QuotaIndicator } from "@/components/public/quota";
import { CitationPanel, type Citation } from "@/components/public/citation";

const RESTRICTIONS = [
  "Does not predict who will win a case.",
  "Does not decide guilt or liability.",
  "Does not provide case-specific legal strategy.",
  "Does not draft legal case documents.",
  "Does not help users break or evade the law.",
  "Does not replace a qualified lawyer.",
];

const mockCitations: Citation[] = [
  {
    id: "cit1",
    sourceName: "Synthetic Proclamation (demo)",
    sourceNumber: "No. 1/2026",
    article: "Art. 5",
    jurisdiction: "Federal",
    effectiveDate: "2026-01-01",
    status: "in force (mock)",
  },
];

export default function PublicChatPage() {
  const t = useTranslations("public");
  const tCommon = useTranslations("common");
  const [input, setInput] = useState("");
  const [messages, setMessages] = useState<ChatMessage[]>([]);
  const [sending, setSending] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [language, setLanguage] = useState("en");
  const [conversations, setConversations] = useState(mockConversations);
  const [activeConv, setActiveConv] = useState(mockConversations[0]?.id);
  const [used, setUsed] = useState(3);
  const LIMIT = 20;

  async function handleSend() {
    if (!input.trim()) return;
    const userMsg: ChatMessage = { id: `msg-${Date.now()}`, role: "user", content: input.trim() };
    setMessages((prev) => [...prev, userMsg]);
    setInput("");
    setSending(true);
    setError(null);
    try {
      const reply = await sendPublicMessage(activeConv ?? null, input.trim());
      setMessages((prev) => [...prev, reply]);
      setUsed((u) => u + 1);
    } catch {
      setError("Failed to get answer (mock).");
    } finally {
      setSending(false);
    }
  }

  function handleRetry() {
    setError(null);
  }

  function handleRename(id: string) {
    const title = prompt("New title (mock)");
    if (!title) return;
    setConversations((prev) => prev.map((c) => (c.id === id ? { ...c, title } : c)));
  }

  function handleDelete(id: string) {
    setConversations((prev) => prev.filter((c) => c.id !== id));
    if (activeConv === id) setActiveConv(conversations[0]?.id);
  }

  function handleReport(msg: ChatMessage) {
    alert("Reported (mock): " + msg.content.slice(0, 40));
  }

  return (
    <Protected roles={["public", "lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-4">
        <div className="flex justify-center">
          <Image src="/img4.jpg" alt="Public legal assistance" width={320} height={180} className="rounded-lg object-cover" />
        </div>
        <LegalDisclaimer />

        <div className="grid gap-6 md:grid-cols-[240px_1fr]">
          <aside className="space-y-2">
            <div className="flex items-center justify-between">
              <h2 className="text-sm font-semibold">Conversations</h2>
              <Button size="sm" variant="outline" onClick={() => setConversations((p) => [{ id: `conv${Date.now()}`, title: "New conversation (mock)", updatedAt: new Date().toISOString() }, ...p])}>
                New
              </Button>
            </div>
            <Input placeholder="Search conversations..." />
            {conversations.map((c) => (
              <div
                key={c.id}
                className={`flex items-center justify-between rounded-md border p-2 text-sm ${activeConv === c.id ? "bg-muted" : ""}`}
              >
                <button className="flex-1 text-left" onClick={() => setActiveConv(c.id)}>
                  {c.title}
                </button>
                <div className="flex gap-1">
                  <Button size="sm" variant="ghost" aria-label="Rename conversation" onClick={() => handleRename(c.id)}>
                    ✎
                  </Button>
                  <Button size="sm" variant="ghost" aria-label="Delete conversation" onClick={() => handleDelete(c.id)}>
                    ✕
                  </Button>
                </div>
              </div>
            ))}
          </aside>

          <div className="space-y-4">
            <div className="flex flex-wrap items-center gap-2">
              <Select value={language} onValueChange={setLanguage}>
                <SelectTrigger className="w-40">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="en">English</SelectItem>
                  <SelectItem value="am">Amharic</SelectItem>
                  <SelectItem value="om">Afaan Oromo</SelectItem>
                </SelectContent>
              </Select>
              <Badge variant="outline">Conversation language: {language}</Badge>
            </div>

            <QuotaIndicator used={used} limit={LIMIT} resetTime="00:00 EAT" />

            <Card>
              <CardHeader>
                <CardTitle className="text-lg">Privacy notice</CardTitle>
              </CardHeader>
              <CardContent className="text-sm text-muted-foreground">
                Do not enter names or unnecessary personal information. This service is public legal information only.
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle className="text-lg">Service restrictions</CardTitle>
              </CardHeader>
              <CardContent>
                <ul className="list-disc space-y-1 pl-5 text-sm text-muted-foreground">
                  {RESTRICTIONS.map((r) => (
                    <li key={r}>{r}</li>
                  ))}
                </ul>
              </CardContent>
            </Card>

            <Card>
              <CardHeader>
                <CardTitle>{t("title")}</CardTitle>
              </CardHeader>
              <CardContent className="space-y-4">
                <div className="space-y-3">
                  {messages.map((m, i) => (
                    <div key={i} className={`rounded-md p-3 text-sm ${m.role === "user" ? "bg-muted" : "bg-background border"}`}>
                      <p className="font-medium">{m.role === "user" ? "You" : "Assistant"}</p>
                      <p>{m.content}</p>
                      {m.role === "assistant" && (
                        <div className="mt-2 flex gap-2">
                          <Button size="sm" variant="ghost" onClick={() => handleReport(m)}>
                            Report answer
                          </Button>
                        </div>
                      )}
                    </div>
                  ))}
                  {sending && <p className="text-sm text-muted-foreground">{tCommon("loading")}</p>}
                </div>

                {messages.length > 0 && messages[messages.length - 1].role === "assistant" && (
                  <CitationPanel citations={mockCitations} />
                )}

                {error && (
                  <div className="flex items-center gap-2">
                    <p className="text-sm text-destructive">{error}</p>
                    <Button size="sm" variant="outline" onClick={handleRetry}>
                      Retry
                    </Button>
                  </div>
                )}

                <div className="flex gap-2">
                  <Textarea
                    value={input}
                    onChange={(e) => setInput(e.target.value)}
                    placeholder={t("placeholder")}
                    rows={3}
                  />
                  <Button onClick={handleSend} disabled={sending || !input.trim()}>
                    {sending ? tCommon("loading") : "Send"}
                  </Button>
                </div>
              </CardContent>
            </Card>
          </div>
        </div>
      </div>
    </Protected>
  );
}