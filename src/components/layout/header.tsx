import { Link } from "@/i18n/navigation";
import { useTranslations } from "next-intl";
import { LanguageSwitcher } from "./language-switcher";
import { Button } from "@/components/ui/button";

export function Header() {
  const t = useTranslations("nav");
  const tApp = useTranslations("app");

  return (
    <header className="sticky top-0 z-40 w-full border-b bg-background/95 backdrop-blur">
      <div className="container mx-auto flex h-16 items-center justify-between px-4">
        <Link href="/" className="flex items-center gap-2 font-semibold">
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
        </nav>
        <LanguageSwitcher />
      </div>
    </header>
  );
}