"use client";

import { useState } from "react";
import { useAuth } from "@/features/auth/auth-context";
import { useLocale } from "next-intl";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";

export default function VerifyEmailPage() {
  const { isMockMode } = useAuth();
  const locale = useLocale();
  const [verified, setVerified] = useState(false);

  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Email verification</CardTitle>
        <CardDescription>
          {isMockMode ? "Demo verification. No real email is sent." : "Confirm your email address to activate your account."}
        </CardDescription>
      </CardHeader>
      <CardContent className="space-y-4">
        {verified ? (
          <p className="text-sm text-muted-foreground">Your email is verified (demo).</p>
        ) : isMockMode ? (
          <>
            <p className="text-sm text-muted-foreground">
              Click the button to simulate verifying your email address.
            </p>
            <Button onClick={() => setVerified(true)}>Verify email</Button>
          </>
        ) : (
          <div className="space-y-3 text-sm text-muted-foreground">
            <p>Open the confirmation link in the email we sent you. The link signs you in.</p>
            <p>If the link expired, sign up again or ask support for a new link.</p>
            <a href={`/${locale}/auth/sign-in`} className="text-primary underline">
              Back to sign in
            </a>
          </div>
        )}
      </CardContent>
    </Card>
  );
}
