using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MarkingSystem.API.Migrations
{
    /// <inheritdoc />
    public partial class changetest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                    { "7c41f077-436b-4eed-9a46-bb7773a45915", "3", "Student", "STUDENT" },
                    { "c39b34f9-4826-4498-8e12-a87fa9c4b210", "2", "Teacher", "TEACHER" },
                    { "f3a5cc52-a346-4efa-8b19-3d07b4b1fe91", "1", "Admin", "ADMIN" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "7c41f077-436b-4eed-9a46-bb7773a45915");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "c39b34f9-4826-4498-8e12-a87fa9c4b210");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f3a5cc52-a346-4efa-8b19-3d07b4b1fe91");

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
    }
}
