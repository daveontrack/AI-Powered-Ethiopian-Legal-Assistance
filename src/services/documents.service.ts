import { mockDocuments } from "@/mocks/data";
import { apiConfig, apiRequest } from "@/lib/api/client";

export interface DocumentItem {
  id: string;
  caseId: string;
  fileName: string;
  status: string;
  createdAt: string;
}

interface BackendDocument {
  id: string;
  caseId: string;
  fileName: string;
  status: string;
  createdAt: string;
}

export async function listDocuments(caseId?: string): Promise<DocumentItem[]> {
  if (apiConfig.useMocks) {
    await new Promise((r) => setTimeout(r, 100));
    return mockDocuments as unknown as DocumentItem[];
  }

  const path = caseId ? `/cases/${caseId}/documents` : "/documents";
  const res = await apiRequest<BackendDocument[] | { items: BackendDocument[] }>(path);
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items.map((d) => ({
      id: d.id,
      caseId: d.caseId,
      fileName: d.fileName,
      status: d.status,
      createdAt: d.createdAt,
    }));
  }
  return mockDocuments as unknown as DocumentItem[];
}

export { mockDocuments as listMockDocuments } from "@/mocks/data";
