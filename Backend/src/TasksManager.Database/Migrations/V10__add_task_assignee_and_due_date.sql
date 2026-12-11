-- Who is responsible for a task and when it is due. Both are optional.
ALTER TABLE "Tasks" ADD COLUMN IF NOT EXISTS "AssigneeId" UUID NULL;
ALTER TABLE "Tasks" ADD COLUMN IF NOT EXISTS "DueDate"    DATE NULL;

DO $$
BEGIN
    IF NOT EXISTS (SELECT 1 FROM pg_constraint WHERE conname = 'FK_Tasks_Assignee') THEN
        ALTER TABLE "Tasks"
            ADD CONSTRAINT "FK_Tasks_Assignee" FOREIGN KEY ("AssigneeId")
            REFERENCES "Users" ("Id") ON DELETE SET NULL;
    END IF;
END $$;

CREATE INDEX IF NOT EXISTS "IX_Tasks_AssigneeId" ON "Tasks" ("AssigneeId");
