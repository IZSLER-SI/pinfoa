using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRelationSoggettiFormati : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SOGGETTI_FORMATI_ID_EDIZIONE",
                table: "SOGGETTI_FORMATI");

            migrationBuilder.CreateIndex(
                name: "IX_SOGGETTI_FORMATI_ID_EDIZIONE",
                table: "SOGGETTI_FORMATI",
                column: "ID_EDIZIONE");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SOGGETTI_FORMATI_ID_EDIZIONE",
                table: "SOGGETTI_FORMATI");

            migrationBuilder.CreateIndex(
                name: "IX_SOGGETTI_FORMATI_ID_EDIZIONE",
                table: "SOGGETTI_FORMATI",
                column: "ID_EDIZIONE",
                unique: true);
        }
    }
}
