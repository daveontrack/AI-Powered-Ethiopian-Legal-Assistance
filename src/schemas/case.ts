import { z } from "zod";

export const legalAreas = [
  "Civil",
  "Criminal",
  "Family",
  "Labour",
  "Commercial",
  "Constitutional",
  "Administrative",
  "Tenancy",
  "Succession",
] as const;

export const caseFormSchema = z.object({
  title: z.string().min(3, "Title required"),
  clientName: z.string().min(2, "Client required"),
  otherParties: z.string().optional(),
  side: z.enum(["plaintiff", "defendant", "applicant", "respondent", "unknown"]),
  legalAreas: z.array(z.string()).min(1, "Select at least one legal area"),
  jurisdiction: z.enum(["federal", "oromia"]),
  forum: z.string().optional(),
  caseNumber: z.string().optional(),
  stage: z.string().min(1, "Stage required"),
  status: z.enum(["open", "in_progress", "closed", "archived"]),
  description: z.string().optional(),
  relatedCaseIds: z.string().optional(),
});

export type CaseFormValues = z.infer<typeof caseFormSchema>;