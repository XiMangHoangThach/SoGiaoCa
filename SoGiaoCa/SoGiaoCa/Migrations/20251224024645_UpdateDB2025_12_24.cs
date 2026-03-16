using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB2025_12_24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte>(
                name: "LoaiHinh",
                schema: "SGCs",
                table: "ViTriCongTac_NhaAnCa",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LoaiHinh",
                schema: "SGCs",
                table: "ViTriCongTac_NhaAnCa");
        }
    }
}
