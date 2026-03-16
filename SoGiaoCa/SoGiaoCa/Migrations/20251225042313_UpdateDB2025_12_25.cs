using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB2025_12_25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            

            migrationBuilder.AddColumn<bool>(
                name: "IsMacDinhGiaoCa",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsMacDinhGiaoViec",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.Sql("UPDATE [SGCs].[CongViecChuanHoa_ViTriCongTac] SET IsMacDinhGiaoCa = 1 WHERE ViecMacDinh = 1");
            // Nếu ViecMacDinh = 2 thì IsMacDinhGiaoViec = true
            migrationBuilder.Sql("UPDATE [SGCs].[CongViecChuanHoa_ViTriCongTac] SET IsMacDinhGiaoViec = 1 WHERE ViecMacDinh = 2");

            migrationBuilder.DropColumn(
                name: "ViecMacDinh",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMacDinhGiaoCa",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");

            migrationBuilder.DropColumn(
                name: "IsMacDinhGiaoViec",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac");

            migrationBuilder.AddColumn<int>(
                name: "ViecMacDinh",
                schema: "SGCs",
                table: "CongViecChuanHoa_ViTriCongTac",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
