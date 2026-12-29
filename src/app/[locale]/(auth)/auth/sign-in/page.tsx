"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Eye, EyeOff } from "lucide-react";
import { useAuth } from "@/features/auth/auth-context";
import { useLocale } from "next-intl";
import { Card, CardHeader, CardTitle, CardDescription, CardContent, CardFooter } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

const schema = z.object({
  email: z.string().email(),
  password: z.string().min(1),
});
type Values = z.infer<typeof schema>;

export default function SignInPage() {
  const { signIn, isMockMode } = useAuth();
  const locale = useLocale();
  const [error, setError] = useState<string | null>(null);
  const [showPassword, setShowPassword] = useState(false);
  const {
    register,
    handleSubmit,
    formState: { errors, isSubmitting },
  } = useForm<Values>({ resolver: zodResolver(schema) });

  async function onSubmit(values: Values) {
    setError(null);
    try {
      const u = await signIn(values.email, values.password);
      const dest =
        u.role === "admin" || u.role === "super_admin"
          ? `/${locale}/admin`
          : u.role === "lawyer"
            ? `/${locale}/lawyer`
            : u.role === "lawyer_pending"
              ? `/${locale}/auth/pending-verification`
              : `/${locale}`;
      // eslint-disable-next-line react-hooks/immutability
      window.location.href = dest;
    } catch (err) {
      setError(err instanceof Error ? err.message : "Sign-in failed. Try again.");
    }
  }

  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Sign in</CardTitle>
        <CardDescription>
          {isMockMode
            ? "Demo mode. Accounts: lawyer@example.com, admin@example.com, superadmin@example.com, pending@example.com."
            : "Sign in with your email and password."}
        </CardDescription>
      </CardHeader>
      <CardContent>
        <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
          <div className="space-y-2">
            <Label htmlFor="email">Email</Label>
            <Input id="email" type="email" {...register("email")} />
            {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="password">Password</Label>
            <div className="relative">
              <Input
                id="password"
                type={showPassword ? "text" : "password"}
                className="pr-10"
                {...register("password")}
              />
              <button
                type="button"
                className="absolute right-2 top-1/2 -translate-y-1/2 text-muted-foreground"
                onClick={() => setShowPassword((s) => !s)}
                aria-label="Toggle password visibility"
              >
                {showPassword ? <EyeOff className="h-4 w-4" /> : <Eye className="h-4 w-4" />}
              </button>
            </div>
            {errors.password && <p className="text-xs text-destructive">{errors.password.message}</p>}
          </div>
          {error && <p className="text-sm text-destructive">{error}</p>}
          <Button type="submit" className="w-full" disabled={isSubmitting}>
            {isSubmitting ? "Signing in..." : "Sign in"}
          </Button>
        </form>
      </CardContent>
      <CardFooter className="flex flex-col gap-2 text-sm">
        <a href={`/${locale}/auth/register/public`} className="text-primary underline">
          Public registration
        </a>
        <a href={`/${locale}/auth/register/lawyer`} className="text-primary underline">
          Lawyer registration
        </a>
        <a href={`/${locale}/auth/forgot-password`} className="text-primary underline">
          Forgot password?
        </a>
      </CardFooter>
    </Card>
  );
}