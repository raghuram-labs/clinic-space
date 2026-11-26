using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseIntegerBudgetIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence<int>(
                name: "BudgetIdSequence",
                startValue: 1000);

            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_requests"
                    DROP CONSTRAINT "FK_clinical_space_requests_budgets_BudgetId";
                DROP INDEX "IX_clinical_space_requests_BudgetId";

                CREATE TEMP TABLE "_budget_id_map" ON COMMIT DROP AS
                SELECT "Id" AS "OldId",
                       (ROW_NUMBER() OVER (ORDER BY "Id") + 999)::integer AS "NewId"
                FROM "budgets";

                ALTER TABLE "budgets" ADD COLUMN "NewId" integer;
                UPDATE "budgets" AS budget
                SET "NewId" = id_map."NewId"
                FROM "_budget_id_map" AS id_map
                WHERE budget."Id" = id_map."OldId";

                ALTER TABLE "clinical_space_requests" ADD COLUMN "NewBudgetId" integer;
                UPDATE "clinical_space_requests" AS request
                SET "NewBudgetId" = id_map."NewId"
                FROM "_budget_id_map" AS id_map
                WHERE request."BudgetId" = id_map."OldId";

                ALTER TABLE "budgets" DROP CONSTRAINT "PK_budgets";
                ALTER TABLE "budgets" DROP COLUMN "Id";
                ALTER TABLE "budgets" RENAME COLUMN "NewId" TO "Id";
                ALTER TABLE "budgets" ALTER COLUMN "Id" SET NOT NULL;
                ALTER TABLE "budgets" ALTER COLUMN "Id"
                    SET DEFAULT nextval('"BudgetIdSequence"');
                ALTER TABLE "budgets" ADD CONSTRAINT "PK_budgets" PRIMARY KEY ("Id");

                ALTER TABLE "clinical_space_requests" DROP COLUMN "BudgetId";
                ALTER TABLE "clinical_space_requests" RENAME COLUMN "NewBudgetId" TO "BudgetId";
                ALTER TABLE "clinical_space_requests" ALTER COLUMN "BudgetId" SET NOT NULL;
                ALTER TABLE "clinical_space_requests"
                    ADD CONSTRAINT "FK_clinical_space_requests_budgets_BudgetId"
                    FOREIGN KEY ("BudgetId") REFERENCES "budgets" ("Id") ON DELETE RESTRICT;
                CREATE INDEX "IX_clinical_space_requests_BudgetId"
                    ON "clinical_space_requests" ("BudgetId");

                SELECT setval(
                    '"BudgetIdSequence"',
                    COALESCE((SELECT MAX("Id") FROM "budgets"), 999) + 1,
                    false);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_requests"
                    DROP CONSTRAINT "FK_clinical_space_requests_budgets_BudgetId";
                DROP INDEX "IX_clinical_space_requests_BudgetId";

                CREATE TEMP TABLE "_budget_id_map" ON COMMIT DROP AS
                SELECT "Id" AS "OldId",
                       (substr(md5('budget-' || "Id"::text), 1, 8) || '-' ||
                        substr(md5('budget-' || "Id"::text), 9, 4) || '-' ||
                        substr(md5('budget-' || "Id"::text), 13, 4) || '-' ||
                        substr(md5('budget-' || "Id"::text), 17, 4) || '-' ||
                        substr(md5('budget-' || "Id"::text), 21, 12))::uuid AS "NewId"
                FROM "budgets";

                ALTER TABLE "budgets" ADD COLUMN "NewId" uuid;
                UPDATE "budgets" AS budget
                SET "NewId" = id_map."NewId"
                FROM "_budget_id_map" AS id_map
                WHERE budget."Id" = id_map."OldId";

                ALTER TABLE "clinical_space_requests" ADD COLUMN "NewBudgetId" uuid;
                UPDATE "clinical_space_requests" AS request
                SET "NewBudgetId" = id_map."NewId"
                FROM "_budget_id_map" AS id_map
                WHERE request."BudgetId" = id_map."OldId";

                ALTER TABLE "budgets" ALTER COLUMN "Id" DROP DEFAULT;
                ALTER TABLE "budgets" DROP CONSTRAINT "PK_budgets";
                ALTER TABLE "budgets" DROP COLUMN "Id";
                ALTER TABLE "budgets" RENAME COLUMN "NewId" TO "Id";
                ALTER TABLE "budgets" ALTER COLUMN "Id" SET NOT NULL;
                ALTER TABLE "budgets" ADD CONSTRAINT "PK_budgets" PRIMARY KEY ("Id");

                ALTER TABLE "clinical_space_requests" DROP COLUMN "BudgetId";
                ALTER TABLE "clinical_space_requests" RENAME COLUMN "NewBudgetId" TO "BudgetId";
                ALTER TABLE "clinical_space_requests" ALTER COLUMN "BudgetId" SET NOT NULL;
                ALTER TABLE "clinical_space_requests"
                    ADD CONSTRAINT "FK_clinical_space_requests_budgets_BudgetId"
                    FOREIGN KEY ("BudgetId") REFERENCES "budgets" ("Id") ON DELETE RESTRICT;
                CREATE INDEX "IX_clinical_space_requests_BudgetId"
                    ON "clinical_space_requests" ("BudgetId");

                DROP SEQUENCE "BudgetIdSequence";
                """);
        }
    }
}
