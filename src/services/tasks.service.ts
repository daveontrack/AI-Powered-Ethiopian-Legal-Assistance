import { apiConfig, apiRequest } from "@/lib/api/client";

export interface TaskItem {
  id: string;
  title: string;
  description?: string;
  priority: string;
  status: string;
  dueAt?: string;
  caseId?: string;
  createdAt?: string;
}

export async function listTasks(): Promise<TaskItem[]> {
  if (apiConfig.useMocks) return [];
  const res = await apiRequest<TaskItem[] | { items: TaskItem[] }>("/tasks");
  if (res.ok && res.data) {
    const items = Array.isArray(res.data) ? res.data : res.data.items ?? [];
    return items;
  }
  return [];
}

export async function getTask(id: string): Promise<TaskItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<TaskItem>(`/tasks/${id}`);
  return res.ok && res.data ? res.data : null;
}

export async function createTask(payload: Partial<TaskItem>): Promise<TaskItem | null> {
  if (apiConfig.useMocks) return null;
  const res = await apiRequest<TaskItem>("/tasks", { method: "POST", body: JSON.stringify(payload) });
  return res.ok && res.data ? res.data : null;
}
