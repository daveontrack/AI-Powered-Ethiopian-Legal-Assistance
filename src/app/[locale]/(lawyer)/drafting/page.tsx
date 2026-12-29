"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { mockDrafts } from "@/mocks/data";

export default function DraftingPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Legal Document Drafting (mock)</h1>
          <Button>New draft</Button>
        </div>
        {mockDrafts.map((d) => (
          <Card key={d.id}>
            <CardHeader>
              <CardTitle className="text-lg">{d.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>Case: {d.caseId}</span>
              <Badge variant="outline">{d.status}</Badge>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}