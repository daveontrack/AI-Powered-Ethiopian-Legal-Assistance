"use client";

import { Protected } from "@/features/auth/protected";
import { useTranslations } from "next-intl";
import {
  Card,
  CardHeader,
  CardTitle,
  CardContent,
} from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { mockTasks, mockAppointments, mockNotifications } from "@/mocks/data";
import { mockCases } from "@/mocks/cases";
import {
  BarChart,
  Bar,
  XAxis,
  YAxis,
  Tooltip,
  ResponsiveContainer,
} from "recharts";

const chartData = [
  { name: "Open", value: 4 },
  { name: "In progress", value: 7 },
  { name: "Closed", value: 3 },
];

export default function LawyerDashboardPage() {
  const tNav = useTranslations("nav");

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">{tNav("dashboard")}</h1>

        <div className="grid gap-4 md:grid-cols-4">
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Active cases</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">{mockCases.filter((c) => c.status !== "closed").length}</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Upcoming hearings</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">{mockAppointments.length}</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Overdue tasks</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">
                {mockTasks.filter((t) => t.status === "overdue").length}
              </p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Unread notifications</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">
                {mockNotifications.filter((n) => !n.read).length}
              </p>
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Case status</CardTitle>
            </CardHeader>
            <CardContent className="h-64">
              <ResponsiveContainer width="100%" height="100%">
                <BarChart data={chartData}>
                  <XAxis dataKey="name" />
                  <YAxis />
                  <Tooltip />
                  <Bar dataKey="value" fill="hsl(var(--primary))" />
                </BarChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Upcoming hearings</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2">
              {mockAppointments.map((a) => (
                <div key={a.id} className="flex items-center justify-between text-sm">
                  <span>{a.title}</span>
                  <Badge variant="outline">{a.date}</Badge>
                </div>
              ))}
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Recent cases</CardTitle>
          </CardHeader>
          <CardContent>
            <ul className="space-y-2 text-sm">
              {mockCases.map((c) => (
                <li key={c.id} className="flex items-center justify-between">
                  <span>{c.title}</span>
                  <Badge>{c.status}</Badge>
                </li>
              ))}
            </ul>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}