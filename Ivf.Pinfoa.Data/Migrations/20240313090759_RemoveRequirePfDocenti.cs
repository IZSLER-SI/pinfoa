using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class RemoveRequirePfDocenti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PF_DOCENTI_ALLEGATI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_PF_DOCENTI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI");

            migrationBuilder.AlterColumn<string>(
                name: "TITOLO_STUDIO",
                table: "PF_DOCENTI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "NOME",
                table: "PF_DOCENTI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "COGNOME",
                table: "PF_DOCENTI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO",
                table: "PF_DOCENTI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10);

            migrationBuilder.AlterColumn<string>(
                name: "CODICE_FISCALE",
                table: "PF_DOCENTI",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16);

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                column: "ID_ALLEGATO_CV",
                unique: true,
                filter: "[ID_ALLEGATO_CV] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_PF_DOCENTI_ALLEGATI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                column: "ID_ALLEGATO_CV",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PF_DOCENTI_ALLEGATI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_PF_DOCENTI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI");

            migrationBuilder.AlterColumn<string>(
                name: "TITOLO_STUDIO",
                table: "PF_DOCENTI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "NOME",
                table: "PF_DOCENTI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COGNOME",
                table: "PF_DOCENTI",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "COD_RUOLO",
                table: "PF_DOCENTI",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "CODICE_FISCALE",
                table: "PF_DOCENTI",
                type: "nvarchar(16)",
                maxLength: 16,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(16)",
                oldMaxLength: 16,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                column: "ID_ALLEGATO_CV",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_PF_DOCENTI_ALLEGATI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                column: "ID_ALLEGATO_CV",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
