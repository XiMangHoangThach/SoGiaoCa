using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpDateDB_2026_01_06_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DangKyAnCaChiTiet_Person_PersonId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet");

            migrationBuilder.DropForeignKey(
                name: "FK_DinhMucDocHai_NhanSu_Person_CaNhanId",
                schema: "SGCs",
                table: "DinhMucDocHai_NhanSu");

            migrationBuilder.DropForeignKey(
                name: "FK_DuLieuChamCong_Person_NhanSuId",
                schema: "SGCs",
                table: "DuLieuChamCong");

            migrationBuilder.DropForeignKey(
                name: "FK_DuLieuRavaoCongTy_Person_CaNhanId",
                schema: "SGCs",
                table: "DuLieuRavaoCongTy");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_Person_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoCa");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoCa_Person_NguoiNhanId",
                schema: "SGCs",
                table: "GiaoCa");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoViec_Person_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropForeignKey(
                name: "FK_GiaoViec_Person_NguoiThucHienId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropForeignKey(
                name: "FK_LichTrucMacDinh_Person_NhanSuId",
                schema: "SGCs",
                table: "LichTrucMacDinh");

            migrationBuilder.DropForeignKey(
                name: "FK_LichTrucThucTe_Person_NhanSuThucTeId",
                schema: "SGCs",
                table: "LichTrucThucTe");

            migrationBuilder.DropForeignKey(
                name: "FK_LinhDocHai_Person_CaNhanId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.DropForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_Person_PersonId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuXinNghiPhep_Person_NguoiPheDuyetId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep");

            migrationBuilder.DropForeignKey(
                name: "FK_PhieuXinNghiPhep_Person_NguoiXinNghiId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep");

            migrationBuilder.DropForeignKey(
                name: "FK_ViTriCongTac_Organization_OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac");

            migrationBuilder.DropTable(
                name: "OrganizationTitlePersonDto",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "OrganizationTitle",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "Person",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "Organization",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "Title",
                schema: "ORGs");

            migrationBuilder.DropIndex(
                name: "IX_ViTriCongTac_OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac");

            migrationBuilder.DropIndex(
                name: "IX_PhieuXinNghiPhep_NguoiPheDuyetId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep");

            migrationBuilder.DropIndex(
                name: "IX_PhieuXinNghiPhep_NguoiXinNghiId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep");

            migrationBuilder.DropIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_PersonId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro");

            migrationBuilder.DropIndex(
                name: "IX_LinhDocHai_CaNhanId",
                schema: "SGCs",
                table: "LinhDocHai");

            migrationBuilder.DropIndex(
                name: "IX_LichTrucThucTe_NhanSuThucTeId",
                schema: "SGCs",
                table: "LichTrucThucTe");

            migrationBuilder.DropIndex(
                name: "IX_LichTrucMacDinh_NhanSuId",
                schema: "SGCs",
                table: "LichTrucMacDinh");

            migrationBuilder.DropIndex(
                name: "IX_GiaoViec_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropIndex(
                name: "IX_GiaoViec_NguoiThucHienId",
                schema: "SGCs",
                table: "GiaoViec");

            migrationBuilder.DropIndex(
                name: "IX_GiaoCa_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoCa");

            migrationBuilder.DropIndex(
                name: "IX_GiaoCa_NguoiNhanId",
                schema: "SGCs",
                table: "GiaoCa");

            migrationBuilder.DropIndex(
                name: "IX_DuLieuRavaoCongTy_CaNhanId",
                schema: "SGCs",
                table: "DuLieuRavaoCongTy");

            migrationBuilder.DropIndex(
                name: "IX_DuLieuChamCong_NhanSuId",
                schema: "SGCs",
                table: "DuLieuChamCong");

            migrationBuilder.DropIndex(
                name: "IX_DinhMucDocHai_NhanSu_CaNhanId",
                schema: "SGCs",
                table: "DinhMucDocHai_NhanSu");

            migrationBuilder.DropIndex(
                name: "IX_DangKyAnCaChiTiet_PersonId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ORGs");

            migrationBuilder.AddColumn<int>(
                name: "OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Organization",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Level = table.Column<int>(type: "int", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    TaxIdentificationNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TreeUri = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Organization", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Organization_Organization_ParentId",
                        column: x => x.ParentId,
                        principalSchema: "ORGs",
                        principalTable: "Organization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Person",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    BirthPlaceId = table.Column<int>(type: "int", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FamilyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IdNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Sex = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Title",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Title", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationTitle",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    TitleId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    Level = table.Column<byte>(type: "tinyint", nullable: true),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationTitle", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationTitle_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "ORGs",
                        principalTable: "Organization",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrganizationTitle_Title_TitleId",
                        column: x => x.TitleId,
                        principalSchema: "ORGs",
                        principalTable: "Title",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationTitlePersonDto",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrganizationTitleId = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationTitlePersonDto", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationTitlePersonDto_OrganizationTitle_OrganizationTitleId",
                        column: x => x.OrganizationTitleId,
                        principalSchema: "ORGs",
                        principalTable: "OrganizationTitle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrganizationTitlePersonDto_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ViTriCongTac_OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuXinNghiPhep_NguoiPheDuyetId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep",
                column: "NguoiPheDuyetId");

            migrationBuilder.CreateIndex(
                name: "IX_PhieuXinNghiPhep_NguoiXinNghiId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep",
                column: "NguoiXinNghiId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_PersonId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_LinhDocHai_CaNhanId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "CaNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucThucTe_NhanSuThucTeId",
                schema: "SGCs",
                table: "LichTrucThucTe",
                column: "NhanSuThucTeId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucMacDinh_NhanSuId",
                schema: "SGCs",
                table: "LichTrucMacDinh",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViec_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "NguoiGiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViec_NguoiThucHienId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "NguoiThucHienId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "NguoiGiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_NguoiNhanId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "NguoiNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuRavaoCongTy_CaNhanId",
                schema: "SGCs",
                table: "DuLieuRavaoCongTy",
                column: "CaNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuChamCong_NhanSuId",
                schema: "SGCs",
                table: "DuLieuChamCong",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_DinhMucDocHai_NhanSu_CaNhanId",
                schema: "SGCs",
                table: "DinhMucDocHai_NhanSu",
                column: "CaNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyAnCaChiTiet_PersonId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Organization_ParentId",
                schema: "ORGs",
                table: "Organization",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTitle_OrganizationId",
                schema: "ORGs",
                table: "OrganizationTitle",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTitle_TitleId",
                schema: "ORGs",
                table: "OrganizationTitle",
                column: "TitleId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTitlePersonDto_OrganizationTitleId",
                schema: "ORGs",
                table: "OrganizationTitlePersonDto",
                column: "OrganizationTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTitlePersonDto_PersonId",
                schema: "ORGs",
                table: "OrganizationTitlePersonDto",
                column: "PersonId");

            migrationBuilder.AddForeignKey(
                name: "FK_DangKyAnCaChiTiet_Person_PersonId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "PersonId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DinhMucDocHai_NhanSu_Person_CaNhanId",
                schema: "SGCs",
                table: "DinhMucDocHai_NhanSu",
                column: "CaNhanId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DuLieuChamCong_Person_NhanSuId",
                schema: "SGCs",
                table: "DuLieuChamCong",
                column: "NhanSuId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DuLieuRavaoCongTy_Person_CaNhanId",
                schema: "SGCs",
                table: "DuLieuRavaoCongTy",
                column: "CaNhanId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_Person_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "NguoiGiaoId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoCa_Person_NguoiNhanId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "NguoiNhanId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoViec_Person_NguoiGiaoId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "NguoiGiaoId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GiaoViec_Person_NguoiThucHienId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "NguoiThucHienId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_LichTrucMacDinh_Person_NhanSuId",
                schema: "SGCs",
                table: "LichTrucMacDinh",
                column: "NhanSuId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LichTrucThucTe_Person_NhanSuThucTeId",
                schema: "SGCs",
                table: "LichTrucThucTe",
                column: "NhanSuThucTeId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LinhDocHai_Person_CaNhanId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "CaNhanId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Person_ViTriCongTac_VaiTro_Person_PersonId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "PersonId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuXinNghiPhep_Person_NguoiPheDuyetId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep",
                column: "NguoiPheDuyetId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PhieuXinNghiPhep_Person_NguoiXinNghiId",
                schema: "SGCs",
                table: "PhieuXinNghiPhep",
                column: "NguoiXinNghiId",
                principalSchema: "ORGs",
                principalTable: "Person",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ViTriCongTac_Organization_OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac",
                column: "OrganizationId",
                principalSchema: "ORGs",
                principalTable: "Organization",
                principalColumn: "Id");
        }
    }
}
