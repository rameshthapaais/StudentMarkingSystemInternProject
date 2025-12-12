using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MarkingSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class push_changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "3aaead72-3202-47ff-a14a-0191e816e7a7");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "47cce2a9-3274-462f-83f3-ca9f01be67ca");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "59deb130-c107-4457-b178-e5c1b44484b1");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "75680f5c-722e-4430-b657-2fc4353e8db5", "2", "Teacher", "TEACHER" },
                    { "8f197adf-9d9d-43de-bc12-8a46253eedd1", "3", "Student", "STUDENT" },
                    { "c6c19c5e-1fc0-4199-9e9f-7deb5221148d", "1", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "75680f5c-722e-4430-b657-2fc4353e8db5");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8f197adf-9d9d-43de-bc12-8a46253eedd1");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c6c19c5e-1fc0-4199-9e9f-7deb5221148d");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "3aaead72-3202-47ff-a14a-0191e816e7a7", "2", "Teacher", "TEACHER" },
                    { "47cce2a9-3274-462f-83f3-ca9f01be67ca", "1", "Admin", "ADMIN" },
                    { "59deb130-c107-4457-b178-e5c1b44484b1", "3", "Student", "STUDENT" }
                });
        }
    }
}
