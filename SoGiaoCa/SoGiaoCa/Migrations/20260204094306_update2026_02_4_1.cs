using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_02_4_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_LinhDocHai_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "ViTriLinhId");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LinhDocHai_ViTriCongTac_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.DropIndex(
                name: "IX_LinhDocHai_ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.DropColumn(
                name: "ViTriLinhId",
                schema: "SGCs",
                table: "LinhDocHai");
        }
    }
}
