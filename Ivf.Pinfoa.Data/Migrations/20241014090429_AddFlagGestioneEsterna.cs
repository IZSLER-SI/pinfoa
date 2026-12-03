using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddFlagGestioneEsterna : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "FLG_GEST_EXT",
                table: "PROGRAMMI_FORMATIVI_STORICO",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FLG_GEST_EXT",
                table: "PROGRAMMI_FORMATIVI",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "COD_EXT_ALLEGATO",
                table: "ALLEGATI",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FLG_GEST_EXT",
                table: "PROGRAMMI_FORMATIVI_STORICO");

            migrationBuilder.DropColumn(
                name: "FLG_GEST_EXT",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.AlterColumn<string>(
                name: "COD_EXT_ALLEGATO",
                table: "ALLEGATI",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
