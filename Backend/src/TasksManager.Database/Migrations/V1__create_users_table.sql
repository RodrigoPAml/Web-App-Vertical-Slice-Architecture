CREATE TABLE IF NOT EXISTS "Users" (
    "Id"        UUID          NOT NULL DEFAULT gen_random_uuid(),
    "Name"      VARCHAR(255)  NOT NULL,
    "Email"     VARCHAR(255)  NOT NULL,
    "Password"  TEXT          NOT NULL,
    "Profile"   INTEGER       NOT NULL DEFAULT 0, -- 0 = Normal, 1 = Admin
    "Active"    BOOLEAN       NOT NULL DEFAULT TRUE,
    "CreatedAt" TIMESTAMP     NOT NULL DEFAULT NOW(),
    "CreatedBy" UUID          NULL,
    "UpdatedAt" TIMESTAMP     NOT NULL DEFAULT NOW(),
    "UpdatedBy" UUID          NULL,
    "Deleted"   BOOLEAN       NOT NULL DEFAULT FALSE,

    CONSTRAINT "PK_Users"       PRIMARY KEY ("Id"),
    CONSTRAINT "UQ_Users_Email" UNIQUE ("Email"),

    CONSTRAINT "FK_Users_CreatedBy" FOREIGN KEY ("CreatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Users_UpdatedBy" FOREIGN KEY ("UpdatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_Users_Email" ON "Users" ("Email");