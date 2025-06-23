using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class authdbupdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "5a1c3d12-4a76-4a43-9c93-7b2f19b91aaf");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d3f29c08-4c65-4e6e-9a13-3b3b4f6f6b5a");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "d9428888-122b-11e1-b85c-61cd3cbb3210");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "5a1c3d12-4a76-4a43-9c93-7b2f19b91aaf", "5a1c3d12-4a76-4a43-9c93-7b2f19b91aaf", "Writer", "WRITER" },
                    { "d3f29c08-4c65-4e6e-9a13-3b3b4f6f6b5a", "d3f29c08-4c65-4e6e-9a13-3b3b4f6f6b5a", "Guest", "GUEST" },
                    { "d9428888-122b-11e1-b85c-61cd3cbb3210", "d9428888-122b-11e1-b85c-61cd3cbb3210", "Reader", "READER" }
                });
        }
    }
}
