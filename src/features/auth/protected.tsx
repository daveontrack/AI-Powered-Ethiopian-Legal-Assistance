"use client";

import { useAuth } from "./auth-context";
import type { UserRole } from "./types";
import { useRouter } from "next/navigation";
import { useEffect } from "react";
import { LoadingState } from "@/components/shared/loading-state";

export function Protected({
  children,
  roles,
}: {
  children: React.ReactNode;
  roles?: UserRole[];
}) {
  const { user, isLoading } = useAuth();
  const router = useRouter();

  useEffect(() => {
    if (isLoading) return;
    if (!user) {
      router.replace("/en/auth/sign-in");
      return;
    }
    if (roles && !roles.includes(user.role)) {
      router.replace("/en");
    }
  }, [user, isLoading, roles, router]);

  if (isLoading) return <LoadingState label="Checking session..." />;
  if (!user) return null;
  if (roles && !roles.includes(user.role)) return null;
  return <>{children}</>;
}