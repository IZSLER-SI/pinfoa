using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddClonazioneFlg : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "COD_FLAG_CLONAZIONE",
                table: "EDIZIONI_STORICO",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ID_EDIZIONE_ORIGINARIO",
                table: "EDIZIONI_STORICO",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "COD_FLAG_CLONAZIONE",
                table: "EDIZIONI",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ID_EDIZIONE_ORIGINARIO",
                table: "EDIZIONI",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COD_FLAG_CLONAZIONE",
                table: "EDIZIONI_STORICO");

            migrationBuilder.DropColumn(
                name: "ID_EDIZIONE_ORIGINARIO",
                table: "EDIZIONI_STORICO");

            migrationBuilder.DropColumn(
                name: "COD_FLAG_CLONAZIONE",
                table: "EDIZIONI");

            migrationBuilder.DropColumn(
                name: "ID_EDIZIONE_ORIGINARIO",
                table: "EDIZIONI");
        }
    }
}
