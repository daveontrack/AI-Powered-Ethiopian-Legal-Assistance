"use client";

import Image from "next/image";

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

const recentActivity = [
  { id: "a1", text: "Case case-001 updated", at: "2026-12-28" },
  { id: "a2", text: "Document uploaded to case-002", at: "2026-12-27" },
];

const deadlines = [
  { id: "dl1", title: "File appeal memo", date: "2027-01-05" },
  { id: "dl2", title: "Submit evidence", date: "2027-01-12" },
];

export default function LawyerDashboardPage() {
  const tNav = useTranslations("nav");

  const totalCases = mockCases.length;
  const activeCases = mockCases.filter((c) => c.status === "open" || c.status === "in_progress").length;
  const closedCases = mockCases.filter((c) => c.status === "closed").length;
  const courtAppts = mockAppointments.filter((a) => a.type === "court");
  const lawyerAppts = mockAppointments.filter((a) => a.type === "client");

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">{tNav("dashboard")}</h1>
        <div className="flex justify-center">
          <Image src="/img5.png" alt="Lady Justice" width={120} height={216} className="rounded-lg object-contain opacity-80" />
        </div>

        <div className="grid gap-4 md:grid-cols-4">
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Total cases</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">{totalCases}</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Active cases</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">{activeCases}</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Closed cases</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">{closedCases}</p>
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle className="text-sm">Pending tasks</CardTitle>
            </CardHeader>
            <CardContent>
              <p className="text-2xl font-bold">
                {mockTasks.filter((t) => t.status === "open").length}
              </p>
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Upcoming court appointments</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {courtAppts.length === 0 ? (
                <p className="text-muted-foreground">None (mock).</p>
              ) : (
                courtAppts.map((a) => (
                  <div key={a.id} className="flex justify-between">
                    <span>{a.title}</span>
                    <Badge variant="outline">{a.date}</Badge>
                  </div>
                ))
              )}
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Upcoming lawyer appointments</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {lawyerAppts.length === 0 ? (
                <p className="text-muted-foreground">None (mock).</p>
              ) : (
                lawyerAppts.map((a) => (
                  <div key={a.id} className="flex justify-between">
                    <span>{a.title}</span>
                    <Badge variant="outline">{a.date}</Badge>
                  </div>
                ))
              )}
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Upcoming deadlines</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {deadlines.map((d) => (
                <div key={d.id} className="flex justify-between">
                  <span>{d.title}</span>
                  <Badge variant="outline">{d.date}</Badge>
                </div>
              ))}
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Recent notifications</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {mockNotifications.map((n) => (
                <div key={n.id} className="flex justify-between">
                  <span>{n.title}</span>
                  <Badge variant={n.read ? "outline" : "default"}>
                    {n.read ? "read" : "unread"}
                  </Badge>
                </div>
              ))}
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Recent case activity</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {recentActivity.map((a) => (
                <div key={a.id} className="flex justify-between">
                  <span>{a.text}</span>
                  <span className="text-muted-foreground">{a.at}</span>
                </div>
              ))}
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Subscription status</CardTitle>
            </CardHeader>
            <CardContent className="text-sm">
              <p>Plan: Free tier (mock)</p>
              <p>Cases used: 2 / 5</p>
              <p>AI usage overview: 42 requests this month (mock)</p>
            </CardContent>
          </Card>
        </div>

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
      </div>
    </Protected>
  );
}