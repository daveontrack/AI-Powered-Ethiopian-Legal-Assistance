"use client";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { mockResearch } from "@/mocks/data";

export default function ResearchPage() {
  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Legal Research (mock)</h1>
        <div className="flex gap-2">
          <Input placeholder="Search legal library..." />
          <Button>Search</Button>
        </div>
        {mockResearch.map((r) => (
          <Card key={r.id}>
            <CardHeader>
              <CardTitle className="text-lg">{r.query}</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              <p>{r.result}</p>
              <p className="text-muted-foreground">
                Sources: {r.sources.join(", ")}
              </p>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}