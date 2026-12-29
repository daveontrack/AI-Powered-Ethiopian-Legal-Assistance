"use client";

import { useTranslations } from "next-intl";
import { Link } from "@/i18n/navigation";
import { Header } from "./header";
import { Button } from "@/components/ui/button";

export function PublicLayout({ children }: { children: React.ReactNode }) {
  const t = useTranslations("nav");

  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <div className="flex flex-1 flex-col">
        <nav className="border-b bg-muted/20 px-4 py-2">
          <div className="container mx-auto flex gap-2">
            <Button asChild variant="ghost" size="sm">
              <Link href="/public-chat">{t("publicChat")}</Link>
            </Button>
          </div>
        </nav>
        <main className="container mx-auto flex-1 px-4 py-6">{children}</main>
      </div>
    </div>
  );
}