using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class updateDb2026_01_23 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GiaoCaGiaiQuyetId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GiaoCaGiaiQuyetId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");
        }
    }
}
