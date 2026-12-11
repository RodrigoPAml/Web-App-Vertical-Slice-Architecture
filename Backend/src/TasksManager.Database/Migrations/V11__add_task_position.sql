-- Position of a task inside its step (1 = top). Lets users order the tasks of a step.
ALTER TABLE "Tasks" ADD COLUMN IF NOT EXISTS "Position" INTEGER NOT NULL DEFAULT 0;

-- Existing tasks keep their current order (creation order) inside each step.
UPDATE "Tasks" t
SET "Position" = r.rn
FROM (
    SELECT "Id", ROW_NUMBER() OVER (PARTITION BY "StepId" ORDER BY "CreatedAt", "Id") AS rn
    FROM "Tasks"
) r
WHERE t."Id" = r."Id" AND t."Position" = 0;
