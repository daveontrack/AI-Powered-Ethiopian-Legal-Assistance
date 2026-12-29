"use client";

import * as React from "react";
import { getSupabaseClient } from "@/lib/supabase/client";
import { mapSupabaseUser } from "./supabase-user";
import type { AuthSession, AuthUser, RegisterResult, UserRole } from "./types";

const STORAGE_KEY = "mock_auth_session";

interface AuthContextValue {
  user: AuthUser | null;
  isLoading: boolean;
  isMockMode: boolean;
  signIn: (email: string, password: string) => Promise<AuthUser>;
  register: (email: string, password: string, role: UserRole) => Promise<RegisterResult>;
  requestPasswordReset: (email: string) => Promise<void>;
  updatePassword: (password: string) => Promise<void>;
  signOut: () => void;
}

function currentLocaleSegment(): string {
  const segment = window.location.pathname.split("/")[1];
  return segment === "am" || segment === "om" || segment === "en" ? segment : "en";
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
  const [user, setUser] = React.useState<AuthUser | null>(null);
  const [isLoading, setIsLoading] = React.useState(true);

  // Mock mode is the default. Supabase Auth is used only when mocks are off
  // and both public Supabase settings exist.
  const supabase = process.env.NEXT_PUBLIC_USE_MOCKS === "false" ? getSupabaseClient() : null;
  const isMockMode = supabase === null;

  React.useEffect(() => {
    if (supabase) {
      let active = true;

      void supabase.auth.getSession().then(({ data }) => {
        if (!active) return;
        setUser(data.session?.user ? mapSupabaseUser(data.session.user) : null);
        setIsLoading(false);
      });

      const { data: subscription } = supabase.auth.onAuthStateChange((_event, session) => {
        setUser(session?.user ? mapSupabaseUser(session.user) : null);
      });

      return () => {
        active = false;
        subscription.subscription.unsubscribe();
      };
    }

    try {
      const raw = window.localStorage.getItem(STORAGE_KEY);
      if (raw) {
        const session: AuthSession = JSON.parse(raw);
        // eslint-disable-next-line react-hooks/set-state-in-effect
        setUser(session.user);
      }
    } catch {
      // ignore
    }
    setIsLoading(false);
    return undefined;
  }, [supabase]);

  const signIn = React.useCallback(
    async (email: string, password: string) => {
      if (supabase) {
        const { data, error } = await supabase.auth.signInWithPassword({ email, password });
        if (error) {
          throw new Error(error.message);
        }
        if (!data.user) {
          throw new Error("Sign-in failed. Check your email and password.");
        }
        const u = mapSupabaseUser(data.user);
        setUser(u);
        return u;
      }

      // MOCK: no real credential check.
      const role: UserRole = DEMO_ACCOUNTS[email.toLowerCase()] ?? "public";
      const u = makeMockUser(email, role);
      const session: AuthSession = { user: u, token: "mock-token" };
      window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
      setUser(u);
      return u;
    },
    [supabase]
  );

  const register = React.useCallback(
    async (email: string, password: string, role: UserRole) => {
      if (supabase) {
        const { data, error } = await supabase.auth.signUp({
          email,
          password,
          options: { data: { requested_role: role } },
        });
        if (error) {
          throw new Error(error.message);
        }
        if (!data.user) {
          throw new Error("Registration failed. Try again.");
        }
        const u = mapSupabaseUser(data.user);
        // A session is missing when email confirmation is required.
        setUser(data.session ? u : null);
        return { user: u, requiresEmailConfirmation: !data.session };
      }

      const u = makeMockUser(email, role === "lawyer" ? "lawyer_pending" : role);
      const session: AuthSession = { user: u, token: "mock-token" };
      window.localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
      setUser(u);
      return { user: u, requiresEmailConfirmation: false };
    },
    [supabase]
  );

  const requestPasswordReset = React.useCallback(
    async (email: string) => {
      if (supabase) {
        const redirectTo = `${window.location.origin}/${currentLocaleSegment()}/auth/reset-password`;
        const { error } = await supabase.auth.resetPasswordForEmail(email, { redirectTo });
        if (error) {
          throw new Error(error.message);
        }
        return;
      }

      // MOCK: no email is sent.
      await new Promise((resolve) => setTimeout(resolve, 300));
    },
    [supabase]
  );

  const updatePassword = React.useCallback(
    async (password: string) => {
      if (supabase) {
        const { error } = await supabase.auth.updateUser({ password });
        if (error) {
          throw new Error(error.message);
        }
        return;
      }

      // MOCK: no password is stored.
      await new Promise((resolve) => setTimeout(resolve, 300));
    },
    [supabase]
  );

  const signOut = React.useCallback(() => {
    if (supabase) {
      void supabase.auth.signOut();
    }
    window.localStorage.removeItem(STORAGE_KEY);
    setUser(null);
  }, [supabase]);

  return (
    <AuthContext.Provider
      value={{ user, isLoading, isMockMode, signIn, register, requestPasswordReset, updatePassword, signOut }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const ctx = React.useContext(AuthContext);
  if (!ctx) throw new Error("useAuth must be used within AuthProvider");
  return ctx;
}
