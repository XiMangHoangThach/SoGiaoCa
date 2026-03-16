using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class update2026_0126_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PersonKipTruc",
                schema: "SGCs");

            migrationBuilder.DropColumn(
                name: "MoTa",
                schema: "SGCs",
                table: "KipTruc");

            migrationBuilder.AddColumn<int>(
                name: "KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayBatDauChuKy",
                schema: "SGCs",
                table: "KipTruc",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "KipTrucId");

            migrationBuilder.CreateIndex(
                name: "IX_KipTruc_QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc",
                column: "QuyTacXoayCaId");

            migrationBuilder.AddForeignKey(
                name: "FK_KipTruc_QuyTacXoayCa_QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc",
                column: "QuyTacXoayCaId",
                principalSchema: "SGCs",
                principalTable: "QuyTacXoayCa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "KipTrucId",
                principalSchema: "SGCs",
                principalTable: "KipTruc",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_KipTruc_QuyTacXoayCa_QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_KipTruc_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropIndex(
                name: "IX_KipTruc_QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc");

            migrationBuilder.DropColumn(
                name: "KipTrucId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropColumn(
                name: "NgayBatDauChuKy",
                schema: "SGCs",
                table: "KipTruc");

            migrationBuilder.DropColumn(
                name: "QuyTacXoayCaId",
                schema: "SGCs",
                table: "KipTruc");

            migrationBuilder.AddColumn<string>(
                name: "MoTa",
                schema: "SGCs",
                table: "KipTruc",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "PersonKipTruc",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KipTrucId = table.Column<int>(type: "int", nullable: false),
                    QuyTacXoayCaId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NgayBatDauChuKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NhanSuId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    ViTriCongTacMacDinhId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PersonKipTruc", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PersonKipTruc_KipTruc_KipTrucId",
                        column: x => x.KipTrucId,
                        principalSchema: "SGCs",
                        principalTable: "KipTruc",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PersonKipTruc_QuyTacXoayCa_QuyTacXoayCaId",
                        column: x => x.QuyTacXoayCaId,
                        principalSchema: "SGCs",
                        principalTable: "QuyTacXoayCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_KipTrucId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "KipTrucId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_QuyTacXoayCaId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "QuyTacXoayCaId");
        }
    }
}
