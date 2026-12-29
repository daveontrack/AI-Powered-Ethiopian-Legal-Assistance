"use client";

import { Protected } from "@/features/auth/protected";
import { useRouter } from "next/navigation";
import { useLocale } from "next-intl";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { CaseForm } from "@/components/cases/case-form";
import type { CaseFormValues } from "@/schemas/case";

export default function NewCasePage() {
  const router = useRouter();
  const locale = useLocale();

  function handleSubmit(values: CaseFormValues) {
    // MOCK: no persistence.
    console.log("create case (mock)", values);
    router.push(`/${locale}/cases`);
  }

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Create case (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>Case details</CardTitle>
          </CardHeader>
          <CardContent>
            <CaseForm onSubmit={handleSubmit} submitLabel="Create case" />
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}