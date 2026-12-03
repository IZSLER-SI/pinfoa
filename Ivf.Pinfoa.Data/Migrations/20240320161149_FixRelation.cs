using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ENTE_FORMATORE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ENTE_FORMATORE",
                unique: true);
        }
    }
}
