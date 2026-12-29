"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockAuditLogs } from "@/mocks/data";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

export default function AdminReportsPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Reports & audit (mock)</h1>
        <p className="text-sm text-muted-foreground">
          Aggregate only. No document contents or private case information.
        </p>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Usage reports</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Daily active users, messages, searches (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Error reports</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Error counts and types (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>AI cost reports</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Token usage and cost (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Response time reports</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Latency percentiles (mock).
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Audit events</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="overflow-x-auto"><Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Actor</TableHead>
                  <TableHead>Action</TableHead>
                  <TableHead>Target</TableHead>
                  <TableHead>When</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {mockAuditLogs.map((a) => (
                  <TableRow key={a.id}>
                    <TableCell>{a.actor}</TableCell>
                    <TableCell>{a.action}</TableCell>
                    <TableCell>{a.target}</TableCell>
                    <TableCell>{a.at}</TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table></div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Security events (mock)</CardTitle>
          </CardHeader>
          <CardContent className="text-sm text-muted-foreground">
            Failed logins, suspicious activity (mock).
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}