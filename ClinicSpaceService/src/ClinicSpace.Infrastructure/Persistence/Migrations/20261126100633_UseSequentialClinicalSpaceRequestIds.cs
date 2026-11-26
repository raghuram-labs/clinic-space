using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseSequentialClinicalSpaceRequestIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "ClinicalSpaceRequestIdSequence",
                startValue: 1000L);

            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_statuses_clinical_space_requests_ClinicalSpa~",
                table: "clinical_space_statuses");

            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_requests"
                    ALTER COLUMN "Id" TYPE character varying(36) USING "Id"::text;
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "ClinicalSpaceRequestId" TYPE character varying(36) USING "ClinicalSpaceRequestId"::text;
                ALTER TABLE "clinical_space_requests"
                    ALTER COLUMN "Id" SET DEFAULT ('CSR' || nextval('"ClinicalSpaceRequestIdSequence"')::text);
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_statuses_clinical_space_requests_ClinicalSpa~",
                table: "clinical_space_statuses",
                column: "ClinicalSpaceRequestId",
                principalTable: "clinical_space_requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1
                        FROM "clinical_space_requests"
                        WHERE "Id" !~* '^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$'
                    ) THEN
                        RAISE EXCEPTION 'Cannot revert request IDs to UUID while generated CSR IDs exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_statuses_clinical_space_requests_ClinicalSpa~",
                table: "clinical_space_statuses");

            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_requests" ALTER COLUMN "Id" DROP DEFAULT;
                ALTER TABLE "clinical_space_requests"
                    ALTER COLUMN "Id" TYPE uuid USING "Id"::uuid;
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "ClinicalSpaceRequestId" TYPE uuid USING "ClinicalSpaceRequestId"::uuid;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_statuses_clinical_space_requests_ClinicalSpa~",
                table: "clinical_space_statuses",
                column: "ClinicalSpaceRequestId",
                principalTable: "clinical_space_requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.DropSequence(
                name: "ClinicalSpaceRequestIdSequence");
        }
    }
}
