"use client";

import Image from "next/image";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";

const stats = [
  { label: "Total registered users", value: 120 },
  { label: "Public users", value: 95 },
  { label: "Lawyer accounts", value: 15 },
  { label: "Pending licence applications", value: 4 },
  { label: "Approved lawyers", value: 11 },
  { label: "Suspended accounts", value: 2 },
  { label: "Subscription: active", value: 8 },
  { label: "Payment status: ok", value: 8 },
  { label: "Reported chatbot answers", value: 3 },
  { label: "Legal library review queue", value: 2 },
  { label: "System errors (24h)", value: 1 },
];

export default function AdminDashboardPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Administration dashboard (mock)</h1>
        <div className="flex justify-center">
          <Image src="/chatgpt-image.jpg" alt="Administration" width={200} height={200} className="rounded-lg object-contain" />
        </div>
        <p className="text-sm text-muted-foreground">
          Aggregate information only. No private case contents or private chats.
        </p>
        <div className="grid gap-4 md:grid-cols-4">
          {stats.map((s) => (
            <Card key={s.label}>
              <CardHeader>
                <CardTitle className="text-sm">{s.label}</CardTitle>
              </CardHeader>
              <CardContent>
                <p className="text-2xl font-bold">{s.value}</p>
              </CardContent>
            </Card>
          ))}
        </div>
      </div>
    </Protected>
  );
}