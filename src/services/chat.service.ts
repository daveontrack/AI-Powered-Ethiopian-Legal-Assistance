export interface ChatMessage {
  id: string;
  role: "user" | "assistant";
  content: string;
  sources?: string[];
  aiGenerated?: boolean;
}

// MOCK: replace with real API call when backend is available.
export async function sendPublicMessage(
  _conversationId: string | null,
  message: string
): Promise<ChatMessage> {
  void _conversationId;
  void message;
  await new Promise((r) => setTimeout(r, 400));
  return {
    id: `msg-${Date.now()}`,
    role: "assistant",
    content:
      "General information: the relevant rules depend on your specific facts. This is general legal information, not legal advice. Please consult a licensed lawyer for advice on your case.",
    sources: ["Synthetic source (mock)"],
    aiGenerated: true,
  };
}