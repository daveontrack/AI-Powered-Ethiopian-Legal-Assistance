import datetime
import os
import uuid

import psycopg2


def connection_params():
    env_path = os.path.join(os.path.dirname(os.path.dirname(os.path.abspath(__file__))), ".env")
    conn_str = None
    with open(env_path, encoding="utf-8") as f:
        for line in f:
            if line.startswith("ConnectionStrings__DefaultConnection="):
                conn_str = line.strip().split("=", 1)[1]
                break
    if not conn_str:
        raise RuntimeError("ConnectionStrings__DefaultConnection not found in .env")
    params = {}
    for part in conn_str.split(";"):
        if "=" in part:
            k, v = part.split("=", 1)
            params[k.strip().lower()] = v.strip()
    return params


params = connection_params()
conn = psycopg2.connect(
    host=params["host"],
    port=params.get("port", "5432"),
    dbname=params.get("database", "postgres"),
    user=params["username"],
    password=params["password"],
    sslmode="require",
)
cur = conn.cursor()
now = datetime.datetime.now(datetime.timezone.utc)
lawyer = "0242543f-a6cf-46a4-98b9-90f12c69a5e1"
admin = "a7f45cf5-140c-4f85-8ef0-a35b6e1fc02e"
client = "11111111-1111-1111-1111-111111111111"


def q(sql, vals=()):
    cur.execute(sql, vals)


# Users
for uid, name, email, role in [
    (lawyer, "Dawit Beriso", "dawitberiso406@gmail.com", "lawyer"),
    (admin, "Buffytest Admin", "buffytest.1798550348@mailinator.com", "admin"),
    (client, "Abebe Client", "abebe.client@example.com", "public"),
]:
    q(
        '''INSERT INTO legal.user_profiles ("Id","DisplayName","Email","PhoneNumber","Role","Status","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,'active',%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (uid, name, email, "+251911000000", role, now, now),
    )

# Licence application
q(
    '''INSERT INTO legal.lawyer_licence_applications
       ("Id","ApplicantProfileId","FullName","Email","PhoneNumber","LicenceNumber","LicenceType","ExpiryDate","Status","SubmittedAt","ReviewedAt","ReviewerProfileId","ReviewNotes","CreatedAt","UpdatedAt")
       VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
    (
        "22222222-2222-2222-2222-222222222201",
        lawyer,
        "Dawit Beriso",
        "dawitberiso406@gmail.com",
        "+251911000000",
        "ETH-ADV-2026-001",
        "advocate",
        datetime.date(2028, 12, 31),
        "approved",
        now,
        now,
        admin,
        "Verified sample licence",
        now,
        now,
    ),
)

# Legal sources
sources = [
    ("33333333-3333-3333-3333-333333333301", "Constitution of the Federal Democratic Republic of Ethiopia", "Constitution", "ETH-CONST-1995", "House of Peoples Representatives", "en", "Supreme law of Ethiopia."),
    ("33333333-3333-3333-3333-333333333302", "Ethiopian Civil Code", "Proclamation", "ETH-CIV-1960", "Negarit Gazeta", "en", "Civil code governing obligations and contracts."),
]
for sid, title, stype, ref, body, lang, summary in sources:
    q(
        '''INSERT INTO legal.legal_sources
           ("Id","Title","Jurisdiction","SourceType","ReferenceNumber","IssuingBody","LanguageCode","Summary","PublicationDate","EffectiveDate","Status","IndexStatus","VerifiedAt","VerifiedByProfileId","PublishedAt","PublishedByProfileId","CreatedAt","UpdatedAt")
           VALUES (%s,%s,'federal',%s,%s,%s,%s,%s,%s,%s,'published','indexed',%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (sid, title, stype, ref, body, lang, summary, datetime.date(1995, 8, 21), datetime.date(1995, 8, 21), now, lawyer, now, admin, now, now),
    )
    q(
        '''INSERT INTO legal.legal_source_versions ("Id","SourceId","VersionNumber","ChangeNote","EffectiveFrom","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (str(uuid.uuid5(uuid.NAMESPACE_URL, sid + "v1")), sid, 1, "Initial sample version", datetime.date(1995, 8, 21), now, now),
    )

# Legal articles
articles = [
    ("44444444-4444-4444-4444-444444444401", "33333333-3333-3333-3333-333333333301", "1", "The Constitution", "The Federal Democratic Republic of Ethiopia is a federal state."),
    ("44444444-4444-4444-4444-444444444402", "33333333-3333-3333-3333-333333333302", "119", "Contract formation", "A contract is formed by the agreement of the parties."),
]
for aid, sourceid, num, heading, content in articles:
    vid = str(uuid.uuid5(uuid.NAMESPACE_URL, sourceid + "v1"))
    q(
        '''INSERT INTO legal.legal_articles ("Id","VersionId","ArticleNumber","Heading","Content","Sequence","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (aid, vid, num, heading, content, 1, now, now),
    )

# Cases
cases = [
    ("55555555-5555-5555-5555-555555555501", "Tenancy eviction dispute", "Abebe Client", "plaintiff", "federal", "Tenancy", "open", "Reviewing the lease agreement."),
    ("55555555-5555-5555-5555-555555555502", "Employment termination case", "Marta Employer", "defendant", "oromia", "Labour", "in_progress", "Preparing response to claim."),
    ("55555555-5555-5555-5555-555555555503", "Contract breach claim", "Kebede Trading", "plaintiff", "federal", "Commercial", "closed", "Settled between parties."),
]
for cid, title, clientname, side, jur, stage, status, desc in cases:
    q(
        '''INSERT INTO legal.cases
           ("Id","OwnerProfileId","Title","ClientName","OtherParties","Side","Jurisdiction","Forum","CaseNumber","Stage","Status","Description","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (cid, lawyer, title, clientname, "Other party", side, jur, "Federal High Court", "CASE-" + cid[-3:], stage, status, desc, now, now),
    )

# Case documents
docs = [
    ("66666666-6666-6666-6666-666666666601", cases[0][0], "lease-agreement.pdf", "application/pdf", 120345, "sample/lease-agreement.pdf"),
    ("66666666-6666-6666-6666-666666666602", cases[1][0], "termination-letter.pdf", "application/pdf", 83400, "sample/termination-letter.pdf"),
]
for did, cid, fn, ct, size, key in docs:
    q(
        '''INSERT INTO legal.case_documents
           ("Id","CaseId","FileName","ContentType","SizeBytes","StorageKey","Status","UploadedByProfileId","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,'ready',%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (did, cid, fn, ct, size, key, lawyer, now, now),
    )

# Tasks
tasks = [
    ("77777777-7777-7777-7777-777777777701", "Prepare hearing bundle", "High", "open", cases[0][0]),
    ("77777777-7777-7777-7777-777777777702", "File response statement", "Urgent", "in_progress", cases[1][0]),
    ("77777777-7777-7777-7777-777777777703", "Follow up with client", "Medium", "completed", cases[2][0]),
]
for tid, title, priority, status, cid in tasks:
    q(
        '''INSERT INTO legal.tasks ("Id","OwnerId","Title","Description","Priority","Status","DueAt","CaseId","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (tid, lawyer, title, "Sample task", priority, status, now + datetime.timedelta(days=7), cid, now, now),
    )

# Contacts
contacts = [
    ("88888888-8888-8888-8888-888888888801", "Abebe Client", "client", "individual", "abebe.client@example.com", "+251911111111", "Private client"),
    ("88888888-8888-8888-8888-888888888802", "Federal High Court", "organization", "court", "court@justice.gov.et", "+251911222222", "Court"),
    ("88888888-8888-8888-8888-888888888803", "Marta Witness", "client", "individual", "marta@example.com", "+251911333333", "Witness"),
]
for cid, name, ctype, cat, email, phone, org in contacts:
    q(
        '''INSERT INTO legal.contacts ("Id","OwnerId","Name","ContactType","Category","Email","Phone","Organization","Notes","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (cid, lawyer, name, ctype, cat, email, phone, org, "Sample contact", now, now),
    )

# Notifications
notifs = [
    ("99999999-9999-9999-9999-999999999901", "Case update", "New hearing date set", "case_update"),
    ("99999999-9999-9999-9999-999999999902", "Task reminder", "Prepare hearing bundle", "task"),
    ("99999999-9999-9999-9999-999999999903", "Appointment confirmed", "Client meeting confirmed", "appointment"),
]
for nid, title, body, ntype in notifs:
    q(
        '''INSERT INTO legal.notifications ("Id","RecipientId","Type","Title","Body","Channel","DeliveryStatus","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,'in_app','sent',%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (nid, lawyer, ntype, title, body, now, now),
    )

# Availability + appointments
q(
    '''INSERT INTO legal.availability_slots ("Id","LawyerId","StartAt","EndAt","TimeZone","IsBooked","CreatedAt","UpdatedAt")
       VALUES (%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
    ("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaa01", lawyer, now + datetime.timedelta(days=1), now + datetime.timedelta(days=1, hours=1), "Africa/Addis_Ababa", True, now, now),
)
q(
    '''INSERT INTO legal.appointments ("Id","LawyerId","ClientId","AvailabilitySlotId","StartAt","EndAt","TimeZone","Status","Reason","CreatedAt","UpdatedAt")
       VALUES (%s,%s,%s,%s,%s,%s,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
    ("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbb01", lawyer, client, "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaa01", now + datetime.timedelta(days=1), now + datetime.timedelta(days=1, hours=1), "Africa/Addis_Ababa", "accepted", "Initial consultation", now, now),
)

# Evidence
for eid, title, etype in [
    ("cccccccc-cccc-cccc-cccc-cccccccccc01", "Lease agreement copy", "document"),
    ("cccccccc-cccc-cccc-cccc-cccccccccc02", "Witness photo", "photo"),
]:
    q(
        '''INSERT INTO legal.evidence_records ("Id","OwnerId","CaseId","Title","Description","EvidenceType","Status","AccessLevel","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,%s,'verified','read',%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (eid, lawyer, cases[0][0], title, "Sample evidence", etype, now, now),
    )

# Research
for rid, title, domain in [
    ("dddddddd-dddd-dddd-dddd-dddddddddd01", "Tenancy law research", "civil"),
    ("dddddddd-dddd-dddd-dddd-dddddddddd02", "Labour law research", "labor"),
]:
    q(
        '''INSERT INTO legal.research_projects ("Id","OwnerId","Title","Description","LegalDomain","Status","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,'active',%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (rid, lawyer, title, "Sample research project", domain, now, now),
    )

# Drafts + versions
for did, title, cat in [
    ("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee01", "Lease agreement draft", "contract"),
    ("eeeeeeee-eeee-eeee-eeee-eeeeeeeeee02", "Statement of claim", "pleading"),
]:
    q(
        '''INSERT INTO legal.draft_documents ("Id","OwnerId","Title","Category","Status","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,'draft',%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (did, lawyer, title, cat, now, now),
    )
    vid = str(uuid.uuid5(uuid.NAMESPACE_URL, did + "v1"))
    q(
        '''INSERT INTO legal.draft_versions ("Id","DraftDocumentId","VersionNumber","Content","ChangeNote","CreatedBy","CreatedAt","UpdatedAt")
           VALUES (%s,%s,1,%s,%s,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (vid, did, "Sample draft content for " + title, "Initial version", lawyer, now, now),
    )
    q(
        '''UPDATE legal.draft_documents SET "CurrentVersionId"=%s WHERE "Id"=%s AND "CurrentVersionId" IS NULL''',
        (vid, did),
    )

# System config
for cid, key, val in [
    ("ffffffff-ffff-ffff-ffff-ffffffffff01", "platform_name", "Ethiopian Legal Assistance"),
    ("ffffffff-ffff-ffff-ffff-ffffffffff02", "support_email", "support@example.com"),
]:
    q(
        '''INSERT INTO legal.system_configurations ("Id","Key","Category","Value","IsActive","UpdatedBy","CreatedAt","UpdatedAt")
           VALUES (%s,%s,'general',%s,true,%s,%s,%s) ON CONFLICT ("Id") DO NOTHING''',
        (cid, key, val, admin, now, now),
    )

conn.commit()
print("Seed data inserted.")
for t in [
    "user_profiles", "cases", "case_documents", "tasks", "contacts", "notifications",
    "appointments", "evidence_records", "research_projects", "draft_documents",
    "legal_sources", "legal_articles", "system_configurations",
]:
    cur.execute(f'SELECT count(*) FROM legal."{t}";')
    print(t, cur.fetchone()[0])
cur.close()
conn.close()
