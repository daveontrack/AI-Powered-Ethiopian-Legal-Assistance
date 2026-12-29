"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardContent } from "@/components/ui/card";
import { mockAuditLogs } from "@/mocks/data";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

export default function AdminAuditPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Audit (mock)</h1>
        <Card>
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
      </div>
    </Protected>
  );
}