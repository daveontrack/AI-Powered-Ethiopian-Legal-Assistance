# API Integration Specification (Frontend)

## Base
- Base URL: NEXT_PUBLIC_API_BASE_URL (default /api)
- Mock mode: NEXT_PUBLIC_USE_MOCKS (default true). Mock mode is shown in the header.
- Auth: Bearer token stored in localStorage (mock). Real API will use secure session/JWT.

## Required operations
### Auth
- POST /auth/sign-in {email,password} -> {user,token}
- POST /auth/register {email,password,role} -> {user}
- POST /auth/forgot-password {email}
- POST /auth/reset-password {token,password}
- POST /auth/verify-email {token}
- POST /lawyers/licence-application (multipart) -> {application}
- GET /lawyers/licence-status -> {status}

### Cases
- GET /cases?search=&status=&jurisdiction=&sort=&page=&pageSize=
- POST /cases {title,clientName,otherParties,side,legalAreas,jurisdiction,forum,caseNumber,stage,status,description,relatedCaseIds}
- GET /cases/{id}
- PUT /cases/{id}
- GET /cases/archived, /cases/closed

### Documents
- GET /cases/{id}/documents
- POST /documents (multipart, max 25MB) -> {document,uploadStatus}
- GET /documents/{id}, /documents/{id}/extracted-text
- PUT /documents/{id}/correction

### Evidence, Research, Drafting, Appointments, Tasks, Contacts, Notifications
- Standard CRUD with pagination and filtering.

### Public chat
- POST /public/chat {conversationId?,message,language} -> {reply,citations,quota}
- GET /public/conversations, DELETE /public/conversations/{id}
- GET /public/quota -> {used,limit,resetAt}

### Admin
- GET /admin/users, GET /admin/users/{id}, POST suspend/reactivate
- GET /admin/licence-applications, POST approve/reject/request-info
- GET /admin/library/sources, POST upload, PUT metadata, POST publish/withdraw, GET indexing status
- GET /admin/reports/*, GET /admin/audit
- GET/PUT /admin/config (masked secrets)

## Error handling
- 401 -> redirect to sign-in
- 403 -> forbidden screen
- 404 -> not found
- 422 -> validation errors shown per field
- 429 -> rate limit message
- 5xx/network -> retry + preserve form data

## File upload
- Max 25MB per file. Formats: PDF, DOCX, JPEG, PNG.
- Malware scan and OCR results come from backend; frontend does not claim status.

## Background processing
- Document OCR/indexing status polled from backend.