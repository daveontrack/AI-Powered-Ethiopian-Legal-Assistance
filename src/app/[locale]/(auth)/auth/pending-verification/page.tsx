"use client";

import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Link } from "@/i18n/navigation";

export default function PendingVerificationPage() {
  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Pending verification</CardTitle>
        <CardDescription>Your licence application is under review.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        <p className="text-sm text-muted-foreground">
          You cannot access the lawyer workspace until an administrator verifies your licence.
        </p>
        <Button asChild variant="outline">
          <Link href="/">Back to home</Link>
        </Button>
      </CardContent>
    </Card>
  );
}