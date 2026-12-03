using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class movecodruolosoggettoinrac : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "COD_RUOLO_SOGGETTO",
                table: "ENTI_FORMATORI");

            migrationBuilder.AddColumn<string>(
                name: "COD_RUOLO_SOGGETTO",
                table: "RAC_USER_ENTI_FORMATORI",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"
                INSERT INTO [dbo].[DZ_CLASSIFICATION]
                       ([CODICE]
                       ,[VLR2]
                       ,[VLR3]
                       ,[Ordine]
                       ,[Note]
                       ,[FLG_ATTIVO]
                       ,[DT_INSERIMENTO]           )
                 VALUES
                       ('MAILREG'
                       ,'Iscrizione alla Piattaforma Nazionale di Formazione degli operatori,  trasportatori e professionisti degli animali'
                       ,'Buongiorno {NOME} {COGNOME},<br/>Le confermiamo il completamento dell&apos;iscrizione dell’ente da lei rappresentato alla Piattaforma Nazionale di Formazione degli operatori, trasportatori e professionisti degli animali<br/>Cordiali saluti<br/>'
                       ,1
                       ,''
                       ,1
                       ,getdate())");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                DELETE FROM [dbo].[DZ_CLASSIFICATION]
                WHERE CODICE = 'MAILREG'");

            migrationBuilder.DropColumn(
                name: "COD_RUOLO_SOGGETTO",
                table: "RAC_USER_ENTI_FORMATORI");

            migrationBuilder.AddColumn<string>(
                name: "COD_RUOLO_SOGGETTO",
                table: "ENTI_FORMATORI",
                type: "varchar(10)",
                unicode: false,
                maxLength: 10,
                nullable: true);
        }
    }
}
