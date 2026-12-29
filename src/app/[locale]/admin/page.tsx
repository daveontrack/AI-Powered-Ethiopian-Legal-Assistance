"use client";

import { useTranslations } from "next-intl";
import { Protected } from "@/features/auth/protected";
import { Header } from "@/components/layout/header";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";

export default function AdminPage() {
  const t = useTranslations("admin");

  return (
    <Protected roles={["admin", "super_admin"]}>
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="container mx-auto flex-1 px-4 py-8">
        <h1 className="mb-2 text-2xl font-bold">{t("title")}</h1>
        <p className="mb-6 text-sm text-muted-foreground">{t("webOnly")}</p>
        <div className="grid gap-4 md:grid-cols-3">
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">Users & Verification</CardTitle>
              <CardDescription>Mock</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">Pending lawyer verifications (mock).</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">Legal Library</CardTitle>
              <CardDescription>Mock</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">Library management (mock).</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-lg">Platform Settings</CardTitle>
              <CardDescription>Mock</CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-sm text-muted-foreground">AI & platform config (mock).</p>
            </CardContent>
          </Card>
        </div>
      </main>
    </div>
    </Protected>
  );
}