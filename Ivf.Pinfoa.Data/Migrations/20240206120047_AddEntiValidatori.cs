using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEntiValidatori : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ENTI_VALIDATORI",
                columns: table => new
                {
                    ID_ENTE_VALIDATORE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RAGIONE_SOCIALE = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: true),
                    COD_FISCALE = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: true),
                    COD_LIST_REGIONI_COMPETENZA = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: true),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ENTI_VALIDATORI", x => x.ID_ENTE_VALIDATORE);
                });

            migrationBuilder.CreateTable(
                name: "RAC_USER_ENTI_VALIDATORI",
                columns: table => new
                {
                    ID_USER = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ID_ENTI_FORMATORI = table.Column<int>(type: "int", nullable: false),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UtenteUltimoAggiornamento = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RAC_USER_ENTI_VALIDATORI", x => x.ID_USER);
                    table.ForeignKey(
                        name: "FK_RAC_USER_ENTI_VALIDATORI_ASP_NET_USERS_ID_USER",
                        column: x => x.ID_USER,
                        principalTable: "ASP_NET_USERS",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RAC_USER_ENTI_VALIDATORI_ENTI_VALIDATORI_ID_ENTI_FORMATORI",
                        column: x => x.ID_ENTI_FORMATORI,
                        principalTable: "ENTI_VALIDATORI",
                        principalColumn: "ID_ENTE_VALIDATORE",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RAC_USER_ENTI_VALIDATORI_ID_ENTI_FORMATORI",
                table: "RAC_USER_ENTI_VALIDATORI",
                column: "ID_ENTI_FORMATORI");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RAC_USER_ENTI_VALIDATORI");

            migrationBuilder.DropTable(
                name: "ENTI_VALIDATORI");
        }
    }
}
