"use client";

import Image from "next/image";

import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Textarea } from "@/components/ui/textarea";

export default function CaseDevelopmentPage() {
  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">AI-assisted case development (mock)</h1>
        <div className="flex justify-center">
          <Image src="/img3.jpg" alt="Law and AI" width={320} height={200} className="rounded-lg object-cover" />
        </div>
        <p className="text-sm text-amber-700">
          AI-generated suggestions are assistance only and subject to lawyer review.
        </p>

        <div className="grid gap-4 md:grid-cols-2">
          <Card>
            <CardHeader>
              <CardTitle>Case facts</CardTitle>
            </CardHeader>
            <CardContent>
              <Textarea rows={6} placeholder="Enter case facts..." />
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Legal issues</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              AI-generated issues (mock). Subject to review.
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Relevant legal sources</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Synthetic sources (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Missing information</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              AI-suggested gaps (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Evidence checklist</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              Checklist items (mock).
            </CardContent>
          </Card>
          <Card>
            <CardHeader>
              <CardTitle>Suggested next steps</CardTitle>
            </CardHeader>
            <CardContent className="text-sm text-muted-foreground">
              AI-suggested steps (mock).
            </CardContent>
          </Card>
        </div>

        <Card>
          <CardHeader>
            <CardTitle>Draft generation interface</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <Textarea rows={6} placeholder="Draft content..." />
            <div className="flex gap-2">
              <Button>Generate draft (AI)</Button>
              <Button variant="outline">Approve (lawyer review)</Button>
            </div>
            <p className="text-xs text-muted-foreground">
              Approval records lawyer review only. It does not create legal validity or court acceptance.
            </p>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}