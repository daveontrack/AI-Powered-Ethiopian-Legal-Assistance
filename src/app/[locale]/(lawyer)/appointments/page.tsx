"use client";

import { useState, useEffect } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogTrigger } from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { listAppointments } from "@/services/appointments.service";

export default function AppointmentsPage() {
  const [open, setOpen] = useState(false);
  const [appointments, setAppointments] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listAppointments();
      if (active) {
        setAppointments(data);
        setLoading(false);
      }
    })();
    return () => { active = false; };
  }, []);
  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h1 className="text-2xl font-bold">Appointments (mock)</h1>
          <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
              <Button>New appointment</Button>
            </DialogTrigger>
            <DialogContent>
              <DialogHeader>
                <DialogTitle>New appointment (mock)</DialogTitle>
              </DialogHeader>
              <div className="space-y-4">
                <div className="space-y-2">
                  <Label>Type</Label>
                  <Select>
                    <SelectTrigger>
                      <SelectValue placeholder="Court or lawyer" />
                    </SelectTrigger>
                    <SelectContent>
                      <SelectItem value="court">Court</SelectItem>
                      <SelectItem value="client">Lawyer/Client</SelectItem>
                    </SelectContent>
                  </Select>
                </div>
                <div className="space-y-2">
                  <Label>Title</Label>
                  <Input />
                </div>
                <div className="space-y-2">
                  <Label>Date/Time (UTC)</Label>
                  <Input type="datetime-local" />
                </div>
                <p className="text-xs text-amber-700">
                  Overlap warning: check for conflicts (mock).
                </p>
                <Button onClick={() => setOpen(false)}>Save (mock)</Button>
              </div>
            </DialogContent>
          </Dialog>
        </div>

        {appointments.map((a) => (
          <Card key={a.id}>
            <CardHeader>
              <CardTitle className="text-lg">{a.title}</CardTitle>
            </CardHeader>
            <CardContent className="flex items-center justify-between text-sm">
              <span>{a.date}</span>
              <Badge variant="outline">{a.type}</Badge>
            </CardContent>
          </Card>
        ))}
      </div>
    </Protected>
  );
}