using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <summary>
    /// La colonna COD_TIPO_CORSO è creata da 20260211081314_AddCOD_TIPO_CORSO:
    /// qui si allinea solo lo snapshot, si censisce la classification CDTPCORSO
    /// e si valorizzano a 'ST' i programmi formativi esistenti.
    /// </summary>
    public partial class ValorizzaCodiceTipoCorso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tipo corso del programma formativo: ST = standard, AG = aggiornamento (idempotente)
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM [dbo].[DZ_CLASSIFICATION] WHERE CODICE = 'CDTPCORSO' AND VLR1 = 'ST')
                    INSERT INTO [dbo].[DZ_CLASSIFICATION] ([CODICE], [VLR1], [VLR2], [Ordine], [Note], [FLG_ATTIVO], [DT_INSERIMENTO])
                    VALUES ('CDTPCORSO', 'ST', 'Standard', 1, 'Tipo corso programma formativo', 1, GETDATE());

                IF NOT EXISTS (SELECT 1 FROM [dbo].[DZ_CLASSIFICATION] WHERE CODICE = 'CDTPCORSO' AND VLR1 = 'AG')
                    INSERT INTO [dbo].[DZ_CLASSIFICATION] ([CODICE], [VLR1], [VLR2], [Ordine], [Note], [FLG_ATTIVO], [DT_INSERIMENTO])
                    VALUES ('CDTPCORSO', 'AG', 'Aggiornamento', 2, 'Tipo corso programma formativo', 1, GETDATE());");

            // Programmi formativi esistenti: tipo corso standard (il trigger di storico registra la modifica)
            migrationBuilder.Sql("UPDATE [dbo].[PROGRAMMI_FORMATIVI] SET COD_TIPO_CORSO = 'ST' WHERE COD_TIPO_CORSO IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // I valori 'ST' assegnati ai programmi esistenti non vengono ripristinati a NULL
            migrationBuilder.Sql("DELETE FROM [dbo].[DZ_CLASSIFICATION] WHERE CODICE = 'CDTPCORSO' AND VLR1 IN ('ST', 'AG')");
        }
    }
}
