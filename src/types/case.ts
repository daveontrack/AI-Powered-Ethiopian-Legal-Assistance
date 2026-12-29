export type CaseStatus = "open" | "in_progress" | "closed" | "archived";

export interface LegalCase {
  id: string;
  title: string;
  clientName: string;
  legalArea: string;
  jurisdiction: "federal" | "oromia";
  stage: string;
  status: CaseStatus;
  side: "plaintiff" | "defendant" | "applicant" | "respondent" | "unknown";
  createdAt: string;
  updatedAt: string;
  nextHearing?: string;
}