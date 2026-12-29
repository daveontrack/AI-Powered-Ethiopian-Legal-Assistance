import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";

interface Event {
  id: string;
  date: string;
  title: string;
  description?: string;
}

export function Timeline({ events }: { events: Event[] }) {
  const sorted = [...events].sort((a, b) => (a.date < b.date ? 1 : -1));
  return (
    <Card>
      <CardHeader>
        <CardTitle className="text-lg">Timeline</CardTitle>
      </CardHeader>
      <CardContent>
        <ol className="space-y-3 border-l pl-4 text-sm">
          {sorted.map((e) => (
            <li key={e.id} className="relative">
              <span className="absolute -left-[9px] top-1 h-2 w-2 rounded-full bg-primary" />
              <p className="font-medium">{e.title}</p>
              <p className="text-xs text-muted-foreground">{e.date}</p>
              {e.description && <p className="text-muted-foreground">{e.description}</p>}
            </li>
          ))}
        </ol>
      </CardContent>
    </Card>
  );
}