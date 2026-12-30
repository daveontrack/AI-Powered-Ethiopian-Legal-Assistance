import { apiConfig, apiRequest } from "@/lib/api/client";

export interface AppointmentItem {
  id: string;
  lawyerId: string;
  clientId: string;
  startAt: string;
  endAt: string;
  timeZone: string;
  status: string;
  reason?: string;
}

export async function listAppointments(): Promise<AppointmentItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<AppointmentItem[] | { items: AppointmentItem[] }>("/appointments");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function createAppointment(payload: Partial<AppointmentItem>): Promise<AppointmentItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<AppointmentItem>("/appointments", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
