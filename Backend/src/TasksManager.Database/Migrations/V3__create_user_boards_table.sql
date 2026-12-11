CREATE TABLE IF NOT EXISTS "UserBoards" (
    "UserId"      UUID      NOT NULL,
    "BoardId"     BIGINT    NOT NULL,
    "AccessLevel" INTEGER   NOT NULL DEFAULT 0, -- 0 = Read, 1 = Write
    "CreatedAt"   TIMESTAMP NOT NULL DEFAULT NOW(),
    "CreatedBy"   UUID      NULL,
    "UpdatedAt"   TIMESTAMP NOT NULL DEFAULT NOW(),
    "UpdatedBy"   UUID      NULL,

    CONSTRAINT "PK_UserBoards" PRIMARY KEY ("UserId", "BoardId"),

    CONSTRAINT "FK_UserBoards_User"  FOREIGN KEY ("UserId")
        REFERENCES "Users" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_UserBoards_Board" FOREIGN KEY ("BoardId")
        REFERENCES "Boards" ("Id") ON DELETE CASCADE,
    CONSTRAINT "FK_UserBoards_CreatedBy" FOREIGN KEY ("CreatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL,
    CONSTRAINT "FK_UserBoards_UpdatedBy" FOREIGN KEY ("UpdatedBy")
        REFERENCES "Users" ("Id") ON DELETE SET NULL
);

CREATE INDEX IF NOT EXISTS "IX_UserBoards_BoardId" ON "UserBoards" ("BoardId");
