"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockEvidence } from "@/mocks/data";

export default function EvidencePage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Evidence & Witness Analysis (mock)</h1>
        {mockEvidence.map((e) => (
          <Card key={e.id}>
            <CardHeader>
              <CardTitle className="text-lg">{e.title}</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Case: {e.caseId} · Type: {e.type}
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}