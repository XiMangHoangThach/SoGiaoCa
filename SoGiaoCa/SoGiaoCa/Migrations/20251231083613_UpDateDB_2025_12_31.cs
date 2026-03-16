using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpDateDB_2025_12_31 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MaCa",
                schema: "SGCs",
                table: "LoaiCong");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MaCa",
                schema: "SGCs",
                table: "LoaiCong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
