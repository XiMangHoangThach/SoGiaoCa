using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class Update_2025_12_12_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "SGCs");

            migrationBuilder.EnsureSchema(
                name: "ORGs");

            migrationBuilder.CreateTable(
                name: "CapQuanLy",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenCapQuanLy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GiaTriCap = table.Column<byte>(type: "tinyint", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CapQuanLy", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CauHinhCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaCa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenCa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GioBatDau = table.Column<TimeSpan>(type: "time", nullable: false),
                    GioKetThuc = table.Column<TimeSpan>(type: "time", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CauHinhCa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CongViecChuanHoa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongViecChuanHoa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DanhMucVatTuDocHai",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaVatTu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenVatTu = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DonViTinh = table.Column<int>(type: "int", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DanhMucVatTuDocHai", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FileDinhKem",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DuongDanFile = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    TenFile = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LoaiFile = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FileDinhKem", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "KipTruc",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaKip = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    TenKip = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KipTruc", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LoaiCong",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeSoQuyDoiCong = table.Column<double>(type: "float", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoaiCong", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NhaAnCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ten = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiaDiem = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SoLuongSuatAnToiDa = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NhaAnCa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Organization",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    TaxIdentificationNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: true),
                    TreeUri = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Level = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                    FirstName = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FamilyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true),
                    Sex = table.Column<byte>(type: "tinyint", nullable: false),
                    BirthPlaceId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "QuyTacXoayCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaQuyTac = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TenQuyTac = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SoNgayTrongChuKy = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuyTacXoayCa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Title",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Title", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "VaiTro",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenVaiTro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaVaiTro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VaiTro", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ViTriCongTac",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenViTri = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ToChucId = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViTriCongTac", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViTriCongTac_Organization_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "ORGs",
                        principalTable: "Organization",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DangKyAnCaChiTiet",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    NhaAnId = table.Column<int>(type: "int", nullable: true),
                    MaCa = table.Column<int>(type: "int", nullable: false),
                    NgayDangKy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ChiPhiAnCa = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    SoSuatAn = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DangKyAnCaChiTiet", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DangKyAnCaChiTiet_CauHinhCa_MaCa",
                        column: x => x.MaCa,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DangKyAnCaChiTiet_NhaAnCa_NhaAnId",
                        column: x => x.NhaAnId,
                        principalSchema: "SGCs",
                        principalTable: "NhaAnCa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DangKyAnCaChiTiet_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DinhMucDocHai_NhanSu",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaNhanId = table.Column<int>(type: "int", nullable: true),
                    MucHuongDocHai = table.Column<int>(type: "int", nullable: true),
                    DonGia = table.Column<decimal>(type: "decimal(18,0)", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinhMucDocHai_NhanSu", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DinhMucDocHai_NhanSu_Person_CaNhanId",
                        column: x => x.CaNhanId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DuLieuChamCong",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanSuId = table.Column<int>(type: "int", nullable: false),
                    NgayChamCong = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaCaId = table.Column<int>(type: "int", nullable: true),
                    ThoiGianVao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ThoiGianRa = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoaiCongId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuLieuChamCong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuLieuChamCong_CauHinhCa_MaCaId",
                        column: x => x.MaCaId,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DuLieuChamCong_LoaiCong_LoaiCongId",
                        column: x => x.LoaiCongId,
                        principalSchema: "SGCs",
                        principalTable: "LoaiCong",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DuLieuChamCong_Person_NhanSuId",
                        column: x => x.NhanSuId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DuLieuRavaoCongTy",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaNhanId = table.Column<int>(type: "int", nullable: true),
                    ThoiGian = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LoaiRaVao = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ViTriID = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DuLieuRavaoCongTy", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DuLieuRavaoCongTy_Person_CaNhanId",
                        column: x => x.CaNhanId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "LinhDocHai",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KyTinhLuong = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                    CaNhanId = table.Column<int>(type: "int", nullable: false),
                    MucHuongDocHai = table.Column<int>(type: "int", nullable: true),
                    SoNgayCongDocHaiThucTe = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TongTienDuocHuong = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TongTienHangDaLinh = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TongTienHangConThuaThieu = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    TrangThaiQuyetToan = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhDocHai", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LinhDocHai_Person_CaNhanId",
                        column: x => x.CaNhanId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PhieuXinNghiPhep",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiXinNghiId = table.Column<int>(type: "int", nullable: true),
                    NguoiPheDuyetId = table.Column<int>(type: "int", nullable: true),
                    TuNgay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DenNgay = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LyDoNghi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PhieuXinNghiPhep", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PhieuXinNghiPhep_Person_NguoiPheDuyetId",
                        column: x => x.NguoiPheDuyetId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PhieuXinNghiPhep_Person_NguoiXinNghiId",
                        column: x => x.NguoiXinNghiId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BuocXoayCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QuyTacXoayCaId = table.Column<int>(type: "int", nullable: false),
                    ThuTu = table.Column<int>(type: "int", nullable: false),
                    SoNgayThucHien = table.Column<int>(type: "int", nullable: false),
                    MaCaId = table.Column<int>(type: "int", nullable: true),
                    IsNgayNghi = table.Column<bool>(type: "bit", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BuocXoayCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BuocXoayCa_QuyTacXoayCa_QuyTacXoayCaId",
                        column: x => x.QuyTacXoayCaId,
                        principalSchema: "SGCs",
                        principalTable: "QuyTacXoayCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PersonKipTruc",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NhanSuId = table.Column<int>(type: "int", nullable: false),
                    KipTrucId = table.Column<int>(type: "int", nullable: false),
                    QuyTacXoayCaId = table.Column<int>(type: "int", nullable: false),
                    NgayBatDauChuKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                        name: "FK_PersonKipTruc_Person_NhanSuId",
                        column: x => x.NhanSuId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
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

            migrationBuilder.CreateTable(
                name: "OrganizationTitle",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    OrganizationId = table.Column<int>(type: "int", nullable: false),
                    TitleId = table.Column<int>(type: "int", nullable: false),
                    Level = table.Column<byte>(type: "tinyint", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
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
                name: "CongViecChuanHoa_ViTriCongTac",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CongViecId = table.Column<int>(type: "int", nullable: true),
                    STT = table.Column<int>(type: "int", nullable: true),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: true),
                    NoiDung = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ViecMacDinh = table.Column<int>(type: "int", nullable: false),
                    CongViecChuanHoaId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CongViecChuanHoa_ViTriCongTac", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoa_CongViecChuanHoaId",
                        column: x => x.CongViecChuanHoaId,
                        principalSchema: "SGCs",
                        principalTable: "CongViecChuanHoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CongViecChuanHoa_ViTriCongTac_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GiaoCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayGiaoCa = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CaGiaoId = table.Column<int>(type: "int", nullable: false),
                    CaNhanId = table.Column<int>(type: "int", nullable: false),
                    NguoiGiaoId = table.Column<int>(type: "int", nullable: false),
                    NguoiNhanId = table.Column<int>(type: "int", nullable: true),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: false),
                    TrangThaiGiaoCa = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ThoiGianGiao = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaoCa_CauHinhCa_CaGiaoId",
                        column: x => x.CaGiaoId,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaoCa_CauHinhCa_CaNhanId",
                        column: x => x.CaNhanId,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaoCa_Person_NguoiGiaoId",
                        column: x => x.NguoiGiaoId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaoCa_Person_NguoiNhanId",
                        column: x => x.NguoiNhanId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaoCa_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichTrucMacDinh",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayApDung = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaCaId = table.Column<int>(type: "int", nullable: false),
                    NhanSuId = table.Column<int>(type: "int", nullable: false),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: false),
                    MaKipTruc = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichTrucMacDinh", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichTrucMacDinh_CauHinhCa_MaCaId",
                        column: x => x.MaCaId,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichTrucMacDinh_Person_NhanSuId",
                        column: x => x.NhanSuId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichTrucMacDinh_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichTrucThucTe",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NgayTruc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MaCaId = table.Column<int>(type: "int", nullable: false),
                    NhanSuThucTeId = table.Column<int>(type: "int", nullable: false),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichTrucThucTe", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichTrucThucTe_CauHinhCa_MaCaId",
                        column: x => x.MaCaId,
                        principalSchema: "SGCs",
                        principalTable: "CauHinhCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichTrucThucTe_Person_NhanSuThucTeId",
                        column: x => x.NhanSuThucTeId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LichTrucThucTe_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Person_ViTriCongTac_VaiTro",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: false),
                    DoUuTien = table.Column<byte>(type: "tinyint", nullable: false),
                    VaiTroId = table.Column<int>(type: "int", nullable: false),
                    CapQuanLyId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Person_ViTriCongTac_VaiTro", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Person_ViTriCongTac_VaiTro_CapQuanLy_CapQuanLyId",
                        column: x => x.CapQuanLyId,
                        principalSchema: "SGCs",
                        principalTable: "CapQuanLy",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_ViTriCongTac_VaiTro_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_ViTriCongTac_VaiTro_VaiTro_VaiTroId",
                        column: x => x.VaiTroId,
                        principalSchema: "SGCs",
                        principalTable: "VaiTro",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Person_ViTriCongTac_VaiTro_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ViTriCongTac_NhaAnCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ViTriCongTacId = table.Column<int>(type: "int", nullable: true),
                    NhaAnCaId = table.Column<int>(type: "int", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ViTriCongTac_NhaAnCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ViTriCongTac_NhaAnCa_NhaAnCa_NhaAnCaId",
                        column: x => x.NhaAnCaId,
                        principalSchema: "SGCs",
                        principalTable: "NhaAnCa",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ViTriCongTac_NhaAnCa_ViTriCongTac_ViTriCongTacId",
                        column: x => x.ViTriCongTacId,
                        principalSchema: "SGCs",
                        principalTable: "ViTriCongTac",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChiTiet_LinhDocHai",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LinhDocHaiID = table.Column<int>(type: "int", nullable: false),
                    VatTuId = table.Column<int>(type: "int", nullable: false),
                    SoLuong = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    ThanhTien = table.Column<decimal>(type: "decimal(18,0)", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChiTiet_LinhDocHai", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChiTiet_LinhDocHai_DanhMucVatTuDocHai_VatTuId",
                        column: x => x.VatTuId,
                        principalSchema: "SGCs",
                        principalTable: "DanhMucVatTuDocHai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChiTiet_LinhDocHai_LinhDocHai_LinhDocHaiID",
                        column: x => x.LinhDocHaiID,
                        principalSchema: "SGCs",
                        principalTable: "LinhDocHai",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationTitlePersonDto",
                schema: "ORGs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    PersonId = table.Column<int>(type: "int", nullable: false),
                    OrganizationTitleId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationTitlePerson", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationTitlePerson_OrganizationTitle_OrganizationTitleId",
                        column: x => x.OrganizationTitleId,
                        principalSchema: "ORGs",
                        principalTable: "OrganizationTitle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrganizationTitlePerson_Person_PersonId",
                        column: x => x.PersonId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiaoViec",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NguoiGiaoId = table.Column<int>(type: "int", nullable: false),
                    NguoiThucHienId = table.Column<int>(type: "int", nullable: true),
                    CongViecId = table.Column<int>(type: "int", nullable: true),
                    NoiDungGiaoViec = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ThoiHanHoanThanh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TyLeHoanThanh = table.Column<double>(type: "float", nullable: true),
                    TrangThaiXacNhanViec = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThaiGiaoViec = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    GioBatDau = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioKetThuc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaoViec_CongViecChuanHoa_ViTriCongTac_CongViecId",
                        column: x => x.CongViecId,
                        principalSchema: "SGCs",
                        principalTable: "CongViecChuanHoa_ViTriCongTac",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GiaoViec_Person_NguoiGiaoId",
                        column: x => x.NguoiGiaoId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GiaoViec_Person_NguoiThucHienId",
                        column: x => x.NguoiThucHienId,
                        principalSchema: "ORGs",
                        principalTable: "Person",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "GiaoCa_HoatDongTrongCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoCaId = table.Column<int>(type: "int", nullable: false),
                    CongViecId = table.Column<int>(type: "int", nullable: true),
                    NoiDungHoatDong = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TyLeHoanThanh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CongViecChuanHoaId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoCa_HoatDongTrongCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaoCa_HoatDongTrongCa_CongViecChuanHoa_CongViecChuanHoaId",
                        column: x => x.CongViecChuanHoaId,
                        principalSchema: "SGCs",
                        principalTable: "CongViecChuanHoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GiaoCa_HoatDongTrongCa_GiaoCa_GiaoCaId",
                        column: x => x.GiaoCaId,
                        principalSchema: "SGCs",
                        principalTable: "GiaoCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GiaoCa_VanDeTonDong",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoCaId = table.Column<int>(type: "int", nullable: false),
                    CongViecId = table.Column<int>(type: "int", nullable: true),
                    NoiDungTonDong = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    MucDoKhan = table.Column<int>(type: "int", nullable: false),
                    TrangThaiXuLy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GiaoCa_VanDeTonDong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GiaoCa_VanDeTonDong_CongViecChuanHoa_ViTriCongTac_CongViecId",
                        column: x => x.CongViecId,
                        principalSchema: "SGCs",
                        principalTable: "CongViecChuanHoa_ViTriCongTac",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GiaoCa_VanDeTonDong_GiaoCa_GiaoCaId",
                        column: x => x.GiaoCaId,
                        principalSchema: "SGCs",
                        principalTable: "GiaoCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichSuGiaoCa",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoCaId = table.Column<int>(type: "int", nullable: false),
                    TrangThaiTiepNhan = table.Column<int>(type: "int", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichSuGiaoCa", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LichSuGiaoCa_GiaoCa_GiaoCaId",
                        column: x => x.GiaoCaId,
                        principalSchema: "SGCs",
                        principalTable: "GiaoCa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DinhKem_GiaoViec",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFileDinhKem = table.Column<int>(type: "int", nullable: false),
                    IdGiaoViec = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinhKem_GiaoViec", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DinhKem_GiaoViec_FileDinhKem_IdFileDinhKem",
                        column: x => x.IdFileDinhKem,
                        principalSchema: "SGCs",
                        principalTable: "FileDinhKem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DinhKem_GiaoViec_GiaoViec_IdGiaoViec",
                        column: x => x.IdGiaoViec,
                        principalSchema: "SGCs",
                        principalTable: "GiaoViec",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LienKet_GiaoCa_GiaoViec",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GiaoCaId = table.Column<int>(type: "int", nullable: false),
                    GiaoViecId = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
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

            migrationBuilder.CreateTable(
                name: "DinhKem_VanDeTonDong",
                schema: "SGCs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFileDinhKem = table.Column<int>(type: "int", nullable: false),
                    IdVanDeTonDong = table.Column<int>(type: "int", nullable: false),
                    SessionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<short>(type: "smallint", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    ModifiedBy = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinhKem_VanDeTonDong", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DinhKem_VanDeTonDong_FileDinhKem_IdFileDinhKem",
                        column: x => x.IdFileDinhKem,
                        principalSchema: "SGCs",
                        principalTable: "FileDinhKem",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DinhKem_VanDeTonDong_GiaoCa_VanDeTonDong_IdVanDeTonDong",
                        column: x => x.IdVanDeTonDong,
                        principalSchema: "SGCs",
                        principalTable: "GiaoCa_VanDeTonDong",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BuocXoayCa_QuyTacXoayCaId",
                schema: "SGCs",
                table: "BuocXoayCa",
                column: "QuyTacXoayCaId");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTiet_LinhDocHai_LinhDocHaiID",
                schema: "SGCs",
                table: "ChiTiet_LinhDocHai",
                column: "LinhDocHaiID");

            migrationBuilder.CreateIndex(
                name: "IX_ChiTiet_LinhDocHai_VatTuId",
                schema: "SGCs",
                table: "ChiTiet_LinhDocHai",
                column: "VatTuId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViecChuanHoa_ViTriCongTac_CongViecChuanHoaId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                column: "CongViecChuanHoaId");

            migrationBuilder.CreateIndex(
                name: "IX_CongViecChuanHoa_ViTriCongTac_ViTriCongTacId",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                column: "ViTriCongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyAnCaChiTiet_MaCa",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "MaCa");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyAnCaChiTiet_NhaAnId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "NhaAnId");

            migrationBuilder.CreateIndex(
                name: "IX_DangKyAnCaChiTiet_PersonId",
                schema: "SGCs",
                table: "DangKyAnCaChiTiet",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_DinhKem_GiaoViec_IdFileDinhKem",
                schema: "SGCs",
                table: "DinhKem_GiaoViec",
                column: "IdFileDinhKem");

            migrationBuilder.CreateIndex(
                name: "IX_DinhKem_GiaoViec_IdGiaoViec",
                schema: "SGCs",
                table: "DinhKem_GiaoViec",
                column: "IdGiaoViec");

            migrationBuilder.CreateIndex(
                name: "IX_DinhKem_VanDeTonDong_IdFileDinhKem",
                schema: "SGCs",
                table: "DinhKem_VanDeTonDong",
                column: "IdFileDinhKem");

            migrationBuilder.CreateIndex(
                name: "IX_DinhKem_VanDeTonDong_IdVanDeTonDong",
                schema: "SGCs",
                table: "DinhKem_VanDeTonDong",
                column: "IdVanDeTonDong");

            migrationBuilder.CreateIndex(
                name: "IX_DinhMucDocHai_NhanSu_CaNhanId",
                schema: "SGCs",
                table: "DinhMucDocHai_NhanSu",
                column: "CaNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuChamCong_LoaiCongId",
                schema: "SGCs",
                table: "DuLieuChamCong",
                column: "LoaiCongId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuChamCong_MaCaId",
                schema: "SGCs",
                table: "DuLieuChamCong",
                column: "MaCaId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuChamCong_NhanSuId",
                schema: "SGCs",
                table: "DuLieuChamCong",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_DuLieuRavaoCongTy_CaNhanId",
                schema: "SGCs",
                table: "DuLieuRavaoCongTy",
                column: "CaNhanId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_CaGiaoId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "CaGiaoId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_CaNhanId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "CaNhanId");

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
                name: "IX_GiaoCa_ViTriCongTacId",
                schema: "SGCs",
                table: "GiaoCa",
                column: "ViTriCongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_CongViecChuanHoaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "CongViecChuanHoaId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_HoatDongTrongCa_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_HoatDongTrongCa",
                column: "GiaoCaId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_VanDeTonDong_CongViecId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "CongViecId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoCa_VanDeTonDong_GiaoCaId",
                schema: "SGCs",
                table: "GiaoCa_VanDeTonDong",
                column: "GiaoCaId");

            migrationBuilder.CreateIndex(
                name: "IX_GiaoViec_CongViecId",
                schema: "SGCs",
                table: "GiaoViec",
                column: "CongViecId");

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
                name: "IX_LichSuGiaoCa_GiaoCaId",
                schema: "SGCs",
                table: "LichSuGiaoCa",
                column: "GiaoCaId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucMacDinh_MaCaId",
                schema: "SGCs",
                table: "LichTrucMacDinh",
                column: "MaCaId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucMacDinh_NhanSuId",
                schema: "SGCs",
                table: "LichTrucMacDinh",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucMacDinh_ViTriCongTacId",
                schema: "SGCs",
                table: "LichTrucMacDinh",
                column: "ViTriCongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucThucTe_MaCaId",
                schema: "SGCs",
                table: "LichTrucThucTe",
                column: "MaCaId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucThucTe_NhanSuThucTeId",
                schema: "SGCs",
                table: "LichTrucThucTe",
                column: "NhanSuThucTeId");

            migrationBuilder.CreateIndex(
                name: "IX_LichTrucThucTe_ViTriCongTacId",
                schema: "SGCs",
                table: "LichTrucThucTe",
                column: "ViTriCongTacId");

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

            migrationBuilder.CreateIndex(
                name: "IX_LinhDocHai_CaNhanId",
                schema: "SGCs",
                table: "LinhDocHai",
                column: "CaNhanId");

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
                name: "IX_OrganizationTitlePerson_OrganizationTitleId",
                schema: "ORGs",
                table: "OrganizationTitlePersonDto",
                column: "OrganizationTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationTitlePerson_PersonId",
                schema: "ORGs",
                table: "OrganizationTitlePersonDto",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_CapQuanLyId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "CapQuanLyId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_PersonId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "PersonId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_VaiTroId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "VaiTroId");

            migrationBuilder.CreateIndex(
                name: "IX_Person_ViTriCongTac_VaiTro_ViTriCongTacId",
                schema: "SGCs",
                table: "Person_ViTriCongTac_VaiTro",
                column: "ViTriCongTacId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_KipTrucId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "KipTrucId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_NhanSuId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "NhanSuId");

            migrationBuilder.CreateIndex(
                name: "IX_PersonKipTruc_QuyTacXoayCaId",
                schema: "SGCs",
                table: "PersonKipTruc",
                column: "QuyTacXoayCaId");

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
                name: "IX_ViTriCongTac_OrganizationId",
                schema: "SGCs",
                table: "ViTriCongTac",
                column: "OrganizationId");

            migrationBuilder.CreateIndex(
                name: "IX_ViTriCongTac_NhaAnCa_NhaAnCaId",
                schema: "SGCs",
                table: "ViTriCongTac_NhaAnCa",
                column: "NhaAnCaId");

            migrationBuilder.CreateIndex(
                name: "IX_ViTriCongTac_NhaAnCa_ViTriCongTacId",
                schema: "SGCs",
                table: "ViTriCongTac_NhaAnCa",
                column: "ViTriCongTacId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BuocXoayCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "ChiTiet_LinhDocHai",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DangKyAnCaChiTiet",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DinhKem_GiaoViec",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DinhKem_VanDeTonDong",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DinhMucDocHai_NhanSu",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DuLieuChamCong",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DuLieuRavaoCongTy",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "GiaoCa_HoatDongTrongCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LichSuGiaoCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LichTrucMacDinh",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LichTrucThucTe",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LienKet_GiaoCa_GiaoViec",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "OrganizationTitlePersonDto",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "Person_ViTriCongTac_VaiTro",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "PersonKipTruc",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "PhieuXinNghiPhep",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "ViTriCongTac_NhaAnCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "DanhMucVatTuDocHai",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LinhDocHai",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "FileDinhKem",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "GiaoCa_VanDeTonDong",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "LoaiCong",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "GiaoViec",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "OrganizationTitle",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "CapQuanLy",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "VaiTro",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "KipTruc",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "QuyTacXoayCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "NhaAnCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "GiaoCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "CongViecChuanHoa_ViTriCongTac",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "Title",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "CauHinhCa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "Person",
                schema: "ORGs");

            migrationBuilder.DropTable(
                name: "CongViecChuanHoa",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "ViTriCongTac",
                schema: "SGCs");

            migrationBuilder.DropTable(
                name: "Organization",
                schema: "ORGs");
        }
    }
}
