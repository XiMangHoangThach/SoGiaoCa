using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update_2026_01_151 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KipGiaoId",
                schema: "SGCs",
                table: "GiaoCa",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "KipNhanId",
                schema: "SGCs",
                table: "GiaoCa",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KipGiaoId",
                schema: "SGCs",
                table: "GiaoCa");

            migrationBuilder.DropColumn(
                name: "KipNhanId",
                schema: "SGCs",
                table: "GiaoCa");
        }
    }
}
