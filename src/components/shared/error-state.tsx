import { AlertCircle } from "lucide-react";
import { cn } from "@/lib/utils";

export function ErrorState({
  title = "Something went wrong",
  description,
  className,
}: {
  title?: string;
  description?: string;
  className?: string;
}) {
  return (
    <div className={cn("flex flex-col items-center justify-center gap-2 rounded-md border border-destructive/30 bg-destructive/5 p-8 text-center", className)}>
      <AlertCircle className="h-5 w-5 text-destructive" />
      <h3 className="text-sm font-semibold text-destructive">{title}</h3>
      {description && <p className="text-sm text-muted-foreground">{description}</p>}
    </div>
  );
}