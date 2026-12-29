export type UserRole = "public" | "lawyer_pending" | "lawyer" | "admin" | "super_admin";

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