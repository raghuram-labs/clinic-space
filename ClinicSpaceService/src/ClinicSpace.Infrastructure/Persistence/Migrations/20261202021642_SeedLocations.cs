using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedLocations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "regions",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Staffordshire" },
                    { 2, "Shropshire" },
                    { 3, "West Midlands" },
                    { 4, "Worcestershire" },
                    { 5, "Warwickshire" },
                    { 6, "Derbyshire" },
                    { 7, "Nottinghamshire" },
                    { 8, "Leicestershire" },
                    { 9, "Northamptonshire" },
                    { 10, "Lincolnshire" },
                    { 11, "Herefordshire" }
                });

            migrationBuilder.InsertData(
                table: "sites",
                columns: new[] { "Id", "Name", "RegionId" },
                values: new object[,]
                {
                    { 1, "Stafford Community Health Hub", 1 },
                    { 2, "Cannock Wellbeing Campus", 1 },
                    { 3, "Shrewsbury Integrated Care Centre", 2 },
                    { 4, "Oswestry Community Clinic", 2 },
                    { 5, "Birmingham South Health Centre", 3 },
                    { 6, "Dudley Community Hospital Site", 3 },
                    { 7, "Worcester Riverside Clinic", 4 },
                    { 8, "Redditch Health & Wellbeing Centre", 4 },
                    { 9, "Nuneaton Wellbeing Hub", 5 },
                    { 10, "Leamington Spa Community Clinic", 5 },
                    { 11, "Derby City Health Hub", 6 },
                    { 12, "Chesterfield Community Clinic", 6 },
                    { 13, "Nottingham North Community Centre", 7 },
                    { 14, "Mansfield Health Hub", 7 },
                    { 15, "Leicester Central Clinic", 8 },
                    { 16, "Loughborough Health Campus", 8 },
                    { 17, "Northampton East Clinic", 9 },
                    { 18, "Kettering Community Health Hub", 9 },
                    { 19, "Lincoln City Clinic", 10 },
                    { 20, "Boston Community Health Centre", 10 },
                    { 21, "Hereford Community Clinic", 11 },
                    { 22, "Ross-on-Wye Health Hub", 11 }
                });

            migrationBuilder.InsertData(
                table: "buildings",
                columns: new[] { "Id", "Name", "SiteId" },
                values: new object[,]
                {
                    { 1, "Alder House", 1 },
                    { 2, "Birch House", 1 },
                    { 3, "Cedar House", 2 },
                    { 4, "Hawthorn House", 2 },
                    { 5, "Rowan House", 3 },
                    { 6, "Willow House", 3 },
                    { 7, "Sycamore House", 4 },
                    { 8, "Beech House", 4 },
                    { 9, "Chestnut House", 5 },
                    { 10, "Linden House", 5 },
                    { 11, "Maple House", 6 },
                    { 12, "Oak House", 6 },
                    { 13, "Ash House", 7 },
                    { 14, "Elm House", 7 },
                    { 15, "Juniper House", 8 },
                    { 16, "Yew House", 8 },
                    { 17, "Hazel House", 9 },
                    { 18, "Ivy House", 9 },
                    { 19, "Heather House", 10 },
                    { 20, "Bracken House", 10 },
                    { 21, "Fern House", 11 },
                    { 22, "Meadow House", 11 },
                    { 23, "Brook House", 12 },
                    { 24, "Riverside House", 12 },
                    { 25, "Hilltop House", 13 },
                    { 26, "Parkview House", 13 },
                    { 27, "Orchard House", 14 },
                    { 28, "Rosewood House", 14 },
                    { 29, "Stonebridge House", 15 },
                    { 30, "Kingsgate House", 15 },
                    { 31, "Queensgate House", 16 },
                    { 32, "Regent House", 16 },
                    { 33, "Victoria House", 17 },
                    { 34, "Churchill House", 17 },
                    { 35, "Cavendish House", 18 },
                    { 36, "Lichfield House", 18 },
                    { 37, "Tamworth House", 19 },
                    { 38, "Trent House", 19 },
                    { 39, "Severn House", 20 },
                    { 40, "Avon House", 20 },
                    { 41, "Meridian House", 21 },
                    { 42, "Northgate House", 21 },
                    { 43, "Southgate House", 22 },
                    { 44, "Westfield House", 22 }
                });

            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('regions', 'Id'), (SELECT MAX(\"Id\") FROM regions));");
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('sites', 'Id'), (SELECT MAX(\"Id\") FROM sites));");
            migrationBuilder.Sql("SELECT setval(pg_get_serial_sequence('buildings', 'Id'), (SELECT MAX(\"Id\") FROM buildings));");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "buildings",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "sites",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "regions",
                keyColumn: "Id",
                keyValue: 11);
        }
    }
}
