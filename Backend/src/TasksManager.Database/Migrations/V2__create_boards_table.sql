CREATE TABLE IF NOT EXISTS "Boards" (
    "Id"          BIGSERIAL     NOT NULL,
    "Name"        VARCHAR(255)  NOT NULL,
    "Description" TEXT          NULL,
    "CreatedAt"   TIMESTAMP     NOT NULL DEFAULT NOW(),
    "CreatedBy"   UUID          NULL,
    "UpdatedAt"   TIMESTAMP     NOT NULL DEFAULT NOW(),
    "UpdatedBy"   UUID          NULL,
    "Deleted"     BOOLEAN       NOT NULL DEFAULT FALSE,

    CONSTRAINT "PK_Boards"      PRIMARY KEY ("Id"),

    CONSTRAINT "FK_Boards_CreatedBy" FOREIGN KEY ("CreatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_Boards_UpdatedBy" FOREIGN KEY ("UpdatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);
