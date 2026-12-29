"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";

export default function AdminReportsPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Reports (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>Usage summary</CardTitle>
          </CardHeader>
          <CardContent className="text-sm text-muted-foreground">
            Total users: 120 (mock) · Active lawyers: 15 (mock) · Daily public messages: 340 (mock)
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}