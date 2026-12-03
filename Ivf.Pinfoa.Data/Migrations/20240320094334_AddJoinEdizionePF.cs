using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJoinEdizionePF : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI",
                column: "ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI",
                column: "ID_PROGRAMMA_FORMATIVO",
                principalTable: "PROGRAMMI_FORMATIVI",
                principalColumn: "ID_PROGRAMMA_FORMATIVO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI");

            migrationBuilder.DropColumn(
                name: "ID_PROGRAMMA_FORMATIVO",
                table: "EDIZIONI");
        }
    }
}
