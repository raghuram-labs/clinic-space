using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "Id", "CreatedAt", "EmailId", "FirstName", "LastName", "Password", "Role", "Status", "UpdatedAt" },
                values: new object[,]
                {
                    { "MP1000", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "pat.jones@example.nhs.uk", "Pat", "Jones", "AdminPass123", 0, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1001", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "aman.singh@example.nhs.uk", "Aman", "Singh", "AdminPass123", 0, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1002", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "jordan.brown@example.nhs.uk", "Jordan", "Brown", "AdminPass123", 0, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1003", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "riley.green@example.nhs.uk", "Riley", "Green", "AdminPass123", 0, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1004", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "alex.evans@example.nhs.uk", "Alex", "Evans", "Password123!", 1, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1005", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "morgan.wood@example.nhs.uk", "Morgan", "Wood", "Password123!", 1, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1006", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "sara.khan@example.nhs.uk", "Sara", "Khan", "Password123!", 1, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { "MP1007", new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc), "jamie.clarke@example.nhs.uk", "Jamie", "Clarke", "Password123!", 1, 0, new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1000");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1001");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1002");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1003");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1004");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1005");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1006");

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "Id",
                keyValue: "MP1007");
        }
    }
}
