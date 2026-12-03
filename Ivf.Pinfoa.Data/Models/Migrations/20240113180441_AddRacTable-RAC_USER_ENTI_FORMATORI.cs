using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddRacTableRAC_USER_ENTI_FORMATORI : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ENTI_FORMATORI",
                columns: table => new
                {
                    ID_ENTE_FORMATORE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_USER_CREATORE = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    COD_TIPOLOGIA = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    RAGIONE_SOCIALE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    COD_FISCALE = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: true),
                    PARTITA_IVA = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: true),
                    COD_RUOLO_SOGGETTO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    ID_ALLEGATO_DOC_DELEGA = table.Column<int>(type: "int", nullable: true),
                    ID_INDIRIZZO_SL = table.Column<int>(type: "int", nullable: true),
                    NUM_TELEFONO_SL = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    EMAIL_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PEC_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    COD_LIST_REGIONI_OPERATIVO = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    ID_INDIRIZZO_SOP = table.Column<int>(type: "int", nullable: true),
                    NUM_TELEFONO_SOP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    EMAIL_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PEC_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    COGNOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NUM_TELEFONO_REF_SEGR = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    EMAIL_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UtenteUltimoAggiornamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ENTI_FORMATORI", x => x.ID_ENTE_FORMATORE);
                    //table.ForeignKey(
                    //    name: "FK_ENTI_FORMATORI_ALLEGATI_ID_ALLEGATO_DOC_DELEGA",
                    //    column: x => x.ID_ALLEGATO_DOC_DELEGA,
                    //    principalTable: "ALLEGATI",
                    //    principalColumn: "ID_INFO_LOGIN");
                    //table.ForeignKey(
                    //    name: "FK_ENTI_FORMATORI_INDIRIZZI_ID_INDIRIZZO_SL",
                    //    column: x => x.ID_INDIRIZZO_SL,
                    //    principalTable: "INDIRIZZI",
                    //    principalColumn: "ID_INDIRIZZO");
                    //table.ForeignKey(
                    //    name: "FK_ENTI_FORMATORI_INDIRIZZI_ID_INDIRIZZO_SOP",
                    //    column: x => x.ID_INDIRIZZO_SOP,
                    //    principalTable: "INDIRIZZI",
                    //    principalColumn: "ID_INDIRIZZO");
                });

            //ripopola la tabella
            migrationBuilder.Sql(@"
                INSERT INTO ENTI_FORMATORI (ID_USER_CREATORE, COD_TIPOLOGIA, RAGIONE_SOCIALE, COD_FISCALE, PARTITA_IVA, COD_RUOLO_SOGGETTO, ID_ALLEGATO_DOC_DELEGA, ID_INDIRIZZO_SL, NUM_TELEFONO_SL, EMAIL_SL, PEC_SL, COD_LIST_REGIONI_OPERATIVO, ID_INDIRIZZO_SOP, NUM_TELEFONO_SOP, EMAIL_SOP, PEC_SOP, NOME_REF_SEGR, COGNOME_REF_SEGR, NUM_TELEFONO_REF_SEGR, EMAIL_REF_SEGR, Attivo, DtInsertimento, DtUltimoAggiornamento, UtenteUltimoAggiornamento)
                SELECT ID_USER, COD_TIPOLOGIA, RAGIONE_SOCIALE, COD_FISCALE, PARTITA_IVA, COD_RUOLO_SOGGETTO, ID_ALLEGATO_DOC_DELEGA, ID_INDIRIZZO_SL, NUM_TELEFONO_SL, EMAIL_SL, PEC_SL, COD_LIST_REGIONI_OPERATIVO, ID_INDIRIZZO_SOP, NUM_TELEFONO_SOP, EMAIL_SOP, PEC_SOP, NOME_REF_SEGR, COGNOME_REF_SEGR, NUM_TELEFONO_REF_SEGR, EMAIL_REF_SEGR, Attivo, DtInsertimento, DtUltimoAggiornamento, UtenteUltimoAggiornamento
                FROM DATI_ENTE_FORMATORE");

            migrationBuilder.AddForeignKey(
                name: "FK_ENTI_FORMATORI_ALLEGATI_ID_ALLEGATO_DOC_DELEGA",
                table: "ENTI_FORMATORI",
                column: "ID_ALLEGATO_DOC_DELEGA",
                principalTable: "ALLEGATI",
                principalColumn: "ID_INFO_LOGIN");

            migrationBuilder.AddForeignKey(
                name: "FK_ENTI_FORMATORI_INDIRIZZI_ID_INDIRIZZO_SL",
                table: "ENTI_FORMATORI",
                column: "ID_INDIRIZZO_SL",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO");

            migrationBuilder.AddForeignKey(
                name: "FK_ENTI_FORMATORI_INDIRIZZI_ID_INDIRIZZO_SOP",
                table: "ENTI_FORMATORI",
                column: "ID_INDIRIZZO_SOP",
                principalTable: "INDIRIZZI",
                principalColumn: "ID_INDIRIZZO");

            

            //drop della tabella
            migrationBuilder.DropTable(
                name: "DATI_ENTE_FORMATORE");

            migrationBuilder.CreateTable(
                name: "RAC_USER_ENTI_FORMATORI",
                columns: table => new
                {
                    ID_USER = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ID_ENTI_FORMATORI = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RAC_USER_ENTI_FORMATORI", x => x.ID_USER);
                    table.ForeignKey(
                        name: "FK_RAC_USER_ENTI_FORMATORI_ENTI_FORMATORI_ID_ENTI_FORMATORI",
                        column: x => x.ID_ENTI_FORMATORI,
                        principalTable: "ENTI_FORMATORI",
                        principalColumn: "ID_ENTE_FORMATORE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(@"
                INSERT INTO RAC_USER_ENTI_FORMATORI (ID_USER, ID_ENTI_FORMATORI)
                SELECT ID_USER_CREATORE, ID_ENTE_FORMATORE
                FROM ENTI_FORMATORI");

            migrationBuilder.CreateIndex(
                name: "IX_ENTI_FORMATORI_ID_ALLEGATO_DOC_DELEGA",
                table: "ENTI_FORMATORI",
                column: "ID_ALLEGATO_DOC_DELEGA",
                unique: true,
                filter: "[ID_ALLEGATO_DOC_DELEGA] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ENTI_FORMATORI_ID_INDIRIZZO_SL",
                table: "ENTI_FORMATORI",
                column: "ID_INDIRIZZO_SL",
                unique: true,
                filter: "[ID_INDIRIZZO_SL] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ENTI_FORMATORI_ID_INDIRIZZO_SOP",
                table: "ENTI_FORMATORI",
                column: "ID_INDIRIZZO_SOP",
                unique: true,
                filter: "[ID_INDIRIZZO_SOP] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_RAC_USER_ENTI_FORMATORI_ID_ENTI_FORMATORI",
                table: "RAC_USER_ENTI_FORMATORI",
                column: "ID_ENTI_FORMATORI");

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USERS_RAC_USER_ENTI_FORMATORI_Id",
                table: "ASP_NET_USERS",
                column: "Id",
                principalTable: "RAC_USER_ENTI_FORMATORI",
                principalColumn: "ID_USER",
                onDelete: ReferentialAction.Cascade);

            
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USERS_RAC_USER_ENTI_FORMATORI_Id",
                table: "ASP_NET_USERS");

            migrationBuilder.DropTable(
                name: "RAC_USER_ENTI_FORMATORI");

            migrationBuilder.DropTable(
                name: "ENTI_FORMATORI");

            migrationBuilder.CreateTable(
                name: "DATI_ENTE_FORMATORE",
                columns: table => new
                {
                    ID_ENTE_FORMATORE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_ALLEGATO_DOC_DELEGA = table.Column<int>(type: "int", nullable: true),
                    ID_INDIRIZZO_SL = table.Column<int>(type: "int", nullable: true),
                    ID_INDIRIZZO_SOP = table.Column<int>(type: "int", nullable: true),
                    ID_USER = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    COD_FISCALE = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: true),
                    COD_LIST_REGIONI_OPERATIVO = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    COD_RUOLO_SOGGETTO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    COD_TIPOLOGIA = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: true),
                    COGNOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EMAIL_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    EMAIL_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    EMAIL_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    NUM_TELEFONO_REF_SEGR = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    NUM_TELEFONO_SL = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    NUM_TELEFONO_SOP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    PARTITA_IVA = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: true),
                    PEC_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    PEC_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    RAGIONE_SOCIALE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    UtenteUltimoAggiornamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATI_ENTE_FORMATORE", x => x.ID_ENTE_FORMATORE);
                    table.ForeignKey(
                        name: "FK_DATI_ENTE_FORMATORE_ALLEGATI_ID_ALLEGATO_DOC_DELEGA",
                        column: x => x.ID_ALLEGATO_DOC_DELEGA,
                        principalTable: "ALLEGATI",
                        principalColumn: "ID_INFO_LOGIN");
                    table.ForeignKey(
                        name: "FK_DATI_ENTE_FORMATORE_ASP_NET_USERS_ID_USER",
                        column: x => x.ID_USER,
                        principalTable: "ASP_NET_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SL",
                        column: x => x.ID_INDIRIZZO_SL,
                        principalTable: "INDIRIZZI",
                        principalColumn: "ID_INDIRIZZO");
                    table.ForeignKey(
                        name: "FK_DATI_ENTE_FORMATORE_INDIRIZZI_ID_INDIRIZZO_SOP",
                        column: x => x.ID_INDIRIZZO_SOP,
                        principalTable: "INDIRIZZI",
                        principalColumn: "ID_INDIRIZZO");
                });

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
        }
    }
}
