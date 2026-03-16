using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_02_4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Nam",
                schema: "SGCs",
                table: "DanhMucVatTuDocHai",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Thang",
                schema: "SGCs",
                table: "DanhMucVatTuDocHai",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "DonGia",
                schema: "SGCs",
                table: "ChiTiet_LinhDocHai",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Nam",
                schema: "SGCs",
                table: "DanhMucVatTuDocHai");

            migrationBuilder.DropColumn(
                name: "Thang",
                schema: "SGCs",
                table: "DanhMucVatTuDocHai");

            migrationBuilder.DropColumn(
                name: "DonGia",
                schema: "SGCs",
                table: "ChiTiet_LinhDocHai");
        }
    }
}
