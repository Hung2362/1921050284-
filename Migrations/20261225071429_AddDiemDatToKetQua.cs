using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExamDemoMVC.Migrations
{
    /// <inheritdoc />
    public partial class AddDiemDatToKetQua : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DiemDat",
                table: "KetQuaChuanDauRa",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiemDat",
                table: "KetQuaChuanDauRa");
        }
    }
}
