import { Card, CardHeader, CardTitle, CardContent } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";

export interface Citation {
  id: string;
  sourceName: string;
  sourceNumber?: string;
  article?: string;
  jurisdiction?: string;
  effectiveDate?: string;
  status?: string;
}

export function CitationPanel({ citations }: { citations: Citation[] }) {
  if (citations.length === 0) return null;
  return (
    <div className="space-y-2">
      <p className="text-xs font-semibold text-muted-foreground">Citations (synthetic demo data)</p>
      {citations.map((c) => (
        <Card key={c.id} className="border-dashed">
          <CardHeader className="py-2">
            <CardTitle className="text-sm">{c.sourceName}</CardTitle>
          </CardHeader>
          <CardContent className="space-y-1 text-xs text-muted-foreground">
            {c.sourceNumber && <p>Source number: {c.sourceNumber}</p>}
            {c.article && <p>Article: {c.article}</p>}
            {c.jurisdiction && <p>Jurisdiction: {c.jurisdiction}</p>}
            {c.effectiveDate && <p>Effective date: {c.effectiveDate}</p>}
            {c.status && (
              <p>
                Status: <Badge variant="outline">{c.status}</Badge>
              </p>
            )}
          </CardContent>
        </Card>
      ))}
    </div>
  );
}