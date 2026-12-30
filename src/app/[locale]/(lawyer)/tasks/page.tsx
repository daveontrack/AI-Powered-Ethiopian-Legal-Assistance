"use client";

import { useEffect, useState } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { listTasks } from "@/services/tasks.service";

export default function TasksPage() {
  const [tasks, setTasks] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listTasks();
      if (active) {
        setTasks(data);
        setLoading(false);
      }
    })();
    return () => {
      active = false;
    };
  }, []);

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Tasks & deadlines</h1>
          <Button>New task</Button>
        </div>

        {loading && <p>Loading tasks...</p>}

        {tasks.map((t) => (
          <Card key={t.id}>
            <CardHeader>
              <CardTitle className="text-lg">{t.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>Due: {t.dueAt ?? "-"}</span>
              <Badge variant={t.status === "overdue" ? "destructive" : "secondary"}>
                {t.status}
              </Badge>
            </CardContent>
          </Card>
        ))}

        <Card>
          <CardHeader>
            <CardTitle>Reminder settings</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Reminder lead time (hours)</Label>
              <Input type="number" defaultValue={24} />
            </div>
            <Button size="sm">Save</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}
