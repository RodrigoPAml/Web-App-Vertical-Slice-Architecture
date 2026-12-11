CREATE TABLE IF NOT EXISTS "Logs" (
    "Id"             BIGSERIAL    NOT NULL,
    "Severity"       INTEGER      NOT NULL,
    "Type"           INTEGER      NOT NULL,
    "SubType"        INTEGER      NOT NULL,
    "Message"        TEXT         NOT NULL,
    "IpAddress"      VARCHAR(45)  NULL,
    "ResponsibleId"  UUID         NULL,
    "AffectedUserId" UUID         NULL,
    "AffectedBoardId" BIGINT      NULL,
    "AffectedTaskId" BIGINT       NULL,
    "CreatedAt"      TIMESTAMP    NOT NULL DEFAULT NOW(),

    CONSTRAINT "PK_Logs" PRIMARY KEY ("Id"),

    CONSTRAINT "FK_Logs_ResponsibleId"   FOREIGN KEY ("ResponsibleId")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Logs_AffectedUserId"  FOREIGN KEY ("AffectedUserId")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Logs_AffectedBoardId" FOREIGN KEY ("AffectedBoardId")
        REFERENCES "Boards" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Logs_AffectedTaskId"  FOREIGN KEY ("AffectedTaskId")
        REFERENCES "Tasks" ("Id") ON DELETE SET NULL
);

CREATE TABLE IF NOT EXISTS "LogDetails" (
    "Id"              BIGSERIAL    NOT NULL,
    "LogId"           BIGINT       NOT NULL,
    "Details"         TEXT         NOT NULL,
    "DetailsDataType" VARCHAR(255) NOT NULL,

    CONSTRAINT "PK_LogDetails"     PRIMARY KEY ("Id"),
    CONSTRAINT "FK_LogDetails_Log" FOREIGN KEY ("LogId")
        REFERENCES "Logs" ("Id") ON DELETE CASCADE
);

CREATE INDEX "IX_Logs_Severity"        ON "Logs" ("Severity");
CREATE INDEX "IX_Logs_Type"            ON "Logs" ("Type");
CREATE INDEX "IX_Logs_SubType"         ON "Logs" ("SubType");
CREATE INDEX "IX_Logs_ResponsibleId"   ON "Logs" ("ResponsibleId");
CREATE INDEX "IX_Logs_AffectedUserId"  ON "Logs" ("AffectedUserId");
CREATE INDEX "IX_Logs_AffectedBoardId" ON "Logs" ("AffectedBoardId");
CREATE INDEX "IX_Logs_AffectedTaskId"  ON "Logs" ("AffectedTaskId");
CREATE INDEX "IX_Logs_CreatedAt"       ON "Logs" ("CreatedAt");
CREATE INDEX "IX_LogDetails_LogId"     ON "LogDetails" ("LogId");
