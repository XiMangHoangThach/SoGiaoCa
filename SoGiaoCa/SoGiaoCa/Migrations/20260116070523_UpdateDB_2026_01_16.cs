using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB_2026_01_16 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_HoatDongTrongCa_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa");

            //migrationBuilder.DropTable(
            //    name: "LienKet_GiaoCa_GiaoViec",
            //    schema: "SGCs");

            migrationBuilder.DropIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa");

            migrationBuilder.DropColumn(
                name: "CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa");

            migrationBuilder.AddColumn<int>(
                name: "CaId",
                schema: "SGCs",
                table: "GiaoViec",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayGiaoViec",
                schema: "SGCs",
                table: "GiaoViec",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<int>(
                name: "ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViec_CaId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "CaId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViec_ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "ViTriCongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_CongViecId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "CongViecId");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_HoatDongTrongCa_CongViecChuanHoa_CongViecId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "CongViecId",
                principalSchema: "SGCs",
                principalTable: "CongViecChuanHoa",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoViec_CauHinhCa_CaId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "CaId",
                principalSchema: "SGCs",
                principalTable: "CauHinhCa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoViec_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec",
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
                name: "FK_GiaoCa_HoatDongTrongCa_CongViecChuanHoa_CongViecId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoViec_CauHinhCa_CaId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoViec_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropIndex(
                name: "IX_GiaoViec_CaId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropIndex(
                name: "IX_GiaoViec_ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_CongViecId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa");

            migrationBuilder.DropColumn(
                name: "CaId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropColumn(
                name: "NgayGiaoViec",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropColumn(
                name: "ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.AddColumn<int>(
                name: "CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "LienKet_GiaoCa_GiaoViec",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoCaId = table.Column<int>(type: "int", nullable: false),
                    GiaoViecId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LienKet_GiaoCa_GiaoViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LienKet_GiaoCa_GiaoViec_GiaoCa_GiaoCaId",
                        column: x => x.GiaoCaId,
                        principalSchema: "SGCs",
                        principalTable: "GiaoCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LienKet_GiaoCa_GiaoViec_GiaoViec_GiaoViecId",
                        column: x => x.GiaoViecId,
                        principalSchema: "SGCs",
                        principalTable: "GiaoViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "CongViecChuanHoaId");

            migrationBuilder.CreateIndex(
                name: "IX_LienKet_GiaoCa_GiaoViec_GiaoCaId",
                schema: "SGCs",
                table: "LienKet_GiaoCa_GiaoViec",
                column: "GiaoCaId");

            migrationBuilder.CreateIndex(
                name: "IX_LienKet_GiaoCa_GiaoViec_GiaoViecId",
                schema: "SGCs",
                table: "LienKet_GiaoCa_GiaoViec",
                column: "GiaoViecId");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_HoatDongTrongCa_CongViecChuanHoa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "CongViecChuanHoaId",
                principalSchema: "SGCs",
                principalTable: "CongViecChuanHoa",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
