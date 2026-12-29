import { describe, it, expect } from "vitest";
import { canAccess } from "./types";
import { roleFromAppMetadata, mapSupabaseUser } from "./supabase-user";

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

describe("roleFromAppMetadata", () => {
  it("reads the role from app_metadata", () => {
    expect(roleFromAppMetadata({ role: "lawyer" })).toBe("lawyer");
  });
  it("accepts user_role as an alias", () => {
    expect(roleFromAppMetadata({ user_role: "admin" })).toBe("admin");
  });
  it("falls back to public for unknown roles", () => {
    expect(roleFromAppMetadata({ role: "owner" })).toBe("public");
  });
  it("falls back to public for missing or invalid metadata", () => {
    expect(roleFromAppMetadata(undefined)).toBe("public");
    expect(roleFromAppMetadata("lawyer")).toBe("public");
    expect(roleFromAppMetadata({ role: 42 })).toBe("public");
  });
});

describe("mapSupabaseUser", () => {
  it("maps id, email, name and role", () => {
    const user = {
      id: "8a1b0f6a-0000-4000-8000-000000000001",
      email: "lawyer@example.com",
      app_metadata: { role: "lawyer" },
      user_metadata: { name: "Abebe" },
    };

    const mapped = mapSupabaseUser(user as never);

    expect(mapped.id).toBe(user.id);
    expect(mapped.email).toBe("lawyer@example.com");
    expect(mapped.name).toBe("Abebe");
    expect(mapped.role).toBe("lawyer");
    expect(mapped.licenceVerified).toBe(true);
  });
});
