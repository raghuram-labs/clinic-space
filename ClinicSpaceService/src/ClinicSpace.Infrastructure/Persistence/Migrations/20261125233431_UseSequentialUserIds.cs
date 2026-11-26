using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UseSequentialUserIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateSequence(
                name: "UserIdSequence",
                startValue: 1000L);

            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_statuses_users_ActionTakenBy",
                table: "clinical_space_statuses");

            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_requests_users_RequestedBy",
                table: "clinical_space_requests");

            migrationBuilder.Sql(
                """
                ALTER TABLE "users"
                    ALTER COLUMN "Id" TYPE character varying(36) USING "Id"::text;
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "ActionTakenBy" TYPE character varying(36) USING "ActionTakenBy"::text;
                ALTER TABLE "clinical_space_requests"
                    ALTER COLUMN "RequestedBy" TYPE character varying(36) USING "RequestedBy"::text;
                ALTER TABLE "users"
                    ALTER COLUMN "Id" SET DEFAULT ('MP' || nextval('"UserIdSequence"')::text);
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_statuses_users_ActionTakenBy",
                table: "clinical_space_statuses",
                column: "ActionTakenBy",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_requests_users_RequestedBy",
                table: "clinical_space_requests",
                column: "RequestedBy",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_statuses_users_ActionTakenBy",
                table: "clinical_space_statuses");

            migrationBuilder.DropForeignKey(
                name: "FK_clinical_space_requests_users_RequestedBy",
                table: "clinical_space_requests");

            migrationBuilder.Sql(
                """
                ALTER TABLE "users" ALTER COLUMN "Id" DROP DEFAULT;
                ALTER TABLE "users"
                    ALTER COLUMN "Id" TYPE uuid USING "Id"::uuid;
                ALTER TABLE "clinical_space_statuses"
                    ALTER COLUMN "ActionTakenBy" TYPE uuid USING "ActionTakenBy"::uuid;
                ALTER TABLE "clinical_space_requests"
                    ALTER COLUMN "RequestedBy" TYPE uuid USING "RequestedBy"::uuid;
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_statuses_users_ActionTakenBy",
                table: "clinical_space_statuses",
                column: "ActionTakenBy",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_clinical_space_requests_users_RequestedBy",
                table: "clinical_space_requests",
                column: "RequestedBy",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropSequence(
                name: "UserIdSequence");
        }
    }
}
