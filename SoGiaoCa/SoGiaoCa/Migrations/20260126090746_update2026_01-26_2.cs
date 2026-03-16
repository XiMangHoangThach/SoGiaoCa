using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_0126_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_CapQuanLy_CapQuanLyId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Person_ViTriCongTac_VaiTro",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.RenameTable(
                name: "Person_ViTriCongTac_VaiTro",
                schema: "SGCs",
                newName: "PersonViTriCongTacKipTrucVaiTro",
                newSchema: "SGCs");

            migrationBuilder.RenameIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_ViTriCongTacId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                newName: "IX_PersonViTriCongTacKipTrucVaiTro_ViTriCongTacId");

            migrationBuilder.RenameIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                newName: "IX_PersonViTriCongTacKipTrucVaiTro_VaiTroId");

            migrationBuilder.RenameIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_KipTrucId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                newName: "IX_PersonViTriCongTacKipTrucVaiTro_KipTrucId");

            migrationBuilder.RenameIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_CapQuanLyId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                newName: "IX_PersonViTriCongTacKipTrucVaiTro_CapQuanLyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PersonViTriCongTacKipTrucVaiTro",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_CapQuanLy_CapQuanLyId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                column: "CapQuanLyId",
                principalSchema: "SGCs",
                principalTable: "CapQuanLy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                column: "KipTrucId",
                principalSchema: "SGCs",
                principalTable: "KipTruc",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                column: "VaiTroId",
                principalSchema: "SGCs",
                principalTable: "VaiTro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro",
                column: "ViTriCongTacId",
                principalSchema: "SGCs",
                principalTable: "ViTriCongTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_CapQuanLy_CapQuanLyId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_PersonViTriCongTacKipTrucVaiTro_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PersonViTriCongTacKipTrucVaiTro",
                schema: "SGCs",
                table: "PersonViTriCongTacKipTrucVaiTro");

            migrationBuilder.RenameTable(
                name: "PersonViTriCongTacKipTrucVaiTro",
                schema: "SGCs",
                newName: "Person_ViTriCongTac_VaiTro",
                newSchema: "SGCs");

            migrationBuilder.RenameIndex(
                name: "IX_PersonViTriCongTacKipTrucVaiTro_ViTriCongTacId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                newName: "IX_Person_ViTriCongTac_VaiTro_ViTriCongTacId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonViTriCongTacKipTrucVaiTro_VaiTroId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                newName: "IX_Person_ViTriCongTac_VaiTro_VaiTroId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonViTriCongTacKipTrucVaiTro_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                newName: "IX_Person_ViTriCongTac_VaiTro_KipTrucId");

            migrationBuilder.RenameIndex(
                name: "IX_PersonViTriCongTacKipTrucVaiTro_CapQuanLyId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                newName: "IX_Person_ViTriCongTac_VaiTro_CapQuanLyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Person_ViTriCongTac_VaiTro",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_CapQuanLy_CapQuanLyId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "CapQuanLyId",
                principalSchema: "SGCs",
                principalTable: "CapQuanLy",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "KipTrucId",
                principalSchema: "SGCs",
                principalTable: "KipTruc",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "VaiTroId",
                principalSchema: "SGCs",
                principalTable: "VaiTro",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "ViTriCongTacId",
                principalSchema: "SGCs",
                principalTable: "ViTriCongTac",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
