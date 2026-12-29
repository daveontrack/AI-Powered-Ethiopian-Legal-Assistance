"use client";

import { useTranslations } from "next-intl";
import { Link } from "@/i18n/navigation";
import { useAuth } from "@/features/auth/auth-context";
import { LanguageSwitcher } from "./language-switcher";
import { apiConfig } from "@/lib/api/client";
import { Button } from "@/components/ui/button";
import Image from "next/image";

export function Header() {
  const t = useTranslations("nav");
  const tApp = useTranslations("app");
  const tAuth = useTranslations("auth");
  const { user, signOut } = useAuth();

  return (
    <header className="sticky top-0 z-40 w-full border-b bg-background/95 backdrop-blur">
      <a href="#main-content" className="sr-only focus:not-sr-only focus:absolute focus:left-2 focus:top-2 focus:z-50 focus:rounded focus:bg-background focus:px-3 focus:py-2 focus:text-sm">
        Skip to content
      </a>
      <div className="container mx-auto flex h-16 items-center justify-between px-4">
        <Link href="/" className="flex items-center gap-2 font-semibold">
          <Image src="/img1.png" alt="" width={32} height={32} className="rounded-full" />
          <span className="text-lg">{tApp("name")}</span>
        </Link>
        <nav className="hidden items-center gap-2 md:flex">
          <Button asChild variant="ghost" size="sm">
            <Link href="/">{t("dashboard")}</Link>
          </Button>
          <Button asChild variant="ghost" size="sm">
            <Link href="/cases">{t("cases")}</Link>
          </Button>
          <Button asChild variant="ghost" size="sm">
            <Link href="/public-chat">{t("publicChat")}</Link>
          </Button>
          {user ? (
            <Button variant="ghost" size="sm" onClick={signOut}>
              {tAuth("signOut")}
            </Button>
          ) : (
            <Button asChild variant="default" size="sm">
              <Link href="/auth/sign-in">{tAuth("signIn")}</Link>
            </Button>
          )}
        </nav>
        {apiConfig.useMocks && (
          <span className="rounded bg-amber-100 px-2 py-1 text-xs text-amber-800">Mock mode</span>
        )}
        <LanguageSwitcher />
      </div>
    </header>
  );
}