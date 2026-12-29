"use client";

import { useState } from "react";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function VerifyEmailPage() {
  const [verified, setVerified] = useState(false);
  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Email verification</CardTitle>
        <CardDescription>Mock verification. No real email is sent.</CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        {verified ? (
          <p className="text-sm text-muted-foreground">Your email is verified (mock).</p>
        ) : (
          <>
            <p className="text-sm text-muted-foreground">
              Click the button to simulate verifying your email address.
            </p>
            <Button onClick={() => setVerified(true)}>Verify email</Button>
          </>
        )}
      </CardContent>
    </Card>
  );
}