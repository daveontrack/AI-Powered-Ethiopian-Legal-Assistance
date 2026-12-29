"use client";

import { Protected } from "@/features/auth/protected";
import { mockCases } from "@/mocks/cases";
import { Card, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";

export default function ArchivedCasesPage() {
  const archived = mockCases.filter((c) => c.status === "archived");
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Archived cases (mock)</h1>
        {archived.length === 0 ? (
          <p className="text-muted-foreground">No archived cases (mock).</p>
        ) : (
          archived.map((c) => (
            <Card key={c.id}>
              <CardContent className="flex items-center justify-between py-4">
                <span>{c.title}</span>
                <Badge variant="outline">{c.status}</Badge>
              </CardContent>
            </Card>
          ))
        )}
      </div>
    </Protected>
  );
}