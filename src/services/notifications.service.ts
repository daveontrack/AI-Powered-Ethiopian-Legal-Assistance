import { apiConfig, apiRequest } from "@/lib/api/client";

export interface NotificationItem {
  id: string;
  recipientId: string;
  type: string;
  title: string;
  body: string;
  channel: string;
  status: string;
  createdAt: string;
}

export async function listNotifications(): Promise<NotificationItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<NotificationItem[] | { items: NotificationItem[] }>("/notifications");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function markNotificationRead(id: string): Promise<void> {
  if (apiConfig.useMocks) return;
  await apiRequest(`/notifications/${id}/read`, { method: "POST" });
}
