"use client";

import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useRouter } from "next/navigation";
import { useLocale } from "next-intl";
import { Card, CardHeader, CardTitle, CardDescription, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";

const schema = z.object({
  fullName: z.string().min(2),
  email: z.string().email(),
  phone: z.string().min(6),
  licenceNumber: z.string().min(3),
  licenceType: z.string().min(2),
  issuingAuthority: z.string().min(2),
  expiryDate: z.string().min(4),
});
type Values = z.infer<typeof schema>;

export default function LicenceApplicationPage() {
  const router = useRouter();
  const locale = useLocale();
  const [submitted, setSubmitted] = useState(false);
  const {
    register,
    handleSubmit,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<Values>({ resolver: zodResolver(schema) });

  async function onSubmit() {
    // MOCK: no real upload or verification.
    await new Promise((r) => setTimeout(r, 300));
    setSubmitted(true);
  }

  if (submitted) {
    return (
      <Card className="w-full max-w-md">
        <CardHeader>
          <CardTitle>Application submitted</CardTitle>
          <CardDescription>Your licence application is pending review.</CardDescription>
        </CardHeader>
        <CardContent>
          <Button onClick={() => router.push(`/${locale}/auth/pending-verification`)}>
            View status
          </Button>
        </CardContent>
      </Card>
    );
  }

  return (
    <Card className="w-full max-w-md">
      <CardHeader>
        <CardTitle>Lawyer licence application</CardTitle>
        <CardDescription>
          Workspace access requires licence verification. Provide accurate licence details.
        </CardDescription>
      </CardHeader>
      <CardContent>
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
            <Label htmlFor="licenceNumber">Licence number</Label>
            <Input id="licenceNumber" {...register("licenceNumber")} />
            {errors.licenceNumber && <p className="text-xs text-destructive">{errors.licenceNumber.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="licenceType">Licence type</Label>
            <Input id="licenceType" {...register("licenceType")} />
            {errors.licenceType && <p className="text-xs text-destructive">{errors.licenceType.message}</p>}
          </div>
          <div className="space-y-2">
            <Label>Issuing authority</Label>
            <Select onValueChange={(v) => setValue("issuingAuthority", v)}>
              <SelectTrigger>
                <SelectValue placeholder="Select authority" />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="federal">Federal</SelectItem>
                <SelectItem value="oromia">Oromia</SelectItem>
              </SelectContent>
            </Select>
            {errors.issuingAuthority && <p className="text-xs text-destructive">{errors.issuingAuthority.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="expiryDate">Expiry date</Label>
            <Input id="expiryDate" type="date" {...register("expiryDate")} />
            {errors.expiryDate && <p className="text-xs text-destructive">{errors.expiryDate.message}</p>}
          </div>
          <div className="space-y-2">
            <Label htmlFor="doc">Licence document</Label>
            <Input id="doc" type="file" />
          </div>
          <Button type="submit" className="w-full" disabled={isSubmitting}>
            {isSubmitting ? "Submitting..." : "Submit application"}
          </Button>
        </form>
      </CardContent>
    </Card>
  );
}