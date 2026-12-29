"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";

export default function AdminConfigPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Platform configuration (mock)</h1>
        <Card>
          <CardHeader>
            <CardTitle>AI & limits</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label htmlFor="limit">Daily public message limit</Label>
              <Input id="limit" type="number" defaultValue={20} />
            </div>
            <Button>Save (mock)</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}