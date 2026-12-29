export interface ChatMessage {
  id: string;
  role: "user" | "assistant";
  content: string;
  sources?: string[];
  aiGenerated?: boolean;
}

export interface LegalChatCitation {
  title?: string;
  article_number?: string;
  source?: string;
  source_url?: string;
}

export interface LegalChatResult {
  answer: string;
  citations: LegalChatCitation[];
  mock: boolean;
}

async function mockReply(message: string): Promise<LegalChatResult> {
  void message;
  await new Promise((r) => setTimeout(r, 400));
  return {
    answer:
      "General information: the relevant rules depend on your specific facts. This is general legal information, not legal advice. Please consult a licensed lawyer for advice on your case.",
    citations: [{ title: "Synthetic source (mock)" }],
    mock: true,
  };
}

export async function askLegalAssistant(question: string): Promise<LegalChatResult> {
  try {
    const res = await fetch("/api/legal-chat", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ question }),
    });
    if (res.ok) {
      const data = await res.json();
      if (data.answer) {
        return { answer: data.answer, citations: data.citations ?? [], mock: false };
      }
    }
  } catch {
    // fall through to mock
  }
  return mockReply(question);
}

export async function sendPublicMessage(
  _conversationId: string | null,
  message: string
): Promise<ChatMessage> {
  const result = await askLegalAssistant(message);
  return {
    id: `msg-${Date.now()}`,
    role: "assistant",
    content: result.answer,
    sources: result.citations.map(
      (c) => [c.title, c.article_number, c.source].filter(Boolean).join(" — ") || "Legal source"
    ),
    aiGenerated: true,
  };
}