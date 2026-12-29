"use client";

import { useState } from "react";
import { useForm, useWatch } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useAuth } from "@/features/auth/auth-context";
import { useRouter } from "next/navigation";
import { useLocale } from "next-intl";
import { Header } from "@/components/layout/header";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";

const schema = z.object({
  email: z.string().email(),
  password: z.string().min(12, "At least 12 characters"),
  role: z.enum(["public", "lawyer"]),
  ageConfirm: z.boolean().refine((v) => v === true, "You must be 18+"),
  terms: z.boolean().refine((v) => v === true, "You must accept"),
});
type Values = z.infer<typeof schema>;

export default function RegisterPage() {
  const { register: registerUser } = useAuth();
  const router = useRouter();
  const locale = useLocale();
  const [error, setError] = useState<string | null>(null);
  const {
    register,
    handleSubmit,
    setValue,
    control,
    formState: { errors, isSubmitting },
  } = useForm<Values>({
    resolver: zodResolver(schema),
    defaultValues: { role: "public", ageConfirm: false as unknown as true, terms: false as unknown as true },
  });
  const role = useWatch({ control, name: "role" });

  async function onSubmit(values: Values) {
    setError(null);
    try {
      const u = await registerUser(values.email, values.password, values.role);
      router.push(`/${locale}${u.role === "lawyer_pending" ? "/lawyer" : ""}`);
    } catch {
      setError("Registration failed (mock).");
    }
  }

  return (
    <div className="flex min-h-screen flex-col">
      <Header />
      <main className="container mx-auto flex flex-1 items-center justify-center px-4 py-8">
        <Card className="w-full max-w-md">
          <CardHeader>
            <CardTitle>Register</CardTitle>
            <CardDescription>Mock registration. No real account is created.</CardDescription>
          </CardHeader>
          <CardContent>
            <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
              <div className="space-y-2">
                <Label htmlFor="email">Email</Label>
                <Input id="email" type="email" {...register("email")} />
                {errors.email && <p className="text-xs text-destructive">{errors.email.message}</p>}
              </div>
              <div className="space-y-2">
                <Label htmlFor="password">Password (min 12)</Label>
                <Input id="password" type="password" {...register("password")} />
                {errors.password && <p className="text-xs text-destructive">{errors.password.message}</p>}
              </div>
              <div className="space-y-2">
                <Label>Role</Label>
                <Select value={role} onValueChange={(v) => setValue("role", v as "public" | "lawyer")}>
                  <SelectTrigger>
                    <SelectValue />
                  </SelectTrigger>
                  <SelectContent>
                    <SelectItem value="public">Public user</SelectItem>
                    <SelectItem value="lawyer">Lawyer (requires licence verification)</SelectItem>
                  </SelectContent>
                </Select>
              </div>
              <label className="flex items-center gap-2 text-sm">
                <input type="checkbox" {...register("ageConfirm")} />
                I confirm I am at least 18 years old.
              </label>
              {errors.ageConfirm && <p className="text-xs text-destructive">{errors.ageConfirm.message}</p>}
              <label className="flex items-center gap-2 text-sm">
                <input type="checkbox" {...register("terms")} />
                I accept the terms of use and privacy notice.
              </label>
              {errors.terms && <p className="text-xs text-destructive">{errors.terms.message}</p>}
              {error && <p className="text-sm text-destructive">{error}</p>}
              <Button type="submit" className="w-full" disabled={isSubmitting}>
                {isSubmitting ? "Registering..." : "Register"}
              </Button>
            </form>
          </CardContent>
        </Card>
      </main>
    </div>
  );
}