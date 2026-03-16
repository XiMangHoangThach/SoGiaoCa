using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class updateDb2026_01_231 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ThoiGianNhan",
                schema: "SGCs",
                table: "GiaoCa",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThoiGianNhan",
                schema: "SGCs",
                table: "GiaoCa");
        }
    }
}
