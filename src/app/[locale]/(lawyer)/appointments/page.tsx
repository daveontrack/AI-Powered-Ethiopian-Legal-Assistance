"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { mockAppointments } from "@/mocks/data";
import { Badge } from "@/components/ui/badge";

export default function AppointmentsPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Appointments (mock)</h1>
          <Button>New appointment</Button>
        </div>
        {mockAppointments.map((a) => (
          <Card key={a.id}>
            <CardHeader>
              <CardTitle className="text-lg">{a.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>{a.date}</span>
              <Badge variant="outline">{a.type}</Badge>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}