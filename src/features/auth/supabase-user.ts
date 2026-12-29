import type { User } from "@supabase/supabase-js";
import type { AuthUser, UserRole } from "./types";

const ROLES: readonly UserRole[] = ["public", "lawyer_pending", "lawyer", "admin", "super_admin"];

/**
 * Reads the platform role from `app_metadata`, which only server-side administration
 * can change. `user_metadata` is user-editable and is not used for roles.
 */
export function roleFromAppMetadata(appMetadata: unknown): UserRole {
  if (!appMetadata || typeof appMetadata !== "object") {
    return "public";
  }

  const record = appMetadata as Record<string, unknown>;
  const raw = record.role ?? record.user_role;

  return typeof raw === "string" && (ROLES as readonly string[]).includes(raw)
    ? (raw as UserRole)
    : "public";
}

/** Maps a Supabase user to the UI user model. */
export function mapSupabaseUser(user: User): AuthUser {
  const role = roleFromAppMetadata(user.app_metadata);
  const metadata = (user.user_metadata ?? {}) as Record<string, unknown>;
  const name =
    typeof metadata.name === "string"
      ? metadata.name
      : typeof metadata.full_name === "string"
        ? metadata.full_name
        : (user.email?.split("@")[0] ?? "User");

  return {
    id: user.id,
    email: user.email ?? "",
    name,
    role,
    mfaEnabled: role === "admin" || role === "super_admin" || role === "lawyer",
    licenceVerified: role === "lawyer",
  };
}
