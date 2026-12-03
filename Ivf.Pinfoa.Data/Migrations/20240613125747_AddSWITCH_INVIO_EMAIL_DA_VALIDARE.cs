using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSWITCH_INVIO_EMAIL_DA_VALIDARE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SWITCH_INVIO_EMAIL_DA_VALIDARE",
                columns: table => new
                {
                    ID_SWITCH_INVIO_EMAIL_DA_VALIDARE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_USER = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DATA_INVIO = table.Column<DateOnly>(type: "date", nullable: false),
                    S_ID_EDIZIONI = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    COD_STATO_ELABORAZIONE = table.Column<int>(type: "int", nullable: false),
                    NOTE_ELABORAZIONE = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: true),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SWITCH_INVIO_EMAIL_DA_VALIDARE", x => x.ID_SWITCH_INVIO_EMAIL_DA_VALIDARE);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SWITCH_INVIO_EMAIL_DA_VALIDARE");
        }
    }
}
