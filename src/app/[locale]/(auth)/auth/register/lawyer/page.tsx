"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useAuth } from "@/features/auth/auth-context";
import { useRouter } from "next/navigation";
import { useLocale } from "next-intl";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

const schema = z.object({
  fullName: z.string().min(2),
  email: z.string().email(),
  phone: z.string().min(6),
  password: z.string().min(12, "At least 12 characters"),
});
type Values = z.infer<typeof schema>;

export default function LawyerRegisterPage() {
  const { register: registerUser, isMockMode } = useAuth();
  const router = useRouter();
  const locale = useLocale();
  const [error, setError] = useState<string | null>(null);
  const [notice, setNotice] = useState<string | null>(null);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Values>({ resolver: zodResolver(schema) });

  async function onSubmit(values: Values) {
    setError(null);
    setNotice(null);
    try {
      const result = await registerUser(values.email, values.password, "lawyer");
      if (result.requiresEmailConfirmation) {
        setNotice(
          `We sent a confirmation link to ${values.email}. Confirm it and sign in, then submit your licence details.`
        );
        return;
      }
      router.push(`/${locale}/auth/licence-application`);
    } catch (err) {
      setError(err instanceof Error ? err.message : "Registration failed. Try again.");
    }
  }

  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Lawyer registration</CardTitle>
        <CardDescription>
          Lawyer workspace access requires licence verification. After registration you will submit your licence details.
          {isMockMode ? " Demo mode: no real account is created." : ""}
        </CardDescription>
      </CardHeader>
      <CardContent>
        {notice && (
          <div className="mb-4 space-y-2 rounded-md border bg-muted/40 p-3 text-sm">
            <p>{notice}</p>
            <a href={`/${locale}/auth/sign-in`} className="text-primary underline">
              Go to sign in
            </a>
          </div>
        )}
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="fullName">Full name</Label>
            <Input id="fullName" {...register("fullName")} />
            {errors.fullName && <p className="text-xs text-destructive">{errors.fullName.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="email">Email</Label>
            <Input id="email" type="email" {...register("email")} />
            {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="phone">Phone</Label>
            <Input id="phone" {...register("phone")} />
            {errors.phone && <p className="text-xs text-destructive">{errors.phone.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="password">Password (min 12)</Label>
            <Input id="password" type="password" {...register("password")} />
            {errors.password && <p className="text-xs text-destructive">{errors.password.message}</p>}
          </div>
          {error && <p className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={isSubmitting}>
            {isSubmitting ? "Registering..." : "Continue to licence application"}
          </Button>
        </form>
      </CardContent>
    </Card>
  );
}