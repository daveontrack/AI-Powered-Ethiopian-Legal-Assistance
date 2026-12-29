"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockNotifications } from "@/mocks/data";
import { Badge } from "@/components/ui/badge";

export default function NotificationsPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Notifications (mock)</h1>
        {mockNotifications.map((n) => (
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