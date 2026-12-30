import { apiConfig, apiRequest } from "@/lib/api/client";

export interface ResearchProjectItem {
  id: string;
  title: string;
  domain: string;
  description?: string;
  status: string;
  createdAt: string;
}

export async function listResearchProjects(): Promise<ResearchProjectItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<ResearchProjectItem[] | { items: ResearchProjectItem[] }>("/research/projects");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function createResearchProject(payload: { title: string; domain: string; description?: string }): Promise<ResearchProjectItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<ResearchProjectItem>("/research/projects", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
