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

export async function apiRequest<T>(
  path: string,
  init?: RequestInit
): Promise<ApiResponse<T>> {
  const url = `${apiConfig.baseUrl}${path}`;
  const res = await fetch(url, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      ...(init?.headers ?? {}),
    },
  });

  let data: T;
  try {
    data = (await res.json()) as T;
  } catch {
    data = undefined as unknown as T;
  }

  return { data, ok: res.ok, status: res.status };
}