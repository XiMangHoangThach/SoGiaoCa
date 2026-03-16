using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update_2026_01_14 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");

            migrationBuilder.DropColumn(
                name: "CongViecId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");

            migrationBuilder.AddColumn<bool>(
                name: "IsDiLam",
                schema: "SGCs",
                table: "LoaiCong",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<int>(
                name: "CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                column: "CongViecChuanHoaId",
                principalSchema: "SGCs",
                principalTable: "CongViecChuanHoa",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");

            migrationBuilder.DropColumn(
                name: "IsDiLam",
                schema: "SGCs",
                table: "LoaiCong");

            migrationBuilder.AlterColumn<int>(
                name: "CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CongViecId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "int",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                column: "CongViecChuanHoaId",
                principalSchema: "SGCs",
                principalTable: "CongViecChuanHoa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
