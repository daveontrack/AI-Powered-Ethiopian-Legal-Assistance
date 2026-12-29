"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function SubscriptionPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Subscription (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>Current plan: Free tier</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4 text-sm">
            <p>Cases used: 2 / 5</p>
            <p>Renewal date: 2027-01-01 (mock)</p>
            <Button>Upgrade plan (mock)</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}