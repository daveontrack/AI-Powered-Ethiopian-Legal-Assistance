"use client";

import { useState } from "react";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";

interface Match {
  caseId: string;
  caseTitle: string;
  partyName: string;
}

export function ConflictCheck({ matches }: { matches: Match[] }) {
  const [decision, setDecision] = useState<string | null>(null);

  if (matches.length === 0) {
    return (
      <Card>
        <CardHeader>
          <CardTitle className="text-lg">Conflict check</CardTitle>
        </CardHeader>
        <CardContent className="text-sm text-muted-foreground">
          No possible party-name matches found (mock).
        </CardContent>
      </Card>
    );
  }

  return (
    <Card>
      <CardHeader>
        <CardTitle className="text-lg">Possible conflict of interest (mock)</CardTitle>
      </CardHeader>
      <CardContent className="space-y-3">
        <p className="text-sm text-muted-foreground">
          Warning: possible matches only. The lawyer must review and record a decision. No automatic conflict determination.
        </p>
        {matches.map((m) => (
          <div key={m.caseId} className="flex items-center justify-between rounded-md border p-2 text-sm">
            <span>
              {m.partyName} matches case {m.caseTitle}
            </span>
            <Badge variant="outline">possible</Badge>
          </div>
        ))}
        <div className="flex gap-2">
          <Button size="sm" onClick={() => setDecision("no_conflict")}>
            Record: no conflict
          </Button>
          <Button size="sm" variant="destructive" onClick={() => setDecision("conflict")}>
            Record: conflict
          </Button>
        </div>
        {decision && (
          <p className="text-sm text-muted-foreground">
            Decision recorded (mock): {decision}
          </p>
        )}
      </CardContent>
    </Card>
  );
}