using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class fixdzendpointcolumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UtenteUltimoAggironamento",
                table: "DZ_ENDPOINT");

            migrationBuilder.RenameColumn(
                name: "DtUltimoAggiornamento",
                table: "DZ_ENDPOINT",
                newName: "DT_ULT_AGGIORNAMENTO");

            migrationBuilder.RenameColumn(
                name: "DtInsertimento",
                table: "DZ_ENDPOINT",
                newName: "DT_INSERIMENTO");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggironamento",
                table: "DATI_RESIDENZA",
                newName: "UtenteUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggironamento",
                table: "DATI_ENTE_FORMATORE",
                newName: "UtenteUltimoAggiornamento");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_INSERIMENTO",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT");

            migrationBuilder.RenameColumn(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                newName: "DtUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "DT_INSERIMENTO",
                table: "DZ_ENDPOINT",
                newName: "DtInsertimento");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                newName: "UtenteUltimoAggironamento");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggiornamento",
                table: "DATI_ENTE_FORMATORE",
                newName: "UtenteUltimoAggironamento");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtInsertimento",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DZ_ENDPOINT",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
