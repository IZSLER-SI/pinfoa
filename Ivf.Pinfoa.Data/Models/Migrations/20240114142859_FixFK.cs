using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USERS_RAC_USER_ENTI_FORMATORI_Id",
                table: "ASP_NET_USERS");

            migrationBuilder.DropIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggiornamento",
                table: "ENTI_FORMATORI",
                newName: "ID_USER_ULT_AGGIORNAMENTO");

            migrationBuilder.RenameColumn(
                name: "DtUltimoAggiornamento",
                table: "ENTI_FORMATORI",
                newName: "DT_ULT_AGGIORNAMENTO");

            migrationBuilder.RenameColumn(
                name: "DtInsertimento",
                table: "ENTI_FORMATORI",
                newName: "DT_INSERIMENTO");

            migrationBuilder.RenameColumn(
                name: "Attivo",
                table: "ENTI_FORMATORI",
                newName: "FLG_ATTIVO");

            migrationBuilder.RenameColumn(
                name: "Attivo",
                table: "DZ_ENDPOINT",
                newName: "FLG_ATTIVO");

            migrationBuilder.RenameColumn(
                name: "UtenteUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                newName: "ID_USER_ULT_AGGIORNAMENTO");

            migrationBuilder.RenameColumn(
                name: "DtUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                newName: "DT_ULT_AGGIORNAMENTO");

            migrationBuilder.RenameColumn(
                name: "DtInsertimento",
                table: "DATI_RESIDENZA",
                newName: "DT_INSERIMENTO");

            migrationBuilder.RenameColumn(
                name: "Attivo",
                table: "DATI_RESIDENZA",
                newName: "FLG_ATTIVO");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ENTI_FORMATORI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ENTI_FORMATORI",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_INSERIMENTO",
                table: "ENTI_FORMATORI",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_RESIDENZA",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DATI_RESIDENZA",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_INSERIMENTO",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "datetime2",
                nullable: true,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA",
                column: "ID_USER",
                unique: true,
                filter: "[ID_USER] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_RAC_USER_ENTI_FORMATORI_ASP_NET_USERS_ID_USER",
                table: "RAC_USER_ENTI_FORMATORI",
                column: "ID_USER",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(@"UPDATE [dbo].[ENTI_FORMATORI] SET [COD_LIST_REGIONI_OPERATIVO] = '' ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RAC_USER_ENTI_FORMATORI_ASP_NET_USERS_ID_USER",
                table: "RAC_USER_ENTI_FORMATORI");

            migrationBuilder.DropIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA");

            migrationBuilder.RenameColumn(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ENTI_FORMATORI",
                newName: "UtenteUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "FLG_ATTIVO",
                table: "ENTI_FORMATORI",
                newName: "Attivo");

            migrationBuilder.RenameColumn(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ENTI_FORMATORI",
                newName: "DtUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "DT_INSERIMENTO",
                table: "ENTI_FORMATORI",
                newName: "DtInsertimento");

            migrationBuilder.RenameColumn(
                name: "FLG_ATTIVO",
                table: "DZ_ENDPOINT",
                newName: "Attivo");

            migrationBuilder.RenameColumn(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DATI_RESIDENZA",
                newName: "UtenteUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "FLG_ATTIVO",
                table: "DATI_RESIDENZA",
                newName: "Attivo");

            migrationBuilder.RenameColumn(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DATI_RESIDENZA",
                newName: "DtUltimoAggiornamento");

            migrationBuilder.RenameColumn(
                name: "DT_INSERIMENTO",
                table: "DATI_RESIDENZA",
                newName: "DtInsertimento");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggiornamento",
                table: "ENTI_FORMATORI",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "ENTI_FORMATORI",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtInsertimento",
                table: "ENTI_FORMATORI",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_RESIDENZA",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtInsertimento",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true,
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA",
                column: "ID_USER",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USERS_RAC_USER_ENTI_FORMATORI_Id",
                table: "ASP_NET_USERS",
                column: "Id",
                principalTable: "RAC_USER_ENTI_FORMATORI",
                principalColumn: "ID_USER",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
