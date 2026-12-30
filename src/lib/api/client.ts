import { getSupabaseClient } from "@/lib/supabase/client";

const BASE_URL = process.env.NEXT_PUBLIC_API_BASE_URL ?? "/api";
const USE_MOCKS = process.env.NEXT_PUBLIC_USE_MOCKS !== "false";

export const apiConfig = {
  baseUrl: BASE_URL,
  useMocks: USE_MOCKS,
};

export interface ApiResponse<T> {
  data: T;
  ok: boolean;
  status: number;
}

async function getAccessToken(): Promise<string | null> {
  const client = getSupabaseClient();
  if (!client) return null;
  const { data } = await client.auth.getSession();
  return data.session?.access_token ?? null;
}

export async function apiRequest<T>(
  path: string,
  init?: RequestInit
): Promise<ApiResponse<T>> {
  const url = `${apiConfig.baseUrl}${path}`;
  const token = await getAccessToken();

  const headers: Record<string, string> = {
    "Content-Type": "application/json",
    ...(init?.headers as Record<string, string> | undefined),
  };
  if (token) {
    headers.Authorization = `Bearer ${token}`;
  }

  const res = await fetch(url, {
    ...init,
    headers,
  });

  let data: T;
  try {
    data = (await res.json()) as T;
  } catch {
    data = undefined as unknown as T;
  }

  return { data, ok: res.ok, status: res.status };
}