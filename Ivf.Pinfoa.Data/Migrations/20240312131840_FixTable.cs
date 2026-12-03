using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_INDIRIZZI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI");

            migrationBuilder.DropIndex(
                name: "IX_PF_GRUPPI_ANIMALI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_GRUPPI_ANIMALI");

            migrationBuilder.DropIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI");

            migrationBuilder.AlterColumn<string>(
                name: "SEDE_SVOLGIMENTO",
                table: "EDIZIONI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_PF_GRUPPI_ANIMALI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_GRUPPI_ANIMALI",
                column: "ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                column: "ID_PROGRAMMA_NORMATIVO");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                column: "ID_INDIRIZZO_SVOLGIMENTO",
                unique: true,
                filter: "[ID_INDIRIZZO_SVOLGIMENTO] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_INDIRIZZI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                column: "ID_INDIRIZZO_SVOLGIMENTO",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EDIZIONI_INDIRIZZI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI");

            migrationBuilder.DropIndex(
                name: "IX_PF_GRUPPI_ANIMALI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_GRUPPI_ANIMALI");

            migrationBuilder.DropIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI");

            migrationBuilder.DropIndex(
                name: "IX_EDIZIONI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI");

            migrationBuilder.AlterColumn<string>(
                name: "SEDE_SVOLGIMENTO",
                table: "EDIZIONI",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_GRUPPI_ANIMALI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_GRUPPI_ANIMALI",
                column: "ID_PROGRAMMA_FORMATIVO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                column: "ID_PROGRAMMA_NORMATIVO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                column: "ID_INDIRIZZO_SVOLGIMENTO",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_EDIZIONI_INDIRIZZI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                column: "ID_INDIRIZZO_SVOLGIMENTO",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
