"use client";

import Image from "next/image";

import { useState, useEffect } from "react";
import { Protected } from "@/features/auth/protected";
import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { listResearchProjects } from "@/services/research.service";

const savedHistory = [
  { id: "s1", query: "tenancy eviction notice", at: "2026-12-28" },
];

export default function ResearchPage() {
  const [query, setQuery] = useState("");
  const [jurisdiction, setJurisdiction] = useState("all");
  const [area, setArea] = useState("all");
  const [language, setLanguage] = useState("all");
  const [projects, setProjects] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    let active = true;
    (async () => {
      const data = await listResearchProjects();
      if (active) { setProjects(data); setLoading(false); }
    })();
    return () => { active = false; };
  }, []);

  return (
    <Protected roles={["lawyer", "admin", "super_admin"]}>
      <div className="space-y-6">
        <h1 className="text-2xl font-bold">Legal research (mock)</h1>
        <div className="flex justify-center">
          <Image src="/img3.jpg" alt="Legal research" width={240} height={150} className="rounded-lg object-cover" />
        </div>
        <div className="flex flex-wrap gap-2">
          <Input
            placeholder="Search legal library..."
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            className="max-w-xs"
          />
          <Select value={jurisdiction} onValueChange={setJurisdiction}>
            <SelectTrigger className="w-40">
              <SelectValue placeholder="Jurisdiction" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All</SelectItem>
              <SelectItem value="federal">Federal</SelectItem>
              <SelectItem value="oromia">Oromia</SelectItem>
            </SelectContent>
          </Select>
          <Select value={area} onValueChange={setArea}>
            <SelectTrigger className="w-40">
              <SelectValue placeholder="Legal area" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All areas</SelectItem>
              <SelectItem value="civil">Civil</SelectItem>
              <SelectItem value="tenancy">Tenancy</SelectItem>
            </SelectContent>
          </Select>
          <Select value={language} onValueChange={setLanguage}>
            <SelectTrigger className="w-40">
              <SelectValue placeholder="Language" />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="all">All languages</SelectItem>
              <SelectItem value="am">Amharic</SelectItem>
              <SelectItem value="om">Oromo</SelectItem>
              <SelectItem value="en">English</SelectItem>
            </SelectContent>
          </Select>
          <Button>Search</Button>
        </div>

        {projects.map((r) => (
          <Card key={r.id}>
            <CardHeader>
              <CardTitle className="text-lg">{r.query}</CardTitle>
            </CardHeader>
            <CardContent className="space-y-2 text-sm">
              <p>{r.result}</p>
              <p className="text-muted-foreground">
                Sources (synthetic): {r.sources.join(", ")}
              </p>
              <div className="rounded-md border p-2">
                <p className="font-medium">Citation panel (mock)</p>
                <p className="text-muted-foreground">Article and passage display (mock).</p>
              </div>
            </CardContent>
          </Card>
        ))}

        <Card>
          <CardHeader>
            <CardTitle>Saved research history</CardTitle>
          </CardHeader>
          <CardContent className="space-y-2 text-sm">
            {savedHistory.map((s) => (
              <div key={s.id} className="flex justify-between">
                <span>{s.query}</span>
                <span className="text-muted-foreground">{s.at}</span>
              </div>
            ))}
          </CardContent>
        </Card>
      </div>
    </Protected>
  );
}