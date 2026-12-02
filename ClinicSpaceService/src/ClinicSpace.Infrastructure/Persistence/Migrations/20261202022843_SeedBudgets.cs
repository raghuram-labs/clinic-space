using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedBudgets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "budgets",
                columns: new[] { "Id", "CostCode", "CreatedAt", "EmailId", "FirstName", "LastName", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { 1000, 1010, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "lee.wilson@example.nhs.uk", "Lee", "Wilson", 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1001, 1020, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "casey.hughes@example.nhs.uk", "Casey", "Hughes", 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1002, 1030, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "taylor.patel@example.nhs.uk", "Taylor", "Patel", 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 1003, 1040, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "drew.cooper@example.nhs.uk", "Drew", "Cooper", 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.Sql("SELECT setval('\"BudgetIdSequence\"', (SELECT MAX(\"Id\") FROM budgets));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "budgets",
                keyColumn: "Id",
                keyValue: 1000);

            migrationBuilder.DeleteData(
                table: "budgets",
                keyColumn: "Id",
                keyValue: 1001);

            migrationBuilder.DeleteData(
                table: "budgets",
                keyColumn: "Id",
                keyValue: 1002);

            migrationBuilder.DeleteData(
                table: "budgets",
                keyColumn: "Id",
                keyValue: 1003);
        }
    }
}
