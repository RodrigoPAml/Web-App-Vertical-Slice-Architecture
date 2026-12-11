CREATE TABLE IF NOT EXISTS "Tasks" (
    "Id"          BIGSERIAL     NOT NULL,
    "BoardId"     BIGINT        NOT NULL,
    "StepId"      BIGINT        NOT NULL,
    "Title"       VARCHAR(255)  NOT NULL,
    "Description" TEXT          NULL,
    "CreatedAt"   TIMESTAMP     NOT NULL DEFAULT NOW(),
    "CreatedBy"   UUID          NULL,
    "UpdatedAt"   TIMESTAMP     NOT NULL DEFAULT NOW(),
    "UpdatedBy"   UUID          NULL,
    "Deleted"     BOOLEAN       NOT NULL DEFAULT FALSE,

    CONSTRAINT "PK_Tasks"      PRIMARY KEY ("Id"),

    CONSTRAINT "FK_Tasks_Board" FOREIGN KEY ("BoardId")
        REFERENCES "Boards" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_Tasks_Step" FOREIGN KEY ("StepId")
        REFERENCES "BoardSteps" ("Id") ON DELETE RESTRICT,
    CONSTRAINT "FK_Tasks_CreatedBy" FOREIGN KEY ("CreatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Tasks_UpdatedBy" FOREIGN KEY ("UpdatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_Tasks_BoardId" ON "Tasks" ("BoardId");
CREATE INDEX IF NOT EXISTS "IX_Tasks_StepId"  ON "Tasks" ("StepId");
