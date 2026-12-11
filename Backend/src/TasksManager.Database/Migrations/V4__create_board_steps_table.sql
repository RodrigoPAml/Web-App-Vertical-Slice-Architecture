CREATE TABLE IF NOT EXISTS "BoardSteps" (
    "Id"        BIGSERIAL     NOT NULL,
    "BoardId"   BIGINT        NOT NULL,
    "Name"      VARCHAR(255)  NOT NULL,
    "Order"     INTEGER       NOT NULL,
    "CreatedAt" TIMESTAMP     NOT NULL DEFAULT NOW(),
    "CreatedBy" UUID          NULL,
    "UpdatedAt" TIMESTAMP     NOT NULL DEFAULT NOW(),
    "UpdatedBy" UUID          NULL,
    "Deleted"   BOOLEAN       NOT NULL DEFAULT FALSE,

    CONSTRAINT "PK_BoardSteps" PRIMARY KEY ("Id"),

    CONSTRAINT "FK_BoardSteps_Board" FOREIGN KEY ("BoardId")
        REFERENCES "Boards" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_BoardSteps_CreatedBy" FOREIGN KEY ("CreatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_BoardSteps_UpdatedBy" FOREIGN KEY ("UpdatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);

-- Order is unique per board among non-deleted steps
CREATE UNIQUE INDEX IF NOT EXISTS "UQ_BoardSteps_Board_Order"
    ON "BoardSteps" ("BoardId", "Order") WHERE "Deleted" = FALSE;

CREATE INDEX IF NOT EXISTS "IX_BoardSteps_BoardId" ON "BoardSteps" ("BoardId");
