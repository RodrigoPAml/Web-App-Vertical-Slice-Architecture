-- Tokens invalidated before they expire (logout). A token is rejected when its Jti is here.
-- Rows can be deleted once ExpiresAt has passed, because an expired token is rejected anyway.
CREATE TABLE IF NOT EXISTS "RevokedTokens" (
    "Jti"       VARCHAR(64) NOT NULL,
    "UserId"    UUID        NULL,
    "ExpiresAt" TIMESTAMP   NOT NULL,
    "RevokedAt" TIMESTAMP   NOT NULL DEFAULT NOW(),

    CONSTRAINT "PK_RevokedTokens" PRIMARY KEY ("Jti"),
    CONSTRAINT "FK_RevokedTokens_User" FOREIGN KEY ("UserId")
        REFERENCES "Users" ("Id") ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS "IX_RevokedTokens_ExpiresAt" ON "RevokedTokens" ("ExpiresAt");
