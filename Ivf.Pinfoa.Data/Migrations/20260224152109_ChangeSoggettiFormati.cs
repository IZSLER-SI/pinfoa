using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSoggettiFormati : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER   VIEW V_SOGGETTI_FORMATI
AS
SELECT SF.ID_SOGGETTO_FORMATO, SF.CODICE_FISCALE, SF.COGNOME, SF.NOME, SF.DT_SUPERAMENTO_CORSO, SF.DT_SCADENZA_FORMAZIONE, PF.ID_PROGRAMMA_FORMATIVO
FROM SOGGETTI_FORMATI SF
INNER JOIN EDIZIONI E on SF.ID_EDIZIONE = E.ID_EDIZIONE AND E.FLG_ATTIVO = 1
INNER JOIN PROGRAMMI_FORMATIVI PF on E.ID_PROGRAMMA_FORMATIVO = PF.ID_PROGRAMMA_FORMATIVO AND PF.FLG_ATTIVO = 1 AND PF.ID_STATO IN (8,9,19)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view V_SOGGETTI_FORMATI");
        }
    }
}
