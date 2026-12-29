import { Card, CardContent } from "@/components/ui/card";

export const DISCLAIMER_TEXT =
  "This service provides general legal information, not legal advice. Its answers may be incomplete or incorrect. Consult a qualified lawyer about your specific situation.";

export function LegalDisclaimer() {
  return (
    <Card className="border-amber-300 bg-amber-50">
      <CardContent className="py-3 text-sm text-amber-900">{DISCLAIMER_TEXT}</CardContent>
    </Card>
  );
}