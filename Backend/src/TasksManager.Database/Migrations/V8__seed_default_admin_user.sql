-- Default admin user (Profile 1 = Admin). Password: teste12345 (bcrypt, work factor 13).
-- Change this password after the first login.
INSERT INTO "Users" ("Name", "Email", "Password", "Profile", "Active")
SELECT 'rodrigo',
       'rpamaral@inf.ufsm.br',
       '$2a$13$.wi0ST9OcPqHDvBdxqRi0OasdHic4Z4K.45U9OU.wH7CkzeU6Uv1G',
       1,
       TRUE
WHERE NOT EXISTS (SELECT 1 FROM "Users" WHERE "Email" = 'rpamaral@inf.ufsm.br');
