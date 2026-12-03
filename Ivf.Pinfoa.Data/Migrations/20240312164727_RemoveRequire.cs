using Ivf.Pinfoa.Data.Utility;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRequire : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_ALLEGATI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI");

            migrationBuilder.DropForeignKeyIfExists(
                name: "FK_PF_DOCENTI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI");

            migrationBuilder.DropForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ALLEGATI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI");

            migrationBuilder.RenameColumn(
                name: "ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                newName: "ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.RenameIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                newName: "IX_PF_DOCENTI_ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.AlterColumn<string>(
                name: "TP_PRODUZIONE",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "COD_TP_VERIFICA_FINALE",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO_DESTINATARIO",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "COD_METODOLOGIA_DIDATTICA",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ALLEGATO_PF",
                unique: true,
                filter: "[ID_ALLEGATO_PF] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                column: "ID_ALLEGATO_EDIZIONE",
                unique: true,
                filter: "[ID_ALLEGATO_EDIZIONE] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_ALLEGATI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                column: "ID_ALLEGATO_EDIZIONE",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN");

            migrationBuilder.AddForeignKey(
                name: "FK_PF_DOCENTI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_DOCENTI",
                column: "ID_PROGRAMMA_FORMATIVO",
                principalTable: "PROGRAMMI_FORMATIVI",
                principalColumn: "ID_PROGRAMMA_FORMATIVO",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ALLEGATI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ALLEGATO_PF",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_ALLEGATI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI");

            migrationBuilder.DropForeignKey(
                name: "FK_PF_DOCENTI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_DOCENTI");

            migrationBuilder.DropForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ALLEGATI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.DropIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI");

            migrationBuilder.RenameColumn(
                name: "ID_PROGRAMMA_FORMATIVO",
                table: "PF_DOCENTI",
                newName: "ID_PROGRAMMA_NORMATIVO");

            migrationBuilder.RenameIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_DOCENTI",
                newName: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO");

            migrationBuilder.AlterColumn<string>(
                name: "TP_PRODUZIONE",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_TP_VERIFICA_FINALE",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO_DESTINATARIO",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_METODOLOGIA_DIDATTICA",
                table: "PROGRAMMI_FORMATIVI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ALLEGATO_PF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                column: "ID_ALLEGATO_EDIZIONE",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_ALLEGATI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                column: "ID_ALLEGATO_EDIZIONE",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PF_DOCENTI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                column: "ID_PROGRAMMA_NORMATIVO",
                principalTable: "PROGRAMMI_FORMATIVI",
                principalColumn: "ID_PROGRAMMA_FORMATIVO",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PROGRAMMI_FORMATIVI_ALLEGATI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ALLEGATO_PF",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
