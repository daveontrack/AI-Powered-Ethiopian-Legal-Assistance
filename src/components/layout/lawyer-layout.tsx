"use client";

import { useTranslations } from "next-intl";
import { Link, usePathname } from "@/i18n/navigation";
import { Header } from "./header";
import { Button } from "@/components/ui/button";
import { Breadcrumb, BreadcrumbItem, BreadcrumbList, BreadcrumbPage } from "@/components/ui/breadcrumb";
import { useAuth } from "@/features/auth/auth-context";

const navItems = [
  { href: "/lawyer", label: "dashboard" },
  { href: "/cases", label: "cases" },
  { href: "/lawyer/case-development", label: "caseDevelopment" },
  { href: "/documents", label: "documents" },
  { href: "/research", label: "research" },
  { href: "/drafting", label: "drafting" },
  { href: "/evidence", label: "evidence" },
  { href: "/appointments", label: "appointments" },
  { href: "/calendar", label: "calendar" },
  { href: "/contacts", label: "contacts" },
  { href: "/tasks", label: "tasks" },
  { href: "/notifications", label: "notifications" },
  { href: "/subscription", label: "subscription" },
  { href: "/settings", label: "settings" },
];

export function LawyerLayout({ children }: { children: React.ReactNode }) {
  const t = useTranslations("nav");
  const pathname = usePathname();
  const { user } = useAuth();

  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <div className="flex flex-1">
        <aside className="hidden w-60 shrink-0 border-r bg-muted/30 p-4 md:block">
          <nav className="flex flex-col gap-1">
            {navItems.map((item) => (
              <Button
                key={item.href}
                asChild
                variant={pathname === item.href ? "secondary" : "ghost"}
                className="justify-start"
              >
                <Link href={item.href}>{t(item.label as "cases")}</Link>
              </Button>
            ))}
          </nav>
          <div className="mt-4 rounded-md border p-2 text-xs text-muted-foreground">
            Subscription: Free tier (mock)
          </div>
        </aside>
        <main id="main-content" className="flex-1 px-4 py-6">
          <div className="mb-4 flex items-center justify-between">
            <Breadcrumb>
              <BreadcrumbList>
                <BreadcrumbItem>
                  <BreadcrumbPage>{pathname}</BreadcrumbPage>
                </BreadcrumbItem>
              </BreadcrumbList>
            </Breadcrumb>
            <div className="flex items-center gap-2 text-sm">
              <Link href="/notifications" className="underline">
                Notifications
              </Link>
              <span className="text-muted-foreground">{user?.email}</span>
            </div>
          </div>
          <nav className="mb-4 flex gap-2 overflow-x-auto md:hidden">
            {navItems.map((item) => (
              <Button key={item.href} asChild variant="ghost" size="sm">
                <Link href={item.href}>{t(item.label as "cases")}</Link>
              </Button>
            ))}
          </nav>
          {children}
        </main>
      </div>
    </div>
  );
}