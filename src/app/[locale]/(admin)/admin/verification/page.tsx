"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { mockPendingVerifications } from "@/mocks/data";
import { Badge } from "@/components/ui/badge";

export default function AdminVerificationPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Licence verification (mock)</h1>
        {mockPendingVerifications.map((v) => (
          <Card key={v.id}>
            <CardHeader>
              <CardTitle className="text-lg">{v.applicant}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>Licence: {v.licenceNumber} · Submitted {v.submittedAt}</span>
              <div className="flex gap-2">
                <Badge variant="outline">{v.status}</Badge>
                <Button size="sm">Approve</Button>
                <Button size="sm" variant="destructive">
                  Reject
                </Button>
              </div>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}