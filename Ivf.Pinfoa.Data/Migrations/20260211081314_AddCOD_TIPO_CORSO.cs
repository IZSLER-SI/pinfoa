using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCOD_TIPO_CORSO : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "COD_TIPO_CORSO",
                table: "PROGRAMMI_FORMATIVI_STORICO",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "COD_TIPO_CORSO",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(2)",
                maxLength: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COD_TIPO_CORSO",
                table: "PROGRAMMI_FORMATIVI_STORICO");

            migrationBuilder.DropColumn(
                name: "COD_TIPO_CORSO",
                table: "PROGRAMMI_FORMATIVI");
        }
    }
}
