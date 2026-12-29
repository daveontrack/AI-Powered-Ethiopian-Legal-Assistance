"use client";

import * as React from "react";
import type { AuthSession, AuthUser, UserRole } from "./types";

const STORAGE_KEY = "mock_auth_session";

interface AuthContextValue {
  user: AuthUser | null;
  isLoading: boolean;
  signIn: (email: string, password: string) => Promise<AuthUser>;
  register: (email: string, password: string, role: UserRole) => Promise<AuthUser>;
  signOut: () => void;
}

const AuthContext = React.createContext<AuthContextValue | undefined>(undefined);

function makeMockUser(email: string, role: UserRole): AuthUser {
  return {
    id: `mock-${role}-${email}`,
    email,
    name: email.split("@")[0] || "User",
    role,
    mfaEnabled: role === "admin" || role === "super_admin" || role === "lawyer",
    licenceVerified: role === "lawyer",
  };
}

// Demo accounts for development (synthetic).
const DEMO_ACCOUNTS: Record<string, UserRole> = {
  "lawyer@example.com": "lawyer",
  "pending@example.com": "lawyer_pending",
  "admin@example.com": "admin",
  "superadmin@example.com": "super_admin",
};

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [user, setUser] = React.useState<AuthUser | null>(() => {
    if (typeof window === "undefined") return null;
    try {
      const raw = window.localStorage.getItem(STORAGE_KEY);
      if (raw) {
        const session: AuthSession = JSON.parse(raw);
        return session.user;
      }
    } catch {
      // ignore
    }
    return null;
  });
  const [isLoading, setIsLoading] = React.useState(true);

  React.useEffect(() => {
    // eslint-disable-next-line react-hooks/set-state-in-effect
    setIsLoading(false);
  }, []);

  const signIn = React.useCallback(async (email: string, _password: string) => {
    void _password;
    // MOCK: no real credential check.
    const role: UserRole = DEMO_ACCOUNTS[email.toLowerCase()] ?? "public";
    const u = makeMockUser(email, role);
    const session: AuthSession = { user: u, token: "mock-token" };
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    setUser(u);
    return u;
  }, []);

  const register = React.useCallback(async (email: string, _password: string, role: UserRole) => {
    void _password;
    const u = makeMockUser(email, role === "lawyer" ? "lawyer_pending" : role);
    const session: AuthSession = { user: u, token: "mock-token" };
    window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    setUser(u);
    return u;
  }, []);

  const signOut = React.useCallback(() => {
    window.localStorage.removeItem(STORAGE_KEY);
    setUser(null);
  }, []);

  return (
    <AuthContext.Provider value={{ user, isLoading, signIn, register, signOut }}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = React.useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}