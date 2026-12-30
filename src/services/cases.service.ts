import type { LegalCase, CaseStatus } from "@/types/case";
import { mockCases } from "@/mocks/cases";
import { apiConfig, apiRequest } from "@/lib/api/client";

interface BackendCase {
  id: string;
  title: string;
  clientName: string;
  legalArea?: string;
  legalAreas?: string[];
  jurisdiction: "federal" | "oromia";
  stage: string;
  status: string;
  side: LegalCase["side"];
  createdAt: string;
  updatedAt: string;
  nextHearing?: string;
}

function mapStatus(value: string): CaseStatus {
  if (value === "inProgress" || value === "in_progress") return "in_progress";
  if (value === "open" || value === "closed" || value === "archived") return value as CaseStatus;
  return "open";
}

function mapCase(item: BackendCase): LegalCase {
  return {
    id: item.id,
    title: item.title,
    clientName: item.clientName,
    legalArea:
      item.legalArea ??
      (item.legalAreas && item.legalAreas.length > 0 ? item.legalAreas.join(" / ") : ""),
    jurisdiction: item.jurisdiction,
    stage: item.stage,
    status: mapStatus(item.status),
    side: item.side,
    createdAt: item.createdAt,
    updatedAt: item.updatedAt,
    nextHearing: item.nextHearing,
  };
}

export async function listCases(): Promise<LegalCase[]> {
  if (apiConfig.useMocks) {
    await new Promise((r) => setTimeout(r, 200));
    return mockCases;
  }

  const res = await apiRequest<{ items: BackendCase[] }>("/cases");
  if (res.ok && res.data?.items) {
    return res.data.items.map(mapCase);
  }
  return mockCases;
}

export async function getCase(id: string): Promise<LegalCase | null> {
  if (apiConfig.useMocks) {
    await new Promise((r) => setTimeout(r, 100));
    return mockCases.find((c) => c.id === id) ?? null;
  }

  const res = await apiRequest<BackendCase>(`/cases/${id}`);
  if (res.ok && res.data) {
    return mapCase(res.data);
  }
  return null;
}