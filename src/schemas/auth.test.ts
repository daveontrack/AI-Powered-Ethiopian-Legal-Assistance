import { describe, it, expect } from "vitest";
import { signInSchema, publicRegisterSchema } from "./auth";

describe("signInSchema", () => {
  it("accepts valid input", () => {
    expect(signInSchema.safeParse({ email: "a@b.com", password: "x" }).success).toBe(true);
  });
  it("rejects invalid email", () => {
    expect(signInSchema.safeParse({ email: "nope", password: "x" }).success).toBe(false);
  });
  it("rejects empty password", () => {
    expect(signInSchema.safeParse({ email: "a@b.com", password: "" }).success).toBe(false);
  });
});

describe("publicRegisterSchema", () => {
  it("accepts valid input", () => {
    expect(
      publicRegisterSchema.safeParse({
        email: "a@b.com",
        password: "123456789012",
        ageConfirm: true,
        terms: true,
      }).success
    ).toBe(true);
  });
  it("rejects short password", () => {
    expect(
      publicRegisterSchema.safeParse({
        email: "a@b.com",
        password: "short",
        ageConfirm: true,
        terms: true,
      }).success
    ).toBe(false);
  });
  it("rejects missing age confirmation", () => {
    expect(
      publicRegisterSchema.safeParse({
        email: "a@b.com",
        password: "123456789012",
        ageConfirm: false,
        terms: true,
      }).success
    ).toBe(false);
  });
});