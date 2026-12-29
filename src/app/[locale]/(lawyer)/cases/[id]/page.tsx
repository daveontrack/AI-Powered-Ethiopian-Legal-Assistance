"use client";

import { useParams } from "next/navigation";
import { Protected } from "@/features/auth/protected";
import { Tabs, TabsContent, TabsList, TabsTrigger } from "@/components/ui/tabs";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { mockCases } from "@/mocks/cases";
import { mockDocuments } from "@/mocks/data";
import { mockTasks } from "@/mocks/data";
import { mockAppointments } from "@/mocks/data";
import { ConflictCheck } from "@/components/cases/conflict-check";
import { Timeline } from "@/components/cases/timeline";
import { Button } from "@/components/ui/button";
import { Link } from "@/i18n/navigation";

const conflictMatches = [
  { caseId: "case-002", caseTitle: "Synthetic employment matter", partyName: "Client A (synthetic)" },
];

const timelineEvents = [
  { id: "e1", date: "2026-11-01", title: "Case created", description: "Initial case record" },
  { id: "e2", date: "2026-11-05", title: "Document uploaded", description: "Complaint uploaded" },
  { id: "e3", date: "2026-12-10", title: "Stage updated", description: "Moved to Pleading" },
];

export default function CaseDetailPage() {
  const params = useParams();
  const id = params?.id as string;
  const c = mockCases.find((x) => x.id === id);

  if (!c) {
    return (
      <Protected roles={["lawyer", "admin", "super_admin"]}>
        <p>Case not found (mock).</p>
      </Protected>
    );
  }

  return (
    <Protected roles={["lawyer", "lawyer_pending", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">{c.title}</h1>
          <Button asChild variant="outline">
            <Link href={`/cases/${id}/edit`}>Edit</Link>
          </Button>
        </div>

        <Tabs defaultValue="overview">
          <TabsList>
            <TabsTrigger value="overview">Overview</TabsTrigger>
            <TabsTrigger value="parties">Parties</TabsTrigger>
            <TabsTrigger value="timeline">Timeline</TabsTrigger>
            <TabsTrigger value="documents">Documents</TabsTrigger>
            <TabsTrigger value="evidence">Evidence</TabsTrigger>
            <TabsTrigger value="research">Research</TabsTrigger>
            <TabsTrigger value="tasks">Tasks</TabsTrigger>
            <TabsTrigger value="appointments">Appointments</TabsTrigger>
            <TabsTrigger value="ai">AI case development</TabsTrigger>
          </TabsList>

          <TabsContent value="overview">
            <Card>
              <CardHeader>
                <CardTitle>Overview</CardTitle>
              </CardHeader>
              <CardContent className="space-y-2 text-sm">
                <p>Client: {c.clientName}</p>
                <p>Legal area: {c.legalArea}</p>
                <p>Jurisdiction: {c.jurisdiction}</p>
                <p>Stage: {c.stage}</p>
                <p>Status: {c.status}</p>
                <p>Side: {c.side}</p>
              </CardContent>
            </Card>
            <div className="mt-4">
              <ConflictCheck matches={conflictMatches} />
            </div>
          </TabsContent>

          <TabsContent value="parties">
            <Card>
              <CardHeader>
                <CardTitle>Parties</CardTitle>
              </CardHeader>
              <CardContent className="text-sm">
                <p>Client: {c.clientName}</p>
                <p>Other parties: Synthetic party (mock)</p>
                <p>Represented side: {c.side}</p>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="timeline">
            <Timeline events={timelineEvents} />
          </TabsContent>

          <TabsContent value="documents">
            <Card>
              <CardHeader>
                <CardTitle>Documents</CardTitle>
              </CardHeader>
              <CardContent>
                <ul className="space-y-2 text-sm">
                  {mockDocuments
                    .filter((d) => d.caseId === c.id)
                    .map((d) => (
                      <li key={d.id}>
                        {d.name} — {d.status}
                      </li>
                    ))}
                </ul>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="evidence">
            <Card>
              <CardHeader>
                <CardTitle>Evidence</CardTitle>
              </CardHeader>
              <CardContent className="text-sm text-muted-foreground">
                Evidence items (mock).
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="research">
            <Card>
              <CardHeader>
                <CardTitle>Legal research</CardTitle>
              </CardHeader>
              <CardContent className="text-sm text-muted-foreground">
                Research results (mock).
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="tasks">
            <Card>
              <CardHeader>
                <CardTitle>Tasks</CardTitle>
              </CardHeader>
              <CardContent>
                <ul className="space-y-2 text-sm">
                  {mockTasks
                    .filter((t) => t.caseId === c.id)
                    .map((t) => (
                      <li key={t.id}>
                        {t.title} — {t.status}
                      </li>
                    ))}
                </ul>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="appointments">
            <Card>
              <CardHeader>
                <CardTitle>Appointments</CardTitle>
              </CardHeader>
              <CardContent>
                <ul className="space-y-2 text-sm">
                  {mockAppointments
                    .filter((a) => a.caseId === c.id)
                    .map((a) => (
                      <li key={a.id}>
                        {a.title} — {a.date}
                      </li>
                    ))}
                </ul>
              </CardContent>
            </Card>
          </TabsContent>

          <TabsContent value="ai">
            <Card>
              <CardHeader>
                <CardTitle>AI-assisted case development</CardTitle>
              </CardHeader>
              <CardContent className="text-sm text-muted-foreground">
                Awaiting later phase (mock).
              </CardContent>
            </Card>
          </TabsContent>
        </Tabs>
      </div>
    </Protected>
  );
}