using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixRelationNormeRiferimento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_NORMA_RIFERIMENTO",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_NORMA_RIFERIMENTO",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_NORMA_RIFERIMENTO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_NORMA_RIFERIMENTO",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_NORMA_RIFERIMENTO",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_NORMA_RIFERIMENTO",
                unique: true);
        }
    }
}
