import { apiConfig, apiRequest } from "@/lib/api/client";

export async function getAdminReportSummary(): Promise<any | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<any>("/admin/reports/summary");
  return res.ok ? res.data : null;
}

export async function listAdminUsers(): Promise<any[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<any[] | { items: any[] }>("/admin/users");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function listAdminConfigs(): Promise<any[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<any[] | { items: any[] }>("/admin/configurations");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}
