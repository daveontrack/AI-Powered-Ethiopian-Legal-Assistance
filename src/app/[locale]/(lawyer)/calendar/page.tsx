"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockAppointments } from "@/mocks/data";

export default function CalendarPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Calendar (mock)</h1>
        <p className="text-sm text-muted-foreground">
          Supports Ethiopian and Gregorian calendars (mock display).
        </p>
        <Card>
          <CardHeader>
            <CardTitle>Upcoming</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2 text-sm">
            {mockAppointments.map((a) => (
              <div key={a.id} className="flex justify-between">
                <span>{a.title}</span>
                <span className="text-muted-foreground">{a.date}</span>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}