import { describe, it, expect } from "vitest";
import en from "../../messages/en.json";
import am from "../../messages/am.json";
import om from "../../messages/om.json";

function collectKeys(obj: Record<string, unknown>, prefix = ""): string[] {
  const keys: string[] = [];
  for (const k of Object.keys(obj)) {
    const path = prefix ? `${prefix}.${k}` : k;
    const val = obj[k];
    if (val && typeof val === "object" && !Array.isArray(val)) {
      keys.push(...collectKeys(val as Record<string, unknown>, path));
    } else {
      keys.push(path);
    }
  }
  return keys;
}

describe("translation keys", () => {
  const enKeys = collectKeys(en).sort();
  const amKeys = collectKeys(am).sort();
  const omKeys = collectKeys(om).sort();

  it("am has same keys as en", () => {
    expect(amKeys).toEqual(enKeys);
  });
  it("om has same keys as en", () => {
    expect(omKeys).toEqual(enKeys);
  });
});