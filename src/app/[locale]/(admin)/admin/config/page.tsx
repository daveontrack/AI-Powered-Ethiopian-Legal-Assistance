"use client";

import { useState } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";

export default function AdminConfigPage() {
  const [confirmOpen, setConfirmOpen] = useState(false);

  return (
    <Protected roles={["admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Platform configuration (mock)</h1>
        <p className="text-sm text-muted-foreground">
          Sensitive settings require confirmation. Secrets are never fully displayed.
        </p>

        <Card>
          <CardHeader>
            <CardTitle>AI provider configuration</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Provider</Label>
              <Select>
                <SelectTrigger>
                  <SelectValue placeholder="Select provider" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="openai">OpenAI (mock)</SelectItem>
                  <SelectItem value="anthropic">Anthropic (mock)</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-2">
              <Label>Model selection</Label>
              <Select>
                <SelectTrigger>
                  <SelectValue placeholder="Select model" />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="m1">Model A (mock)</SelectItem>
                  <SelectItem value="m2">Model B (mock)</SelectItem>
                </SelectContent>
              </Select>
            </div>
            <div className="space-y-2">
              <Label>API key (masked)</Label>
              <Input type="password" defaultValue="sk-**** (mock)" disabled />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Prompt versions & feature flags (mock)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Prompt version</Label>
              <Input defaultValue="v1.0 (mock)" />
            </div>
            <div className="space-y-2">
              <Label>Feature flags</Label>
              <Input defaultValue="public_chat=on, lawyer_ai=on (mock)" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader>
            <CardTitle>Usage limits & legal area activation (mock)</CardTitle>
          </CardHeader>
          <CardContent className="space-y-4">
            <div className="space-y-2">
              <Label>Daily public message limit</Label>
              <Input type="number" defaultValue={20} />
            </div>
            <div className="space-y-2">
              <Label>Legal area activation</Label>
              <p className="text-xs text-muted-foreground">
                A legal area appears enabled only if evaluation and approval info is available (mock).
              </p>
            </div>
            <AlertDialog open={confirmOpen} onOpenChange={setConfirmOpen}>
              <AlertDialogTrigger asChild>
                <Button>Save sensitive settings</Button>
              </AlertDialogTrigger>
              <AlertDialogContent>
                <AlertDialogHeader>
                  <AlertDialogTitle>Confirm change</AlertDialogTitle>
                  <AlertDialogDescription>
                    This change is audited. Confirm to proceed (mock).
                  </AlertDialogDescription>
                </AlertDialogHeader>
                <AlertDialogFooter>
                  <AlertDialogCancel>Cancel</AlertDialogCancel>
                  <AlertDialogAction onClick={() => setConfirmOpen(false)}>Confirm</AlertDialogAction>
                </AlertDialogFooter>
              </AlertDialogContent>
            </AlertDialog>
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}