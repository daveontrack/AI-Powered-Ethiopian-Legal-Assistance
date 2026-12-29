import { describe, it, expect } from "vitest";
import { canAccess } from "./types";

describe("canAccess", () => {
  it("allows any role when no restriction", () => {
    expect(canAccess("public")).toBe(true);
  });
  it("allows listed role", () => {
    expect(canAccess("admin", ["admin", "super_admin"])).toBe(true);
  });
  it("denies unlisted role", () => {
    expect(canAccess("public", ["admin", "super_admin"])).toBe(false);
  });
  it("pending lawyer cannot access verified workspace", () => {
    expect(canAccess("lawyer_pending", ["lawyer"])).toBe(false);
  });
});