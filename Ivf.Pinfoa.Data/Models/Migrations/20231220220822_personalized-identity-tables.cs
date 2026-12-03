using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <inheritdoc />
    public partial class personalizedidentitytables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles");

            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims");

            migrationBuilder.RenameTable(
                name: "AspNetUserTokens",
                newName: "ASP_NET_USER_TOKENS");

            migrationBuilder.RenameTable(
                name: "AspNetUsers",
                newName: "ASP_NET_USERS");

            migrationBuilder.RenameTable(
                name: "AspNetUserRoles",
                newName: "ASP_NET_USER_ROLES");

            migrationBuilder.RenameTable(
                name: "AspNetUserLogins",
                newName: "ASP_NET_USER_LOGINS");

            migrationBuilder.RenameTable(
                name: "AspNetUserClaims",
                newName: "ASP_NET_USER_CLAIMS");

            migrationBuilder.RenameTable(
                name: "AspNetRoles",
                newName: "ASP_NET_ROLES");

            migrationBuilder.RenameTable(
                name: "AspNetRoleClaims",
                newName: "ASP_NET_ROLE_CLAIMS");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "ASP_NET_USERS",
                newName: "EMAIL");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "ASP_NET_USER_ROLES",
                newName: "IX_ASP_NET_USER_ROLES_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "ASP_NET_USER_LOGINS",
                newName: "IX_ASP_NET_USER_LOGINS_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "ASP_NET_USER_CLAIMS",
                newName: "IX_ASP_NET_USER_CLAIMS_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "ASP_NET_ROLE_CLAIMS",
                newName: "IX_ASP_NET_ROLE_CLAIMS_RoleId");

            migrationBuilder.AlterColumn<string>(
                name: "EMAIL",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CITTADINANZA",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CODICE_FISCALE",
                table: "ASP_NET_USERS",
                type: "nchar(16)",
                fixedLength: true,
                maxLength: 16,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "COD_STATO_ISCRIZIONE",
                table: "ASP_NET_USERS",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "COGNOME",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DT_ACCETTAZIONE_PRIVACY",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DT_INSERIMENTO",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<DateTime>(
                name: "DT_NASCITA",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()");

            migrationBuilder.AddColumn<bool>(
                name: "FLG_ATTIVO",
                table: "ASP_NET_USERS",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS",
                type: "varchar(36)",
                unicode: false,
                maxLength: 36,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LUOGO_NASCITA",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NAZIONALITA",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NOME",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NUM_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PEC",
                table: "ASP_NET_USERS",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TP_RECAPITO_TEL",
                table: "ASP_NET_USERS",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_USER_TOKENS",
                table: "ASP_NET_USER_TOKENS",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_USERS",
                table: "ASP_NET_USERS",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_USER_ROLES",
                table: "ASP_NET_USER_ROLES",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_USER_LOGINS",
                table: "ASP_NET_USER_LOGINS",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_USER_CLAIMS",
                table: "ASP_NET_USER_CLAIMS",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_ROLES",
                table: "ASP_NET_ROLES",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ASP_NET_ROLE_CLAIMS",
                table: "ASP_NET_ROLE_CLAIMS",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ALLEGATI",
                columns: table => new
                {
                    ID_INFO_LOGIN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOME_FILE = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    FORMATO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    COD_TIPO_ALLEGATO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    NOTE = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    ENDPOINT = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    COD_DOCUMENTALE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    COD_CONSERVAZIONE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ALLEGATI", x => x.ID_INFO_LOGIN);
                });

            migrationBuilder.CreateTable(
                name: "ASP_NET_USERS_INFO_LOGIN",
                columns: table => new
                {
                    ID_INFO_LOGIN = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_USER = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false),
                    SESSION_ID = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    SESSION_NOTE = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    TIPO_LOGIN = table.Column<string>(type: "char(1)", unicode: false, fixedLength: true, maxLength: 1, nullable: false),
                    COD_UTENTE_LOGIN = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    FLG_SESSIONE_ATTIVA = table.Column<bool>(type: "bit", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ASP_NET_USERS_INFO_LOGIN", x => x.ID_INFO_LOGIN);
                });

            migrationBuilder.CreateTable(
                name: "COMUNI_PROVINCE",
                columns: table => new
                {
                    ID_COMUNI_PROVINCE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_PROVINCIA = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    PROVINCIA = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    COMUNE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    COD_CATASTALE = table.Column<string>(type: "char(4)", unicode: false, fixedLength: true, maxLength: 4, nullable: false),
                    NAZIONE = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    FLG_ITALIA = table.Column<bool>(type: "bit", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_COMUNI_PROVINCE", x => x.ID_COMUNI_PROVINCE);
                });

            migrationBuilder.CreateTable(
                name: "DATI_ENTE_FORMATORE",
                columns: table => new
                {
                    ID_ENTE_FORMATORE = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_USER = table.Column<string>(type: "char(36)", unicode: false, fixedLength: true, maxLength: 36, nullable: false),
                    COD_TIPOLOGIA = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    NOTE_COMMITTENTE = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    RAGIONE_SOCIALE = table.Column<string>(type: "char(5)", unicode: false, fixedLength: true, maxLength: 5, nullable: false),
                    COD_FISCALE = table.Column<string>(type: "varchar(16)", unicode: false, maxLength: 16, nullable: false),
                    PARTITA_IVA = table.Column<string>(type: "varchar(11)", unicode: false, maxLength: 11, nullable: false),
                    COD_RUOLO_SOGGETTO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ID_ALLEGATO_DOC_DELEGA = table.Column<int>(type: "int", nullable: false),
                    ID_INDIRIZZO_SL = table.Column<int>(type: "int", nullable: false),
                    NUM_TELEFONO_SL = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EMAIL_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    PEC_SL = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    COD_LIST_REGIONI_OPERATIVO = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    ID_INDIRIZZO_SOP = table.Column<int>(type: "int", nullable: false),
                    NUM_TELEFONO_SOP = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EMAIL_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    PEC_SOP = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    COGNOME_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    NUM_TELEFONO_REF_SEGR = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    EMAIL_REF_SEGR = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UtenteUltimoAggironamento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATI_ENTE_FORMATORE", x => x.ID_ENTE_FORMATORE);
                });

            migrationBuilder.CreateTable(
                name: "DATI_RESIDENZA",
                columns: table => new
                {
                    ID_RESIDENZA = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ID_USER = table.Column<string>(type: "varchar(36)", unicode: false, maxLength: 36, nullable: false),
                    ID_INDIRIZZO = table.Column<int>(type: "int", maxLength: 10, nullable: false),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UtenteUltimoAggironamento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DATI_RESIDENZA", x => x.ID_RESIDENZA);
                });

            migrationBuilder.CreateTable(
                name: "DZ_CLASSIFICATION",
                columns: table => new
                {
                    ID_CLASSIFICATION = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CODICE = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    VLR0 = table.Column<int>(type: "int", nullable: false),
                    VLR1 = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    VLR2 = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VLR3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ordine = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DZ_CLASSIFICATION", x => x.ID_CLASSIFICATION);
                });

            migrationBuilder.CreateTable(
                name: "DZ_ENDPINT",
                columns: table => new
                {
                    ID_ENDPOINT = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    COD_ENDPOINT = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    ENDPOINT = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    TNS = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    USERNAME = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    PASSWORD = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    KEY = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    NOTE = table.Column<string>(type: "varchar(255)", unicode: false, maxLength: 255, nullable: false),
                    Attivo = table.Column<bool>(type: "bit", nullable: false),
                    DtInsertimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DtUltimoAggiornamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UtenteUltimoAggironamento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DZ_ENDPINT", x => x.ID_ENDPOINT);
                });

            migrationBuilder.CreateTable(
                name: "INDIRIZZI",
                columns: table => new
                {
                    ID_INDIRIZZO = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    INDIRIZZO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CIVICO = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false),
                    CAP = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    COD_PROVINCIA = table.Column<string>(type: "char(2)", unicode: false, fixedLength: true, maxLength: 2, nullable: false),
                    COMUNE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NAZIONE = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FLG_ATTIVO = table.Column<bool>(type: "bit", nullable: false),
                    DT_INSERIMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    DT_ULT_AGGIORNAMENTO = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    ID_USER_ULT_AGGIORNAMENTO = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INDIRIZZI", x => x.ID_INDIRIZZO);
                });

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_ROLE_CLAIMS_ASP_NET_ROLES_RoleId",
                table: "ASP_NET_ROLE_CLAIMS",
                column: "RoleId",
                principalTable: "ASP_NET_ROLES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USER_CLAIMS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_CLAIMS",
                column: "UserId",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USER_LOGINS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_LOGINS",
                column: "UserId",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USER_ROLES_ASP_NET_ROLES_RoleId",
                table: "ASP_NET_USER_ROLES",
                column: "RoleId",
                principalTable: "ASP_NET_ROLES",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USER_ROLES_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_ROLES",
                column: "UserId",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ASP_NET_USER_TOKENS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_TOKENS",
                column: "UserId",
                principalTable: "ASP_NET_USERS",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_ROLE_CLAIMS_ASP_NET_ROLES_RoleId",
                table: "ASP_NET_ROLE_CLAIMS");

            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USER_CLAIMS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_CLAIMS");

            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USER_LOGINS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_LOGINS");

            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USER_ROLES_ASP_NET_ROLES_RoleId",
                table: "ASP_NET_USER_ROLES");

            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USER_ROLES_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_ROLES");

            migrationBuilder.DropForeignKey(
                name: "FK_ASP_NET_USER_TOKENS_ASP_NET_USERS_UserId",
                table: "ASP_NET_USER_TOKENS");

            migrationBuilder.DropTable(
                name: "ALLEGATI");

            migrationBuilder.DropTable(
                name: "ASP_NET_USERS_INFO_LOGIN");

            migrationBuilder.DropTable(
                name: "COMUNI_PROVINCE");

            migrationBuilder.DropTable(
                name: "DATI_ENTE_FORMATORE");

            migrationBuilder.DropTable(
                name: "DATI_RESIDENZA");

            migrationBuilder.DropTable(
                name: "DZ_CLASSIFICATION");

            migrationBuilder.DropTable(
                name: "DZ_ENDPINT");

            migrationBuilder.DropTable(
                name: "INDIRIZZI");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_USERS",
                table: "ASP_NET_USERS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_USER_TOKENS",
                table: "ASP_NET_USER_TOKENS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_USER_ROLES",
                table: "ASP_NET_USER_ROLES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_USER_LOGINS",
                table: "ASP_NET_USER_LOGINS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_USER_CLAIMS",
                table: "ASP_NET_USER_CLAIMS");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_ROLES",
                table: "ASP_NET_ROLES");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ASP_NET_ROLE_CLAIMS",
                table: "ASP_NET_ROLE_CLAIMS");

            migrationBuilder.DropColumn(
                name: "CITTADINANZA",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "CODICE_FISCALE",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "COD_STATO_ISCRIZIONE",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "COGNOME",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "DT_ACCETTAZIONE_PRIVACY",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "DT_INSERIMENTO",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "DT_NASCITA",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "DT_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "FLG_ATTIVO",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "ID_USER_ULT_AGGIORNAMENTO",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "LUOGO_NASCITA",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "NAZIONALITA",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "NOME",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "NUM_RECAPITO_TEL",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "PEC",
                table: "ASP_NET_USERS");

            migrationBuilder.DropColumn(
                name: "TP_RECAPITO_TEL",
                table: "ASP_NET_USERS");

            migrationBuilder.RenameTable(
                name: "ASP_NET_USERS",
                newName: "AspNetUsers");

            migrationBuilder.RenameTable(
                name: "ASP_NET_USER_TOKENS",
                newName: "AspNetUserTokens");

            migrationBuilder.RenameTable(
                name: "ASP_NET_USER_ROLES",
                newName: "AspNetUserRoles");

            migrationBuilder.RenameTable(
                name: "ASP_NET_USER_LOGINS",
                newName: "AspNetUserLogins");

            migrationBuilder.RenameTable(
                name: "ASP_NET_USER_CLAIMS",
                newName: "AspNetUserClaims");

            migrationBuilder.RenameTable(
                name: "ASP_NET_ROLES",
                newName: "AspNetRoles");

            migrationBuilder.RenameTable(
                name: "ASP_NET_ROLE_CLAIMS",
                newName: "AspNetRoleClaims");

            migrationBuilder.RenameColumn(
                name: "EMAIL",
                table: "AspNetUsers",
                newName: "Email");

            migrationBuilder.RenameIndex(
                name: "IX_ASP_NET_USER_ROLES_RoleId",
                table: "AspNetUserRoles",
                newName: "IX_AspNetUserRoles_RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_ASP_NET_USER_LOGINS_UserId",
                table: "AspNetUserLogins",
                newName: "IX_AspNetUserLogins_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ASP_NET_USER_CLAIMS_UserId",
                table: "AspNetUserClaims",
                newName: "IX_AspNetUserClaims_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_ASP_NET_ROLE_CLAIMS_RoleId",
                table: "AspNetRoleClaims",
                newName: "IX_AspNetRoleClaims_RoleId");

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "AspNetUsers",
                type: "nvarchar(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUsers",
                table: "AspNetUsers",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserTokens",
                table: "AspNetUserTokens",
                columns: new[] { "UserId", "LoginProvider", "Name" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserRoles",
                table: "AspNetUserRoles",
                columns: new[] { "UserId", "RoleId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserLogins",
                table: "AspNetUserLogins",
                columns: new[] { "LoginProvider", "ProviderKey" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetUserClaims",
                table: "AspNetUserClaims",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoles",
                table: "AspNetRoles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_AspNetRoleClaims",
                table: "AspNetRoleClaims",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                table: "AspNetUserClaims",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                table: "AspNetUserLogins",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId",
                principalTable: "AspNetRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                table: "AspNetUserRoles",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                table: "AspNetUserTokens",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
