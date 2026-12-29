"use client";

import { useParams } from "next/navigation";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockCases } from "@/mocks/cases";

export default function CaseDetailPage() {
  const params = useParams();
  const id = params?.id as string;
  const c = mockCases.find((x) => x.id === id);
  if (!c) {
    return (
      <Protected roles={["lawyer", "admin", "super_admin"]}>
        <p>Case not found (mock).</p>
      </Protected>
    );
  }
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">{c.title}</h1>
        <Card>
          <CardHeader>
            <CardTitle>Details</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2 text-sm">
            <p>Client: {c.clientName}</p>
            <p>Legal area: {c.legalArea}</p>
            <p>Jurisdiction: {c.jurisdiction}</p>
            <p>Stage: {c.stage}</p>
            <p>Status: {c.status}</p>
            <p>Side: {c.side}</p>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}