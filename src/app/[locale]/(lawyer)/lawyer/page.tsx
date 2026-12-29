"use client";

import { useTranslations } from "next-intl";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Link } from "@/i18n/navigation";

export default function LawyerPage() {
  const t = useTranslations("lawyer");
  const tNav = useTranslations("nav");

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div>
        <h1 className="mb-6 text-2xl font-bold">{t("workspace")}</h1>
        <p className="mb-6 text-sm text-muted-foreground">{t("verifiedOnly")}</p>
        <div className="grid gap-4 md:grid-cols-3">
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">{tNav("cases")}</CardTitle>
            </CardHeader>
            <CardContent>
              <Button asChild variant="outline">
                <Link href="/cases">Open</Link>
              </Button>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">{tNav("caseDevelopment")}</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">
                Case Development (mock) — combine facts, law, evidence and drafting.
              </p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">{tNav("dashboard")}</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">Dashboard (mock).</p>
            </CardContent>
          </Card>
        </div>
      </div>
    </Protected>
  );
}