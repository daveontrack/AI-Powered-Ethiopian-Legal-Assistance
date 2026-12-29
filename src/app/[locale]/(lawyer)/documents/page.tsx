"use client";

import Image from "next/image";

import { useState } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Badge } from "@/components/ui/badge";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { mockDocuments } from "@/mocks/data";
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table";
import { EmptyState } from "@/components/shared/empty-state";

export default function DocumentsPage() {
  const [open, setOpen] = useState(false);

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Document library (mock)</h1>
        <div className="flex justify-center">
          <Image src="/img3.jpg" alt="Document analysis" width={320} height={200} className="rounded-lg object-cover" />
        </div>
          <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
              <Button>Upload document</Button>
            </DialogTrigger>
            <DialogContent>
              <DialogHeader>
                <DialogTitle>Upload document (mock)</DialogTitle>
              </DialogHeader>
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>File (PDF, DOCX, JPEG, PNG · max 25 MB)</Label>
                  <Input type="file" accept=".pdf,.docx,.jpg,.jpeg,.png" />
                </div>
                <div className="space-y-2">
                  <Label>Case</Label>
                  <Select>
                    <SelectTrigger>
                      <SelectValue placeholder="Select case" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="case-001">case-001</SelectItem>
                      <SelectItem value="case-002">case-002</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
                <p className="text-xs text-muted-foreground">
                  Malware scanning and OCR results come from the backend. The frontend does not claim a file is safe or processed.
                </p>
                <Button onClick={() => setOpen(false)}>Upload (mock)</Button>
              </div>
            </DialogContent>
          </Dialog>
        </div>

        {mockDocuments.length === 0 ? (
          <EmptyState title="No documents" description="Upload a document to start." />
        ) : (
          <Card>
            <CardHeader>
              <CardTitle>Case documents</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="overflow-x-auto"><Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Name</TableHead>
                    <TableHead>Case</TableHead>
                    <TableHead>OCR status</TableHead>
                    <TableHead>Uploaded</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {mockDocuments.map((d) => (
                    <TableRow key={d.id}>
                      <TableCell>
                        <a href="#" className="underline">
                          {d.name}
                        </a>
                      </TableCell>
                      <TableCell>{d.caseId}</TableCell>
                      <TableCell>
                        <Badge variant={d.status === "processed" ? "default" : "outline"}>
                          {d.status}
                        </Badge>
                      </TableCell>
                      <TableCell>{d.uploadedAt}</TableCell>
                    </TableRow>
                  ))}
                </TableBody>
              </Table></div>
            </CardContent>
          </Card>
        )}

        <Card>
          <CardHeader>
            <CardTitle>Extracted text preview (mock)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2 text-sm">
            <p className="text-muted-foreground">
              Original file and extracted text are separate resources. Low-confidence segments are highlighted.
            </p>
            <div className="rounded-md border p-3">
              <p>
                Sample extracted text with <span className="bg-yellow-200">low-confidence segment</span> (mock).
              </p>
            </div>
            <div className="space-y-2">
              <Label>Manual correction</Label>
              <textarea className="w-full rounded-md border p-2 text-sm" rows={4} defaultValue="Corrected text..." />
              <Button size="sm">Save correction (mock)</Button>
            </div>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}