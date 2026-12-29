"use client";

import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Link } from "@/i18n/navigation";

export default function SuspendedPage() {
  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Account suspended</CardTitle>
        <CardDescription>Your account or licence has been suspended or rejected.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        <p className="text-sm text-muted-foreground">
          Contact support or re-apply after resolving the issue. (Mock state.)
        </p>
        <Button asChild variant="outline">
          <Link href="/">Back to home</Link>
        </Button>
      </CardContent>
    </Card>
  );
}