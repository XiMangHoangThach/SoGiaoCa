using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpDateDB_2026_01_06 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonKipTruc_Person_NhanSuId",
                schema: "SGCs",
                table: "PersonKipTruc");

            migrationBuilder.DropIndex(
                name: "IX_PersonKipTruc_NhanSuId",
                schema: "SGCs",
                table: "PersonKipTruc");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_NhanSuId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "NhanSuId");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonKipTruc_Person_NhanSuId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "NhanSuId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
