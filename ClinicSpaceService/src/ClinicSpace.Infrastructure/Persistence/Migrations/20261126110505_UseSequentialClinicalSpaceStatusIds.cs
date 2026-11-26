using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseSequentialClinicalSpaceStatusIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "ClinicalSpaceStatusIdSequence",
                startValue: 1000L,
                maxValue: 9999999L);

            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "Id" TYPE character varying(10)
                    USING ('CSS' || nextval('"ClinicalSpaceStatusIdSequence"')::text);
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "Id" SET DEFAULT ('CSS' || nextval('"ClinicalSpaceStatusIdSequence"')::text);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE "clinical_space_statuses" ALTER COLUMN "Id" DROP DEFAULT;
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "Id" TYPE uuid USING md5("Id")::uuid;
                """);

            migrationBuilder.DropSequence(
                name: "ClinicalSpaceStatusIdSequence");
        }
    }
}
