using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAlllegatiColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "COD_EXT_ALLEGATO",
                table: "ALLEGATI",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FLG_DA_RICEVERE",
                table: "ALLEGATI",
                type: "bit",
                unicode: false,
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COD_EXT_ALLEGATO",
                table: "ALLEGATI");

            migrationBuilder.DropColumn(
                name: "FLG_DA_RICEVERE",
                table: "ALLEGATI");
        }
    }
}
