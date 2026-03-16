using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_0128_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.AddColumn<int>(
                name: "GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KetQuaXuLy",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_VanDeTonDong_GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "GiaoCaGocId");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "GiaoCaGocId",
                principalSchema: "SGCs",
                principalTable: "GiaoCa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "GiaoCaId",
                principalSchema: "SGCs",
                principalTable: "GiaoCa",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.DropIndex(
                name: "IX_GiaoCa_VanDeTonDong_GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.DropColumn(
                name: "GiaoCaGocId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.DropColumn(
                name: "KetQuaXuLy",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "GiaoCaId",
                principalSchema: "SGCs",
                principalTable: "GiaoCa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
