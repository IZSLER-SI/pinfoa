using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddJoinToStorico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_STORICO_ID_PROGRAMMA_FORMATIVO",
                table: "PROGRAMMI_FORMATIVI_STORICO",
                column: "ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_STORICO_ID_EDIZIONE",
                table: "EDIZIONI_STORICO",
                column: "ID_EDIZIONE");

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_STORICO_EDIZIONI_ID_EDIZIONE",
                table: "EDIZIONI_STORICO",
                column: "ID_EDIZIONE",
                principalTable: "EDIZIONI",
                principalColumn: "ID_EDIZIONE",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_STORICO_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "PROGRAMMI_FORMATIVI_STORICO",
                column: "ID_PROGRAMMA_FORMATIVO",
                principalTable: "PROGRAMMI_FORMATIVI",
                principalColumn: "ID_PROGRAMMA_FORMATIVO",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_STORICO_EDIZIONI_ID_EDIZIONE",
                table: "EDIZIONI_STORICO");

            migrationBuilder.DropForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_STORICO_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "PROGRAMMI_FORMATIVI_STORICO");

            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_STORICO_ID_PROGRAMMA_FORMATIVO",
                table: "PROGRAMMI_FORMATIVI_STORICO");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_STORICO_ID_EDIZIONE",
                table: "EDIZIONI_STORICO");
        }
    }
}
