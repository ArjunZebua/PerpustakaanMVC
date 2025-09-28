using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Perpustakaan.Migrations
{
    /// <inheritdoc />
    public partial class ZZ : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "Peminjamans",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<DateTime>(
                name: "TanggalKembali",
                table: "Peminjamans",
                type: "datetime(6)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Peminjamans");

            migrationBuilder.DropColumn(
                name: "TanggalKembali",
                table: "Peminjamans");
        }
    }
}
