"use client";

import { useLocale } from "next-intl";
import { useRouter, usePathname } from "@/i18n/navigation";
import { routing } from "@/i18n/routing";
import { Button } from "@/components/ui/button";

const labels: Record<string, string> = {
  en: "English",
  am: "አማርኛ",
  om: "Afaan Oromoo",
};

export function LanguageSwitcher() {
  const locale = useLocale();
  const router = useRouter();
  const pathname = usePathname();

  return (
    <div className="flex items-center gap-1">
      {routing.locales.map((l) => (
        <Button
          key={l}
          variant={l === locale ? "default" : "ghost"}
          size="sm"
          onClick={() => router.replace(pathname, { locale: l })}
          aria-label={`Switch language to ${labels[l]}`}
        >
          {labels[l]}
        </Button>
      ))}
    </div>
  );
}