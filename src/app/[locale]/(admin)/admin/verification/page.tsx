"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { mockPendingVerifications } from "@/mocks/data";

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
            <CardContent className="space-y-3 text-sm">
              <p>Licence: {v.licenceNumber} · Submitted {v.submittedAt}</p>
              <p>Status: <Badge variant="outline">{v.status}</Badge></p>
              <div className="rounded-md border p-2">
                <p className="font-medium">Licence document preview (mock)</p>
                <p className="text-muted-foreground">Document preview placeholder.</p>
              </div>
              <div className="rounded-md border p-2">
                <p className="font-medium">Verification checklist (mock)</p>
                <ul className="list-disc pl-5 text-muted-foreground">
                  <li>Document readable</li>
                  <li>Number matches authority</li>
                  <li>Not expired</li>
                </ul>
              </div>
              <div className="flex flex-wrap gap-2">
                <Button size="sm">Approve</Button>
                <Button size="sm" variant="destructive">Reject</Button>
                <Button size="sm" variant="outline">Request more info</Button>
              </div>
              <p className="text-xs text-muted-foreground">
                Reviewer identity and decision recorded (mock). Verification history available.
              </p>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}