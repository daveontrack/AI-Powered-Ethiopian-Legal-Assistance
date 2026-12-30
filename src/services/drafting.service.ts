import { apiConfig, apiRequest } from "@/lib/api/client";

export interface DraftDocumentItem {
  id: string;
  title: string;
  category: string;
  status: string;
  currentVersionId?: string;
  createdAt: string;
}

export async function listDrafts(): Promise<DraftDocumentItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<DraftDocumentItem[] | { items: DraftDocumentItem[] }>("/drafting/documents");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function createDraft(payload: { title: string; category: string }): Promise<DraftDocumentItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<DraftDocumentItem>("/drafting/documents", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
