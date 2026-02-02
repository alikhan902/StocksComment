using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebApplication1.Migrations
{
    /// <inheritdoc />
    public partial class DebugPending2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "97d75cb6-1e9f-4bb0-8321-46b22ab8a13a");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "9a6b9a00-ae52-4d84-af93-306559a0109a");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "8a7d1f1a-1c5b-4f9a-8f01-111111111111", "STATIC-ADMIN-001", "Admin", "ADMIN" },
                    { "8a7d1f1a-1c5b-4f9a-8f01-222222222222", "STATIC-USER-001", "User", "USER" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8a7d1f1a-1c5b-4f9a-8f01-111111111111");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "8a7d1f1a-1c5b-4f9a-8f01-222222222222");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "97d75cb6-1e9f-4bb0-8321-46b22ab8a13a", "9b3bdf9f-b188-456a-b248-d8c1a9d3d2a0", "User", "USER" },
                    { "9a6b9a00-ae52-4d84-af93-306559a0109a", "4aabea3a-8a13-416b-99b5-8544675e6667", "Admin", "ADMIN" }
                });
        }
    }
}
