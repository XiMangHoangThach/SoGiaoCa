using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SoGiaoCa.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDB_2026_01_17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "LoaiFile",
                schema: "SGCs",
                table: "FileDinhKem",
                newName: "FileExtension");

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                schema: "SGCs",
                table: "FileDinhKem",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                schema: "SGCs",
                table: "FileDinhKem",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<string>(
                name: "TenFileGoc",
                schema: "SGCs",
                table: "FileDinhKem",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ContentType",
                schema: "SGCs",
                table: "FileDinhKem");

            migrationBuilder.DropColumn(
                name: "FileSize",
                schema: "SGCs",
                table: "FileDinhKem");

            migrationBuilder.DropColumn(
                name: "TenFileGoc",
                schema: "SGCs",
                table: "FileDinhKem");

            migrationBuilder.RenameColumn(
                name: "FileExtension",
                schema: "SGCs",
                table: "FileDinhKem",
                newName: "LoaiFile");
        }
    }
}
