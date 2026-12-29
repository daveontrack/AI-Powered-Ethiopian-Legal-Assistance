export const mockTasks = [
  { id: "t1", title: "Review contract draft", due: "2027-01-10", status: "open", caseId: "case-001" },
  { id: "t2", title: "Prepare witness list", due: "2026-12-30", status: "overdue", caseId: "case-002" },
  { id: "t3", title: "File appeal memo", due: "2027-02-01", status: "open", caseId: "case-003" },
];

export const mockAppointments = [
  { id: "a1", title: "Hearing — Synthetic tenancy", date: "2027-01-15", type: "court", caseId: "case-001" },
  { id: "a2", title: "Client meeting", date: "2027-01-20", type: "client", caseId: "case-002" },
];

export const mockContacts = [
  { id: "c1", name: "Client A (synthetic)", email: "clienta@example.com", phone: "+251900000001", role: "client" },
  { id: "c2", name: "Witness B (synthetic)", email: "witnessb@example.com", phone: "+251900000002", role: "witness" },
];

export const mockNotifications = [
  { id: "n1", title: "New hearing scheduled", body: "Hearing on 2027-01-15", read: false, createdAt: "2026-12-28" },
  { id: "n2", title: "Document processed", body: "OCR complete for case-001", read: true, createdAt: "2026-12-27" },
];

export const mockDocuments = [
  { id: "d1", name: "Complaint (synthetic).pdf", caseId: "case-001", status: "processed", uploadedAt: "2026-11-05" },
  { id: "d2", name: "Contract (synthetic).docx", caseId: "case-002", status: "pending", uploadedAt: "2026-11-22" },
];

export const mockResearch = [
  { id: "r1", query: "tenancy eviction notice", result: "General: notice period rules apply (synthetic).", sources: ["Synthetic Proclamation Art. 5"] },
];

export const mockDrafts = [
  { id: "dr1", title: "Complaint draft (synthetic)", caseId: "case-001", status: "draft_not_reviewed", updatedAt: "2026-12-20" },
];

export const mockEvidence = [
  { id: "e1", title: "Lease agreement (synthetic)", caseId: "case-001", type: "document" },
];

export const mockAdminUsers = [
  { id: "u1", name: "Lawyer One (synthetic)", email: "lawyer1@example.com", role: "lawyer", status: "active" },
  { id: "u2", name: "Public User (synthetic)", email: "public1@example.com", role: "public", status: "active" },
];

export const mockPendingVerifications = [
  { id: "v1", applicant: "Applicant X (synthetic)", licenceNumber: "LIC-001", submittedAt: "2026-12-20", status: "pending" },
];

export const mockLibrarySources = [
  { id: "ls1", name: "Synthetic Proclamation No. 1/2026", jurisdiction: "federal", status: "published", verifiedBy: "Admin A" },
  { id: "ls2", name: "Synthetic Oromia Regulation", jurisdiction: "oromia", status: "draft", verifiedBy: "-" },
];

export const mockAuditLogs = [
  { id: "al1", actor: "admin@example.com", action: "verify_licence", target: "v1", at: "2026-12-28T10:00:00Z" },
  { id: "al2", actor: "superadmin@example.com", action: "update_plan", target: "plan-1", at: "2026-12-27T09:00:00Z" },
];

export const mockConversations = [
  { id: "conv1", title: "Tenancy question (synthetic)", updatedAt: "2026-12-28" },
  { id: "conv2", title: "Employment rights (synthetic)", updatedAt: "2026-12-26" },
];