"use client";


import { useState, useEffect } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { listDrafts } from "@/services/drafting.service";

const templates = [
  { id: "tpl1", name: "Demonstration template A (mock)" },
  { id: "tpl2", name: "Demonstration template B (mock)" },
];

const versions = [
  { id: "v1", label: "v1", at: "2026-12-18" },
  { id: "v2", label: "v2", at: "2026-12-20" },
];

export default function DraftingPage() {
  const [template, setTemplate] = useState("tpl1");
  const [drafts, setDrafts] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listDrafts();
      if (active) { setDrafts(data); setLoading(false); }
    })();
    return () => { active = false; };
  }, []);

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Legal document drafting (mock)</h1>

          <Button>Save draft</Button>
        </div>
        <p className="text-sm text-muted-foreground">
          Templates are demonstration-only until approved official templates are supplied.
        </p>

        <div className="grid gap-4 md:grid-cols-[240px_1fr]">
          <Card>
            <CardHeader>
              <CardTitle className="text-base">Template selection</CardTitle>
            </CardHeader>
            <CardContent>
              <Select value={template} onValueChange={setTemplate}>
                <SelectTrigger>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  {templates.map((t) => (
                    <SelectItem key={t.id} value={t.id}>
                      {t.name}
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle>Draft editor</CardTitle>
            </CardHeader>
            <CardContent>
              <textarea className="w-full rounded-md border p-2 text-sm" rows={12} defaultValue="Draft content (mock)..." />
            </CardContent>
          </Card>
        </div>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Version history</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              {versions.map((v) => (
                <div key={v.id} className="flex justify-between">
                  <span>{v.label}</span>
                  <span className="text-muted-foreground">{v.at}</span>
                </div>
              ))}
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Preview / Export</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2">
              <p className="text-sm text-muted-foreground">Preview (mock)</p>
              <div className="flex gap-2">
                <Button size="sm" variant="outline">
                  Preview
                </Button>
                <Button size="sm" variant="outline">
                  Export
                </Button>
              </div>
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Saved drafts (mock)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2">
            {drafts.map((d) => (
              <div key={d.id} className="flex items-center justify-between text-sm">
                <span>{d.title}</span>
                <Badge variant="outline">{d.status}</Badge>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}