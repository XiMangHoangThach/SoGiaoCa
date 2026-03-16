using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpDateDB_2025_12_30 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyAnCaChiTiet_CauHinhCa_MaCa",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet");

            migrationBuilder.RenameColumn(
                name: "MaCa",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                newName: "MaCaId");

            migrationBuilder.RenameIndex(
                name: "IX_DangKyAnCaChiTiet_MaCa",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                newName: "IX_DangKyAnCaChiTiet_MaCaId");

            migrationBuilder.AddColumn<string>(
                name: "MaCa",
                schema: "SGCs",
                table: "LoaiCong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyAnCaChiTiet_CauHinhCa_MaCaId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "MaCaId",
                principalSchema: "SGCs",
                principalTable: "CauHinhCa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyAnCaChiTiet_CauHinhCa_MaCaId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet");

            migrationBuilder.DropColumn(
                name: "MaCa",
                schema: "SGCs",
                table: "LoaiCong");

            migrationBuilder.RenameColumn(
                name: "MaCaId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                newName: "MaCa");

            migrationBuilder.RenameIndex(
                name: "IX_DangKyAnCaChiTiet_MaCaId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                newName: "IX_DangKyAnCaChiTiet_MaCa");

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyAnCaChiTiet_CauHinhCa_MaCa",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "MaCa",
                principalSchema: "SGCs",
                principalTable: "CauHinhCa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
