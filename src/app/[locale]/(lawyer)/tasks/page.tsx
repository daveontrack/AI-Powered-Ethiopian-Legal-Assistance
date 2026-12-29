"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { mockTasks } from "@/mocks/data";

export default function TasksPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Tasks & deadlines (mock)</h1>
          <Button>New task</Button>
        </div>

        {mockTasks.map((t) => (
          <Card key={t.id}>
            <CardHeader>
              <CardTitle className="text-lg">{t.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>Due: {t.due}</span>
              <Badge variant={t.status === "overdue" ? "destructive" : "secondary"}>
                {t.status}
              </Badge>
            </CardContent>
          </Card>
        ))}

        <Card>
          <CardHeader>
            <CardTitle>Reminder settings (mock)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Reminder lead time (hours)</Label>
              <Input type="number" defaultValue={24} />
            </div>
            <Button size="sm">Save (mock)</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}