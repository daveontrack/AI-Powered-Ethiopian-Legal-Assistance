"use client";


import { useState, useEffect } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { listEvidence } from "@/services/evidence.service";
import { mockDocuments } from "@/mocks/data";

const witnesses = [
  { id: "w1", name: "Witness B (synthetic)", contact: "witnessb@example.com", caseId: "case-001" },
];

export default function EvidencePage() {
  const [open, setOpen] = useState(false);
  const [evidence, setEvidence] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listEvidence();
      if (active) { setEvidence(data); setLoading(false); }
    })();
    return () => { active = false; };
  }, []);
  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Evidence & Witness management (mock)</h1>

          <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
              <Button>Add evidence</Button>
            </DialogTrigger>
            <DialogContent>
              <DialogHeader>
                <DialogTitle>Add evidence (mock)</DialogTitle>
              </DialogHeader>
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>Title</Label>
                  <Input />
                </div>
                <div className="space-y-2">
                  <Label>Type</Label>
                  <Input placeholder="document / testimony / physical" />
                </div>
                <div className="space-y-2">
                  <Label>Linked document</Label>
                  <select className="w-full rounded-md border p-2 text-sm">
                    {mockDocuments.map((d) => (
                      <option key={d.id} value={d.id}>
                        {d.name}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="space-y-2">
                  <Label>Notes</Label>
                  <Textarea />
                </div>
                <Button onClick={() => setOpen(false)}>Save (mock)</Button>
              </div>
            </DialogContent>
          </Dialog>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Evidence list</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {evidence.map((e) => (
              <div key={e.id} className="flex items-center justify-between rounded-md border p-2 text-sm">
                <div>
                  <p className="font-medium">{e.title}</p>
                  <p className="text-muted-foreground">
                    Case: {e.caseId} · Type: {e.type}
                  </p>
                </div>
                <Badge variant="outline">view</Badge>
              </div>
            ))}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Witness list</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {witnesses.map((w) => (
              <div key={w.id} className="flex items-center justify-between rounded-md border p-2 text-sm">
                <div>
                  <p className="font-medium">{w.name}</p>
                  <p className="text-muted-foreground">{w.contact}</p>
                </div>
                <Badge variant="outline">{w.caseId}</Badge>
              </div>
            ))}
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Evidence analysis workspace (AI assistance)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2 text-sm">
            <p className="text-amber-700">
              AI-generated analysis. Subject to lawyer review. Not legal advice.
            </p>
            <p className="text-muted-foreground">
              Suggested gaps and inconsistencies (mock).
            </p>
            <Button size="sm">Run analysis (mock)</Button>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}