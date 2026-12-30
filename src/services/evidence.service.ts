import { apiConfig, apiRequest } from "@/lib/api/client";

export interface EvidenceItem {
  id: string;
  title: string;
  type: string;
  status: string;
  caseId?: string;
  description?: string;
  createdAt: string;
}

export async function listEvidence(): Promise<EvidenceItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<EvidenceItem[] | { items: EvidenceItem[] }>("/evidence");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function createEvidence(payload: { title: string; type: string; caseId?: string; description?: string }): Promise<EvidenceItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<EvidenceItem>("/evidence", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
