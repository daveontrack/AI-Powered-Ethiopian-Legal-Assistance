import type { LegalCase } from "@/types/case";
import { mockCases } from "@/mocks/cases";

// MOCK: replace with real API call when backend is available.
export async function listCases(): Promise<LegalCase[]> {
  await new Promise((r) => setTimeout(r, 200));
  return mockCases;
}

export async function getCase(id: string): Promise<LegalCase | null> {
  await new Promise((r) => setTimeout(r, 100));
  return mockCases.find((c) => c.id === id) ?? null;
}