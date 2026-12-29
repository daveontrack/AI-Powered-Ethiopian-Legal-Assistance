"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Textarea } from "@/components/ui/textarea";
import { Label } from "@/components/ui/label";

export default function CaseDevelopmentPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Case Development (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>Start or continue a case</CardTitle>
            <CardDescription>Combine facts, law, evidence and drafting with AI assistance (mock).</CardDescription>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="facts">Case facts</Label>
              <Textarea id="facts" placeholder="Describe the case facts..." />
            </div>
            <Button>Run case development (mock)</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}