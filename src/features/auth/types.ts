export type UserRole = "public" | "lawyer_pending" | "lawyer" | "admin" | "super_admin";

export function canAccess(role: UserRole, allowed?: UserRole[]): boolean {
  if (!allowed || allowed.length === 0) return true;
  return allowed.includes(role);
}

export interface AuthUser {
  id: string;
  email: string;
  name: string;
  role: UserRole;
  mfaEnabled: boolean;
  licenceVerified: boolean;
}

export interface AuthSession {
  user: AuthUser;
  token: string; // mock token only
}

export interface RegisterResult {
  user: AuthUser;
  /** True when Supabase sends a confirmation email and no session exists yet. */
  requiresEmailConfirmation: boolean;
}