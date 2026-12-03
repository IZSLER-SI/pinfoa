using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class ViewGruppiAnimali : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"CREATE OR ALTER VIEW V_CFG_PF_GRUPPI_ANIMALI
AS
SELECT A.VLR1 AS CODICE, A.VLR2 AS VALORE,
CASE WHEN A.VLR3 IS NULL THEN 1 ELSE 2 END AS LIVELLO,
A.VLR3 AS CODICE_PADRE,
A.VLR0 AS FLG_SELEZIONABILE,
A.Ordine AS ORDINE,
B.VLR3 AS COD_RUOLO_DESTINATARIO
FROM dbo.DZ_CLASSIFICATION A
LEFT JOIN dbo.DZ_CLASSIFICATION B
ON (A.VLR1 = B.VLR1 OR A.VLR3 = B.VLR1) AND B.CODICE = 'RACRUDGRPA' AND B.FLG_ATTIVO = 1
WHERE A.CODICE = 'GRPANIMALE'
AND A.FLG_ATTIVO = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"drop view V_CFG_PF_GRUPPI_ANIMALI");
        }
    }
}
