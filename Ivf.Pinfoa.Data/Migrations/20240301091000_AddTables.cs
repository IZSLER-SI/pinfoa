using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "RAC_USER_ENTI_VALIDATORI",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.CreateTable(
                name: "EDIZIONI",
                columns: table => new
                {
                    ID_EDIZIONE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TITOLO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NUM_MAX_PARTECIPANTI = table.Column<int>(type: "int", nullable: true),
                    DT_INIZIO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DT_FINE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SEDE_SVOLGIMENTO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ENDPOINT_FAD = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    EMAIL_SEGRETERIA = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    NUM_TEL_SEGRETERIA = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    ID_ALLEGATO_EDIZIONE = table.Column<int>(type: "int", nullable: false),
                    ID_INDIRIZZO_SVOLGIMENTO = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDIZIONI", x => x.ID_EDIZIONE);
                    table.ForeignKey(
                        name: "FK_EDIZIONI_ALLEGATI_ID_ALLEGATO_EDIZIONE",
                        column: x => x.ID_ALLEGATO_EDIZIONE,
                        principalTable: "ALLEGATI",
                        principalColumn: "ID_INFO_LOGIN",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EDIZIONI_INDIRIZZI_ID_INDIRIZZO_SVOLGIMENTO",
                        column: x => x.ID_INDIRIZZO_SVOLGIMENTO,
                        principalTable: "INDIRIZZI",
                        principalColumn: "ID_INDIRIZZO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NORME_RIFERIMENTO",
                columns: table => new
                {
                    ID_NORMA_RIFERIMENTO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOME = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DESCRIZIONE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NOTE = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    FLG_SELEZIONABILE = table.Column<bool>(type: "bit", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NORME_RIFERIMENTO", x => x.ID_NORMA_RIFERIMENTO);
                });

            migrationBuilder.CreateTable(
                name: "SOGGETTI_FORMATI",
                columns: table => new
                {
                    ID_SOGGETTO_FORMATO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CODICE_FISCALE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NOME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COGNOME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DT_SUPERAMENTO_CORSO = table.Column<DateOnly>(type: "date", nullable: false),
                    ID_EDIZIONE = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SOGGETTI_FORMATI", x => x.ID_SOGGETTO_FORMATO);
                    table.ForeignKey(
                        name: "FK_SOGGETTI_FORMATI_EDIZIONI_ID_EDIZIONE",
                        column: x => x.ID_EDIZIONE,
                        principalTable: "EDIZIONI",
                        principalColumn: "ID_EDIZIONE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PROGRAMMI_FORMATIVI",
                columns: table => new
                {
                    ID_PROGRAMMA_FORMATIVO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TITOLO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TP_PRODUZIONE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    COD_RUOLO_DESTINATARIO = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    FLG_RIDUZIONE_ORARIO_30 = table.Column<bool>(type: "bit", nullable: false),
                    FLG_RIDUZIONE_ORARIO_20 = table.Column<bool>(type: "bit", nullable: false),
                    COD_METODOLOGIA_DIDATTICA = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    COD_TP_VERIFICA_FINALE = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    DT_PRESENTAZIONE = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID_STATO = table.Column<int>(type: "int", nullable: false),
                    NOTE_STATO = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    DT_ULT_AGG_STATO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ID_USER_ULT_AGG_STATO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false),
                    ID_NORMA_RIFERIMENTO = table.Column<int>(type: "int", nullable: false),
                    ID_ENTE_FORMATORE = table.Column<int>(type: "int", nullable: false),
                    ID_ALLEGATO_PF = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROGRAMMI_FORMATIVI", x => x.ID_PROGRAMMA_FORMATIVO);
                    table.ForeignKey(
                        name: "FK_PROGRAMMI_FORMATIVI_ALLEGATI_ID_ALLEGATO_PF",
                        column: x => x.ID_ALLEGATO_PF,
                        principalTable: "ALLEGATI",
                        principalColumn: "ID_INFO_LOGIN",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PROGRAMMI_FORMATIVI_ENTI_FORMATORI_ID_ENTE_FORMATORE",
                        column: x => x.ID_ENTE_FORMATORE,
                        principalTable: "ENTI_FORMATORI",
                        principalColumn: "ID_ENTE_FORMATORE",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PROGRAMMI_FORMATIVI_NORME_RIFERIMENTO_ID_NORMA_RIFERIMENTO",
                        column: x => x.ID_NORMA_RIFERIMENTO,
                        principalTable: "NORME_RIFERIMENTO",
                        principalColumn: "ID_NORMA_RIFERIMENTO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PF_AREE_PERTINENZE",
                columns: table => new
                {
                    ID_PF_AREA_PERTINENZA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_REGIONE_2 = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ID_PROGRAMMA_FORMATIVO = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PF_AREE_PERTINENZE", x => x.ID_PF_AREA_PERTINENZA);
                    table.ForeignKey(
                        name: "FK_PF_AREE_PERTINENZE_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                        column: x => x.ID_PROGRAMMA_FORMATIVO,
                        principalTable: "PROGRAMMI_FORMATIVI",
                        principalColumn: "ID_PROGRAMMA_FORMATIVO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PF_DOCENTI",
                columns: table => new
                {
                    ID_PF_DOCENTE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_RUOLO = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NOME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    COGNOME = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CODICE_FISCALE = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    TITOLO_STUDIO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DT_AGGIORNAMENTO_CV = table.Column<DateOnly>(type: "date", nullable: false),
                    ID_PROGRAMMA_NORMATIVO = table.Column<int>(type: "int", nullable: false),
                    ID_ALLEGATO_CV = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PF_DOCENTI", x => x.ID_PF_DOCENTE);
                    table.ForeignKey(
                        name: "FK_PF_DOCENTI_ALLEGATI_ID_ALLEGATO_CV",
                        column: x => x.ID_ALLEGATO_CV,
                        principalTable: "ALLEGATI",
                        principalColumn: "ID_INFO_LOGIN",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PF_GRUPPI_ANIMALI",
                columns: table => new
                {
                    ID_PF_GRUPPO_ANIMALE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_GRUPPO_ANIMALE = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    ID_PROGRAMMA_FORMATIVO = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PF_GRUPPI_ANIMALI", x => x.ID_PF_GRUPPO_ANIMALE);
                    table.ForeignKey(
                        name: "FK_PF_GRUPPI_ANIMALI_PROGRAMMI_FORMATIVI_ID_PROGRAMMA_FORMATIVO",
                        column: x => x.ID_PROGRAMMA_FORMATIVO,
                        principalTable: "PROGRAMMI_FORMATIVI",
                        principalColumn: "ID_PROGRAMMA_FORMATIVO",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EDIZIONI_DOCENTI",
                columns: table => new
                {
                    ID_EDIZIONE_DOCENTE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_PF_DOCENTE = table.Column<int>(type: "int", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EDIZIONI_DOCENTI", x => x.ID_EDIZIONE_DOCENTE);
                    table.ForeignKey(
                        name: "FK_EDIZIONI_DOCENTI_PF_DOCENTI_ID_PF_DOCENTE",
                        column: x => x.ID_PF_DOCENTE,
                        principalTable: "PF_DOCENTI",
                        principalColumn: "ID_PF_DOCENTE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_ALLEGATO_EDIZIONE",
                table: "EDIZIONI",
                column: "ID_ALLEGATO_EDIZIONE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_ID_INDIRIZZO_SVOLGIMENTO",
                table: "EDIZIONI",
                column: "ID_INDIRIZZO_SVOLGIMENTO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EDIZIONI_DOCENTI_ID_PF_DOCENTE",
                table: "EDIZIONI_DOCENTI",
                column: "ID_PF_DOCENTE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_AREE_PERTINENZE_ID_PROGRAMMA_FORMATIVO",
                table: "PF_AREE_PERTINENZE",
                column: "ID_PROGRAMMA_FORMATIVO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_ALLEGATO_CV",
                table: "PF_DOCENTI",
                column: "ID_ALLEGATO_CV",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_DOCENTI_ID_PROGRAMMA_NORMATIVO",
                table: "PF_DOCENTI",
                column: "ID_PROGRAMMA_NORMATIVO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PF_GRUPPI_ANIMALI_ID_PROGRAMMA_FORMATIVO",
                table: "PF_GRUPPI_ANIMALI",
                column: "ID_PROGRAMMA_FORMATIVO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ALLEGATO_PF",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ALLEGATO_PF",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_ENTE_FORMATORE",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_ENTE_FORMATORE",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PROGRAMMI_FORMATIVI_ID_NORMA_RIFERIMENTO",
                table: "PROGRAMMI_FORMATIVI",
                column: "ID_NORMA_RIFERIMENTO",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SOGGETTI_FORMATI_ID_EDIZIONE",
                table: "SOGGETTI_FORMATI",
                column: "ID_EDIZIONE",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EDIZIONI_DOCENTI");

            migrationBuilder.DropTable(
                name: "PF_AREE_PERTINENZE");

            migrationBuilder.DropTable(
                name: "PF_GRUPPI_ANIMALI");

            migrationBuilder.DropTable(
                name: "SOGGETTI_FORMATI");

            migrationBuilder.DropTable(
                name: "PF_DOCENTI");

            migrationBuilder.DropTable(
                name: "EDIZIONI");

            migrationBuilder.DropTable(
                name: "PROGRAMMI_FORMATIVI");

            migrationBuilder.DropTable(
                name: "NORME_RIFERIMENTO");

            migrationBuilder.AlterColumn<string>(
                name: "ID_USER",
                table: "RAC_USER_ENTI_VALIDATORI",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)",
                oldMaxLength: 450);
        }
    }
}
