"use client";

import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { caseFormSchema, legalAreas, type CaseFormValues } from "@/schemas/case";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Textarea } from "@/components/ui/textarea";
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from "@/components/ui/select";
import { Checkbox } from "@/components/ui/checkbox";

interface Props {
  defaultValues?: Partial<CaseFormValues>;
  onSubmit: (values: CaseFormValues) => void;
  submitLabel?: string;
}

export function CaseForm({ defaultValues, onSubmit, submitLabel = "Save" }: Props) {
  const {
    register,
    handleSubmit,
    setValue,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<CaseFormValues>({
    resolver: zodResolver(caseFormSchema),
    defaultValues: {
      title: "",
      clientName: "",
      otherParties: "",
      side: "unknown",
      legalAreas: [],
      jurisdiction: "federal",
      forum: "",
      caseNumber: "",
      stage: "Pleading",
      status: "open",
      description: "",
      relatedCaseIds: "",
      ...defaultValues,
    },
  });

  const selectedAreas = watch("legalAreas") ?? [];

  function toggleArea(area: string, checked: boolean) {
    const next = checked
      ? [...selectedAreas, area]
      : selectedAreas.filter((a) => a !== area);
    setValue("legalAreas", next, { shouldValidate: true });
  }

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div className="grid gap-4 md:grid-cols-2">
        <div className="space-y-2">
          <Label htmlFor="title">Case title</Label>
          <Input id="title" {...register("title")} />
          {errors.title && <p className="text-xs text-destructive">{errors.title.message}</p>}
        </div>
        <div className="space-y-2">
          <Label htmlFor="clientName">Client</Label>
          <Input id="clientName" {...register("clientName")} />
          {errors.clientName && <p className="text-xs text-destructive">{errors.clientName.message}</p>}
        </div>
        <div className="space-y-2">
          <Label htmlFor="otherParties">Other parties</Label>
          <Input id="otherParties" {...register("otherParties")} />
        </div>
        <div className="space-y-2">
          <Label>Represented side</Label>
          <Select defaultValue={defaultValues?.side ?? "unknown"} onValueChange={(v) => setValue("side", v as CaseFormValues["side"])}>
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="plaintiff">Plaintiff</SelectItem>
              <SelectItem value="defendant">Defendant</SelectItem>
              <SelectItem value="applicant">Applicant</SelectItem>
              <SelectItem value="respondent">Respondent</SelectItem>
              <SelectItem value="unknown">Unknown</SelectItem>
            </SelectContent>
          </Select>
        </div>
        <div className="space-y-2">
          <Label>Jurisdiction</Label>
          <Select defaultValue={defaultValues?.jurisdiction ?? "federal"} onValueChange={(v) => setValue("jurisdiction", v as CaseFormValues["jurisdiction"])}>
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="federal">Federal</SelectItem>
              <SelectItem value="oromia">Oromia</SelectItem>
            </SelectContent>
          </Select>
        </div>
        <div className="space-y-2">
          <Label htmlFor="forum">Forum</Label>
          <Input id="forum" {...register("forum")} />
        </div>
        <div className="space-y-2">
          <Label htmlFor="caseNumber">Case number</Label>
          <Input id="caseNumber" {...register("caseNumber")} />
        </div>
        <div className="space-y-2">
          <Label htmlFor="stage">Procedural stage</Label>
          <Input id="stage" {...register("stage")} />
          {errors.stage && <p className="text-xs text-destructive">{errors.stage.message}</p>}
        </div>
        <div className="space-y-2">
          <Label>Status</Label>
          <Select defaultValue={defaultValues?.status ?? "open"} onValueChange={(v) => setValue("status", v as CaseFormValues["status"])}>
            <SelectTrigger>
              <SelectValue />
            </SelectTrigger>
            <SelectContent>
              <SelectItem value="open">Open</SelectItem>
              <SelectItem value="in_progress">In progress</SelectItem>
              <SelectItem value="closed">Closed</SelectItem>
              <SelectItem value="archived">Archived</SelectItem>
            </SelectContent>
          </Select>
        </div>
      </div>

      <div className="space-y-2">
        <Label>Legal areas</Label>
        <div className="grid grid-cols-2 gap-2 md:grid-cols-3">
          {legalAreas.map((area) => (
            <label key={area} className="flex items-center gap-2 text-sm">
              <Checkbox
                checked={selectedAreas.includes(area)}
                onCheckedChange={(c) => toggleArea(area, c === true)}
              />
              {area}
            </label>
          ))}
        </div>
        {errors.legalAreas && <p className="text-xs text-destructive">{errors.legalAreas.message}</p>}
      </div>

      <div className="space-y-2">
        <Label htmlFor="description">Description</Label>
        <Textarea id="description" {...register("description")} />
      </div>

      <div className="space-y-2">
        <Label htmlFor="relatedCaseIds">Related case IDs (comma-separated)</Label>
        <Input id="relatedCaseIds" {...register("relatedCaseIds")} />
      </div>

      <Button type="submit" disabled={isSubmitting}>
        {isSubmitting ? "Saving..." : submitLabel}
      </Button>
    </form>
  );
}