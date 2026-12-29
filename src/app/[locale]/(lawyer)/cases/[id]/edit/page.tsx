"use client";

import { useParams } from "next/navigation";
import { useRouter } from "next/navigation";
import { useLocale } from "next-intl";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { CaseForm } from "@/components/cases/case-form";
import { mockCases } from "@/mocks/cases";
import type { CaseFormValues } from "@/schemas/case";

export default function EditCasePage() {
  const params = useParams();
  const id = params?.id as string;
  const router = useRouter();
  const locale = useLocale();
  const c = mockCases.find((x) => x.id === id);

  if (!c) {
    return (
      <Protected roles={["lawyer", "admin", "super_admin"]}>
        <p>Case not found (mock).</p>
      </Protected>
    );
  }

  const defaultValues: Partial<CaseFormValues> = {
    title: c.title,
    clientName: c.clientName,
    side: c.side,
    legalAreas: [c.legalArea],
    jurisdiction: c.jurisdiction,
    stage: c.stage,
    status: c.status,
  };

  function handleSubmit(values: CaseFormValues) {
    console.log("update case (mock)", id, values);
    router.push(`/${locale}/cases/${id}`);
  }

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Edit case (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>Case details</CardTitle>
          </CardHeader>
          <CardContent>
            <CaseForm defaultValues={defaultValues} onSubmit={handleSubmit} submitLabel="Update case" />
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}