# Route Inventory

## Public/Auth
- / (home)
- /auth/sign-in
- /auth/register, /auth/register/public, /auth/register/lawyer
- /auth/forgot-password, /auth/reset-password, /auth/verify-email
- /auth/licence-application, /auth/pending-verification, /auth/suspended
- /public-chat

## Lawyer (verified lawyer only)
- /lawyer (dashboard)
- /cases, /cases/new, /cases/[id], /cases/[id]/edit, /cases/archived, /cases/closed
- /lawyer/case-development
- /documents
- /research
- /drafting
- /evidence
- /appointments
- /calendar
- /contacts
- /tasks
- /notifications
- /subscription
- /settings

## Administration (admin/super_admin)
- /admin (dashboard)
- /admin/users
- /admin/verification
- /admin/library
- /admin/reports
- /admin/audit
- /admin/config