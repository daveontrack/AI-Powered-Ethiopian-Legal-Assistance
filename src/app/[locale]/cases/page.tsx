"use client";

import { Protected } from "@/features/auth/protected";
import { useQuery } from "@tanstack/react-query";
import { useTranslations } from "next-intl";
import { Header } from "@/components/layout/header";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { listCases } from "@/services/cases.service";
import { Badge } from "@/components/ui/badge";

export default function CasesPage() {
  const t = useTranslations("nav");
  const { data, isLoading, isError, refetch } = useQuery({
    queryKey: ["cases"],
    queryFn: listCases,
  });

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="container mx-auto flex-1 px-4 py-8">
        <div className="mb-6 flex items-center justify-between">
          <h1 className="text-2xl font-bold">{t("cases")}</h1>
          <Button onClick={() => refetch()}>Refresh</Button>
        </div>

        {isLoading && <p className="text-muted-foreground">Loading...</p>}
        {isError && <p className="text-destructive">Failed to load cases.</p>}

        <div className="grid gap-4 md:grid-cols-2 lg:grid-cols-3">
          {data?.map((c) => (
            <Card key={c.id}>
              <CardHeader>
                <CardTitle className="text-lg">{c.title}</CardTitle>
                <CardDescription>{c.clientName}</CardDescription>
              </CardHeader>
              <CardContent>
                <div className="flex flex-wrap gap-2 text-sm">
                  <Badge variant="secondary">{c.legalArea}</Badge>
                  <Badge variant="outline">{c.jurisdiction}</Badge>
                  <Badge>{c.status}</Badge>
                </div>
                <p className="mt-3 text-sm text-muted-foreground">
                  Stage: {c.stage}
                  {c.nextHearing ? ` · Next hearing: ${c.nextHearing}` : ""}
                </p>
              </CardContent>
            </Card>
          ))}
        </div>
      </main>
    </div>
    </Protected>
  );
}