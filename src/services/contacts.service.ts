import { apiConfig, apiRequest } from "@/lib/api/client";

export interface ContactItem {
  id: string;
  name: string;
  type: string;
  category: string;
  email?: string;
  phone?: string;
  organization?: string;
  notes?: string;
}

export async function listContacts(): Promise<ContactItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<ContactItem[] | { items: ContactItem[] }>("/contacts");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function createContact(payload: Partial<ContactItem>): Promise<ContactItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<ContactItem>("/contacts", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
