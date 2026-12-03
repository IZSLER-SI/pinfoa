using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultLoginExpiration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO [dbo].[DZ_CLASSIFICATION]
                       ([CODICE]
                       ,[VLR0]
                       ,[VLR1]
                       ,[Ordine]
                       ,[Note]
                       ,[FLG_ATTIVO]
                       ,[DT_INSERIMENTO])
                 VALUES
                       ('LOGEXP_MIN'
                       ,30
                       ,'30'
                       ,1
                       ,'Durata login in minuti'
                       ,1
                       ,getdate())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM [dbo].[DZ_CLASSIFICATION] WHERE CODICE='LOGEXP_MIN'  AND FLG_ATTIVO=1
            ");
        }
    }
}
