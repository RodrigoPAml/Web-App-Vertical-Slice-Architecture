CREATE TABLE IF NOT EXISTS "HttpRequestLogs" (
    "Id"          BIGSERIAL     NOT NULL,
    "Method"      VARCHAR(10)   NOT NULL,
    "Path"        VARCHAR(2000) NOT NULL,
    "QueryParams" TEXT          NULL,
    "UserEmail"   VARCHAR(255)  NULL,
    "UserId"      UUID          NULL,
    "StatusCode"  INTEGER       NOT NULL,
    "DurationMs"  INTEGER       NOT NULL,
    "Ip"          VARCHAR(45)   NULL,
    "Origin"      VARCHAR(500)  NULL,
    "Error"       TEXT          NULL,
    "CreatedAt"   TIMESTAMP     NOT NULL DEFAULT NOW(),

    CONSTRAINT "PK_HttpRequestLogs" PRIMARY KEY ("Id"),
    CONSTRAINT "FK_HttpRequestLogs_User" FOREIGN KEY ("UserId")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_HttpRequestLogs_CreatedAt"  ON "HttpRequestLogs" ("CreatedAt");
CREATE INDEX IF NOT EXISTS "IX_HttpRequestLogs_StatusCode" ON "HttpRequestLogs" ("StatusCode");
CREATE INDEX IF NOT EXISTS "IX_HttpRequestLogs_UserId"     ON "HttpRequestLogs" ("UserId");
