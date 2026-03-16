using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_02_4_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinhDocHai_ViTriCongTac_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.AlterColumn<int>(
                name: "ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_LinhDocHai_ViTriCongTac_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "ViTriLinhId",
                principalSchema: "SGCs",
                principalTable: "ViTriCongTac",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinhDocHai_ViTriCongTac_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.AlterColumn<int>(
                name: "ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_LinhDocHai_ViTriCongTac_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "ViTriLinhId",
                principalSchema: "SGCs",
                principalTable: "ViTriCongTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
