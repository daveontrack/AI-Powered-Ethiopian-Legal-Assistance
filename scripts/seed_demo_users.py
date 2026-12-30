import datetime
import json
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

roles = [
    ("public", "Public User", "public@ethiopianlegal.test", "Public@12345"),
    ("lawyer_pending", "Pending Lawyer", "lawyerpending@ethiopianlegal.test", "Pending@12345"),
    ("lawyer", "Demo Lawyer", "lawyer@ethiopianlegal.test", "Lawyer@12345"),
    ("admin", "Demo Admin", "admin@ethiopianlegal.test", "Admin@12345"),
    ("super_admin", "Demo Super Admin", "superadmin@ethiopianlegal.test", "Super@12345"),
]

for role, name, email, password in roles:
    uid = str(uuid.uuid4())
    app_meta = json.dumps({"provider": "email", "providers": ["email"]})
    user_meta = json.dumps(
        {
            "sub": uid,
            "email": email,
            "email_verified": True,
            "phone_verified": False,
            "display_name": name,
        }
    )
    identity_data = json.dumps(
        {
            "sub": uid,
            "email": email,
            "email_verified": True,
            "phone_verified": False,
            "display_name": name,
        }
    )

    # Skip if email already exists.
    cur.execute('SELECT "Id" FROM legal.user_profiles WHERE "Email"=%s', (email,))
    if cur.fetchone():
        print("exists:", email, role)
        continue

    cur.execute(
        '''INSERT INTO auth.users
           (instance_id, id, aud, role, email, encrypted_password, email_confirmed_at,
            raw_app_meta_data, raw_user_meta_data, created_at, updated_at)
           VALUES ('00000000-0000-0000-0000-000000000000', %s, 'authenticated', 'authenticated', %s,
                   crypt(%s, gen_salt('bf')), %s, %s::jsonb, %s::jsonb, %s, %s)''',
        (uid, email, password, now, app_meta, user_meta, now, now),
    )
    cur.execute(
        '''INSERT INTO auth.identities
           (id, user_id, provider_id, identity_data, provider, last_sign_in_at, created_at, updated_at)
           VALUES (%s, %s, %s, %s::jsonb, 'email', %s, %s, %s)''',
        (str(uuid.uuid4()), uid, uid, identity_data, now, now, now),
    )
    cur.execute(
        '''INSERT INTO legal.user_profiles
           ("Id","DisplayName","Email","PhoneNumber","Role","Status","CreatedAt","UpdatedAt")
           VALUES (%s,%s,%s,%s,%s,'active',%s,%s)''',
        (uid, name, email, "+251911000000", role, now, now),
    )
    print("created:", email, role)

conn.commit()
cur.execute('SELECT "Email","Role","Status" FROM legal.user_profiles ORDER BY "Role";')
for row in cur.fetchall():
    print(row)
cur.close()
conn.close()
