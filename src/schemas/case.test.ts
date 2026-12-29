import { describe, it, expect } from "vitest";
import { caseFormSchema } from "./case";

describe("caseFormSchema", () => {
  it("accepts valid case", () => {
    const res = caseFormSchema.safeParse({
      title: "Test case",
      clientName: "Client",
      side: "plaintiff",
      legalAreas: ["Civil"],
      jurisdiction: "federal",
      stage: "Pleading",
      status: "open",
    });
    expect(res.success).toBe(true);
  });
  it("rejects missing title", () => {
    const res = caseFormSchema.safeParse({
      title: "",
      clientName: "Client",
      side: "plaintiff",
      legalAreas: ["Civil"],
      jurisdiction: "federal",
      stage: "Pleading",
      status: "open",
    });
    expect(res.success).toBe(false);
  });
  it("requires at least one legal area", () => {
    const res = caseFormSchema.safeParse({
      title: "Test",
      clientName: "Client",
      side: "plaintiff",
      legalAreas: [],
      jurisdiction: "federal",
      stage: "Pleading",
      status: "open",
    });
    expect(res.success).toBe(false);
  });
});