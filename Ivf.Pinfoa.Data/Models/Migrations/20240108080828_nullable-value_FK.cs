using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class nullablevalue_FK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_DZ_ENDPINT",
                table: "DZ_ENDPINT");

            migrationBuilder.RenameTable(
                name: "DZ_ENDPINT",
                newName: "DZ_ENDPOINT");

            migrationBuilder.AlterColumn<string>(
                name: "NAZIONE",
                table: "INDIRIZZI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "INDIRIZZO",
                table: "INDIRIZZI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "COMUNE",
                table: "INDIRIZZI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COD_PROVINCIA",
                table: "INDIRIZZI",
                type: "char(2)",
                unicode: false,
                fixedLength: true,
                maxLength: 2,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "char(2)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 2);

            migrationBuilder.AlterColumn<string>(
                name: "CIVICO",
                table: "INDIRIZZI",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CAP",
                table: "INDIRIZZI",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<int>(
                name: "Ordine",
                table: "DZ_CLASSIFICATION",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DATI_RESIDENZA",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_RESIDENZA",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldUnicode: false,
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DATI_ENTE_FORMATORE",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RAGIONE_SOCIALE",
                table: "DATI_ENTE_FORMATORE",
                type: "char(5)",
                unicode: false,
                fixedLength: true,
                maxLength: 5,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "char(5)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 5);

            migrationBuilder.AlterColumn<string>(
                name: "PEC_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PEC_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PARTITA_IVA",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(11)",
                unicode: false,
                maxLength: 11,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldUnicode: false,
                oldMaxLength: 11);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "NOME_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_ENTE_FORMATORE",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "char(36)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DATI_ENTE_FORMATORE",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<string>(
                name: "COGNOME_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COD_TIPOLOGIA",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO_SOGGETTO",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "COD_LIST_REGIONI_OPERATIVO",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "COD_FISCALE",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(16)",
                unicode: false,
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(16)",
                oldUnicode: false,
                oldMaxLength: 16);

            migrationBuilder.AlterColumn<string>(
                name: "PROVINCIA",
                table: "COMUNI_PROVINCE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "COD_PROVINCIA",
                table: "COMUNI_PROVINCE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AddColumn<string>(
                name: "COD_REGIONE",
                table: "COMUNI_PROVINCE",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "FLG_ESITINTO",
                table: "COMUNI_PROVINCE",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldUnicode: false,
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "TP_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3);

            migrationBuilder.AlterColumn<string>(
                name: "PEC",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(36)",
                oldUnicode: false,
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "NOTE",
                table: "ALLEGATI",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINT",
                table: "ALLEGATI",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "COD_DOCUMENTALE",
                table: "ALLEGATI",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COD_CONSERVAZIONE",
                table: "ALLEGATI",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DZ_ENDPOINT",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                table: "DZ_ENDPOINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "TNS",
                table: "DZ_ENDPOINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "PASSWORD",
                table: "DZ_ENDPOINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NOTE",
                table: "DZ_ENDPOINT",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "KEY",
                table: "DZ_ENDPOINT",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DZ_ENDPOINT",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DZ_ENDPOINT",
                table: "DZ_ENDPOINT",
                column: "ID_ENDPOINT");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_RESIDENZA_ID_INDIRIZZO",
                table: "DATI_RESIDENZA",
                column: "ID_INDIRIZZO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA",
                column: "ID_USER",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_ALLEGATO_DOC_DELEGA",
                unique: true,
                filter: "[ID_ALLEGATO_DOC_DELEGA] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_INDIRIZZO_SL",
                unique: true,
                filter: "[ID_INDIRIZZO_SL] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_INDIRIZZO_SOP",
                unique: true,
                filter: "[ID_INDIRIZZO_SOP] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_USER",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_USER",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_ALLEGATI_ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_ALLEGATO_DOC_DELEGA",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN");

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_ASP_NET_USERS_ID_USER",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_USER",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_INDIRIZZO_SL",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO");

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE",
                column: "ID_INDIRIZZO_SOP",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO");

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_RESIDENZA_ASP_NET_USERS_ID_USER",
                table: "DATI_RESIDENZA",
                column: "ID_USER",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DATI_RESIDENZA_INDIRIZZI_ID_INDIRIZZO",
                table: "DATI_RESIDENZA",
                column: "ID_INDIRIZZO",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_ALLEGATI_ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_ASP_NET_USERS_ID_USER",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropForeignKey(
                name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropForeignKey(
                name: "FK_DATI_RESIDENZA_ASP_NET_USERS_ID_USER",
                table: "DATI_RESIDENZA");

            migrationBuilder.DropForeignKey(
                name: "FK_DATI_RESIDENZA_INDIRIZZI_ID_INDIRIZZO",
                table: "DATI_RESIDENZA");

            migrationBuilder.DropIndex(
                name: "IX_DATI_RESIDENZA_ID_INDIRIZZO",
                table: "DATI_RESIDENZA");

            migrationBuilder.DropIndex(
                name: "IX_DATI_RESIDENZA_ID_USER",
                table: "DATI_RESIDENZA");

            migrationBuilder.DropIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropIndex(
                name: "IX_DATI_ENTE_FORMATORE_ID_USER",
                table: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DZ_ENDPOINT",
                table: "DZ_ENDPOINT");

            migrationBuilder.DropColumn(
                name: "COD_REGIONE",
                table: "COMUNI_PROVINCE");

            migrationBuilder.DropColumn(
                name: "FLG_ESITINTO",
                table: "COMUNI_PROVINCE");

            migrationBuilder.RenameTable(
                name: "DZ_ENDPOINT",
                newName: "DZ_ENDPINT");

            migrationBuilder.AlterColumn<string>(
                name: "NAZIONE",
                table: "INDIRIZZI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "INDIRIZZO",
                table: "INDIRIZZI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "INDIRIZZI",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "COMUNE",
                table: "INDIRIZZI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_PROVINCIA",
                table: "INDIRIZZI",
                type: "char(2)",
                unicode: false,
                fixedLength: true,
                maxLength: 2,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "char(2)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 2,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CIVICO",
                table: "INDIRIZZI",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CAP",
                table: "INDIRIZZI",
                type: "nvarchar(5)",
                maxLength: 5,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(5)",
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Ordine",
                table: "DZ_CLASSIFICATION",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "DZ_CLASSIFICATION",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DATI_RESIDENZA",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_RESIDENZA",
                type: "varchar(36)",
                unicode: false,
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DATI_RESIDENZA",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DATI_ENTE_FORMATORE",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RAGIONE_SOCIALE",
                table: "DATI_ENTE_FORMATORE",
                type: "char(5)",
                unicode: false,
                fixedLength: true,
                maxLength: 5,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "char(5)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 5,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PEC_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PEC_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PARTITA_IVA",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(11)",
                unicode: false,
                maxLength: 11,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(11)",
                oldUnicode: false,
                oldMaxLength: 11,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_TELEFONO_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(20)",
                unicode: false,
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(20)",
                oldUnicode: false,
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOME_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "DATI_ENTE_FORMATORE",
                type: "char(36)",
                unicode: false,
                fixedLength: true,
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_DOC_DELEGA",
                table: "DATI_ENTE_FORMATORE",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_SOP",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_SL",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DATI_ENTE_FORMATORE",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COGNOME_REF_SEGR",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_TIPOLOGIA",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO_SOGGETTO",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(10)",
                oldUnicode: false,
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_LIST_REGIONI_OPERATIVO",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_FISCALE",
                table: "DATI_ENTE_FORMATORE",
                type: "varchar(16)",
                unicode: false,
                maxLength: 16,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(16)",
                oldUnicode: false,
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PROVINCIA",
                table: "COMUNI_PROVINCE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "COMUNI_PROVINCE",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "COD_PROVINCIA",
                table: "COMUNI_PROVINCE",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS_INFO_LOGIN",
                type: "varchar(36)",
                unicode: false,
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "TP_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(3)",
                oldMaxLength: 3,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PEC",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NUM_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "varchar(36)",
                unicode: false,
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "NOTE",
                table: "ALLEGATI",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ALLEGATI",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);

            migrationBuilder.AlterColumn<string>(
                name: "ENDPOINT",
                table: "ALLEGATI",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_DOCUMENTALE",
                table: "ALLEGATI",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_CONSERVAZIONE",
                table: "ALLEGATI",
                type: "varchar(50)",
                unicode: false,
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldUnicode: false,
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "UtenteUltimoAggironamento",
                table: "DZ_ENDPINT",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "USERNAME",
                table: "DZ_ENDPINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "TNS",
                table: "DZ_ENDPINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PASSWORD",
                table: "DZ_ENDPINT",
                type: "varchar(100)",
                unicode: false,
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldUnicode: false,
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOTE",
                table: "DZ_ENDPINT",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "KEY",
                table: "DZ_ENDPINT",
                type: "varchar(255)",
                unicode: false,
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldUnicode: false,
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "DtUltimoAggiornamento",
                table: "DZ_ENDPINT",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_DZ_ENDPINT",
                table: "DZ_ENDPINT",
                column: "ID_ENDPOINT");
        }
    }
}
