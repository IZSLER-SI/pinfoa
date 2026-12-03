using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStorico : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_PF_AREE_PERTINENZE_ID_PROGRAMMA_FORMATIVO",
                table: "PF_AREE_PERTINENZE");

            migrationBuilder.AddColumn<bool>(
                name: "FLG_VISIBILITA_PF",
                table: "PF_DOCENTI",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "EDIZIONI_AREE_PERTINENZE",
                columns: table => new
                {
                    ID_EDIZIONE_AREA_PERTINENZA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_EDIZIONE = table.Column<int>(type: "int", nullable: false),
                    ID_PF_AREA_PERTINENZA = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDIZIONI_AREE_PERTINENZE", x => x.ID_EDIZIONE_AREA_PERTINENZA);
                    table.ForeignKey(
                        name: "FK_EDIZIONI_AREE_PERTINENZE_EDIZIONI_ID_EDIZIONE",
                        column: x => x.ID_EDIZIONE,
                        principalTable: "EDIZIONI",
                        principalColumn: "ID_EDIZIONE",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EDIZIONI_AREE_PERTINENZE_PF_AREE_PERTINENZE_ID_PF_AREA_PERTINENZA",
                        column: x => x.ID_PF_AREA_PERTINENZA,
                        principalTable: "PF_AREE_PERTINENZE",
                        principalColumn: "ID_PF_AREA_PERTINENZA",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EDIZIONI_STORICO",
                columns: table => new
                {
                    ID_EDIZIONE_STORICO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_EDIZIONE = table.Column<int>(type: "int", nullable: false),
                    TITOLO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NUM_MAX_PARTECIPANTI = table.Column<int>(type: "int", nullable: true),
                    DT_INIZIO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DT_FINE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SEDE_SVOLGIMENTO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ENDPOINT_FAD = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EMAIL_SEGRETERIA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NUM_TEL_SEGRETERIA = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ID_STATO_EDIZIONE = table.Column<int>(type: "int", nullable: false),
                    ID_ALLEGATO_EDIZIONE = table.Column<int>(type: "int", nullable: true),
                    ID_PROGRAMMA_FORMATIVO = table.Column<int>(type: "int", nullable: true),
                    ID_INDIRIZZO_SVOLGIMENTO = table.Column<int>(type: "int", nullable: true),
                    DT_STORICO_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDIZIONI_STORICO", x => x.ID_EDIZIONE_STORICO);
                });

            migrationBuilder.CreateTable(
                name: "PROGRAMMI_FORMATIVI_STORICO",
                columns: table => new
                {
                    ID_PROGRAMMA_FORMATIVO_STORICO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_PROGRAMMA_FORMATIVO = table.Column<int>(type: "int", nullable: false),
                    TITOLO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TP_PRODUZIONE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    COD_RUOLO_DESTINATARIO = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    FLG_RIDUZIONE_ORARIO_30 = table.Column<bool>(type: "bit", nullable: false),
                    FLG_RIDUZIONE_ORARIO_20 = table.Column<bool>(type: "bit", nullable: false),
                    COD_METODOLOGIA_DIDATTICA = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    COD_TP_VERIFICA_FINALE = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    DT_PRESENTAZIONE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID_STATO = table.Column<int>(type: "int", nullable: false),
                    NOTE_STATO = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DT_ULT_AGG_STATO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID_USER_ULT_AGG_STATO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ID_NORMA_RIFERIMENTO = table.Column<int>(type: "int", nullable: false),
                    ID_ENTE_FORMATORE = table.Column<int>(type: "int", nullable: false),
                    ID_ALLEGATO_PF = table.Column<int>(type: "int", nullable: true),
                    DT_STORICO_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROGRAMMI_FORMATIVI_STORICO", x => x.ID_PROGRAMMA_FORMATIVO_STORICO);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PF_AREE_PERTINENZE_ID_PROGRAMMA_FORMATIVO",
                table: "PF_AREE_PERTINENZE",
                column: "ID_PROGRAMMA_FORMATIVO");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_AREE_PERTINENZE_ID_EDIZIONE",
                table: "EDIZIONI_AREE_PERTINENZE",
                column: "ID_EDIZIONE");

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_AREE_PERTINENZE_ID_PF_AREA_PERTINENZA",
                table: "EDIZIONI_AREE_PERTINENZE",
                column: "ID_PF_AREA_PERTINENZA");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EDIZIONI_AREE_PERTINENZE");

            migrationBuilder.DropTable(
                name: "EDIZIONI_STORICO");

            migrationBuilder.DropTable(
                name: "PROGRAMMI_FORMATIVI_STORICO");

            migrationBuilder.DropIndex(
                name: "IX_PF_AREE_PERTINENZE_ID_PROGRAMMA_FORMATIVO",
                table: "PF_AREE_PERTINENZE");

            migrationBuilder.DropColumn(
                name: "FLG_VISIBILITA_PF",
                table: "PF_DOCENTI");

            migrationBuilder.CreateIndex(
                name: "IX_PF_AREE_PERTINENZE_ID_PROGRAMMA_FORMATIVO",
                table: "PF_AREE_PERTINENZE",
                column: "ID_PROGRAMMA_FORMATIVO",
                unique: true);
        }
    }
}
