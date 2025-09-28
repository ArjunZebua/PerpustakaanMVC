using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Perpustakaan.Migrations
{
    /// <inheritdoc />
    public partial class AZ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "Email", "Password" },
                values: new object[] { "admin@gmail.com", "adminArjun123" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: 1,
                columns: new[] { "Email", "Password" },
                values: new object[] { "admin@example.com", "admin123" });
        }
    }
}
