"use client";

import Image from "next/image";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { mockLibrarySources } from "@/mocks/data";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";

const states = ["Draft", "In review", "Published", "Withdrawn", "Repealed"];

export default function AdminLibraryPage() {
  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Legal library management (mock)</h1>
        <div className="flex justify-center">
          <Image src="/chatgpt-image.jpg" alt="Legal library" width={120} height={120} className="rounded-lg object-contain" />
        </div>
          <Button>Upload source</Button>
        </div>
        <p className="text-sm text-muted-foreground">
          A source is not published or verified merely because it is uploaded. States: {states.join(", ")}.
        </p>

        <Card>
          <CardContent>
            <div className="overflow-x-auto"><Table>
              <TableHeader>
                <TableRow>
                  <TableHead>Name</TableHead>
                  <TableHead>Jurisdiction</TableHead>
                  <TableHead>Status</TableHead>
                  <TableHead>Verified by</TableHead>
                  <TableHead>Actions</TableHead>
                </TableRow>
              </TableHeader>
              <TableBody>
                {mockLibrarySources.map((s) => (
                  <TableRow key={s.id}>
                    <TableCell>{s.name}</TableCell>
                    <TableCell>{s.jurisdiction}</TableCell>
                    <TableCell>
                      <Badge variant="outline">{s.status}</Badge>
                    </TableCell>
                    <TableCell>{s.verifiedBy}</TableCell>
                    <TableCell className="flex flex-wrap gap-1">
                      <Button size="sm" variant="outline">Publish</Button>
                      <Button size="sm" variant="outline">Withdraw</Button>
                      <Button size="sm" variant="outline">Mark repealed</Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table></div>
          </CardContent>
        </Card>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Source metadata & version history (mock)</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Metadata form, version history, extracted text preview, article/sub-article preview.
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Indexing status (mock)</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Indexing status and failure information. Search test interface available.
            </CardContent>
          </Card>
        </div>
      </div>
    </Protected>
  );
}