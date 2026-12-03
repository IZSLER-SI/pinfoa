using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixEdizioneDocenti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_PF_DOCENTE",
                table: "EDIZIONI_DOCENTI");

            migrationBuilder.AddColumn<int>(
                name: "ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI",
                type: "int",
                nullable: false);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI",
                column: "ID_EDIZIONE");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_PF_DOCENTE",
                table: "EDIZIONI_DOCENTI",
                column: "ID_PF_DOCENTE");

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_DOCENTI_EDIZIONI_ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI",
                column: "ID_EDIZIONE",
                principalTable: "EDIZIONI",
                principalColumn: "ID_EDIZIONE",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_DOCENTI_EDIZIONI_ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_PF_DOCENTE",
                table: "EDIZIONI_DOCENTI");

            migrationBuilder.DropColumn(
                name: "ID_EDIZIONE",
                table: "EDIZIONI_DOCENTI");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_PF_DOCENTE",
                table: "EDIZIONI_DOCENTI",
                column: "ID_PF_DOCENTE",
                unique: true);
        }
    }
}
