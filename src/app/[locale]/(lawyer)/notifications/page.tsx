"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { listNotifications } from "@/services/notifications.service";
import { useEffect, useState } from "react";
import { Badge } from "@/components/ui/badge";

export default function NotificationsPage() {
  const [notifications, setNotifications] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listNotifications();
      if (active) {
        setNotifications(data);
        setLoading(false);
      }
    })();
    return () => { active = false; };
  }, []);

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Notifications (mock)</h1>
        {notifications.map((n) => (
          <Card key={n.id}>
            <CardHeader>
              <CardTitle className="text-lg">{n.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>{n.body}</span>
              <Badge variant={n.read ? "outline" : "default"}>
                {n.read ? "read" : "unread"}
              </Badge>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}