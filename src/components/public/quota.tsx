import { Card, CardContent } from "@/components/ui/card";

export function QuotaIndicator({
  used,
  limit,
  resetTime,
}: {
  used: number;
  limit: number;
  resetTime: string;
}) {
  const remaining = Math.max(0, limit - used);
  const reached = remaining === 0;
  return (
    <Card className={reached ? "border-red-300 bg-red-50" : ""}>
      <CardContent className="py-3 text-sm">
        <p>
          Daily messages: {used} / {limit} used · {remaining} remaining
        </p>
        <p className="text-xs text-muted-foreground">Resets at {resetTime} (East Africa Time)</p>
        {reached && (
          <p className="mt-2 text-xs text-red-700">
            Limit reached. Urgent safety guidance remains available. System failures do not consume quota.
          </p>
        )}
      </CardContent>
    </Card>
  );
}