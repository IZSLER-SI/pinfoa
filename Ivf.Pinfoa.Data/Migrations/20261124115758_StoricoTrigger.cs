using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ivf.Pinfoa.Data.Migrations
{
    /// <summary>
    /// Tabelle *_STORICO e trigger AFTER UPDATE che ne scrivono le righe (storico delle modifiche).
    /// Erano stati creati a mano sui database esistenti e mancavano dalle migrazioni: su un database nuovo
    /// l'applicazione non li avrebbe avuti (il modello li dichiara con HasTrigger in PinfoaDbContext).
    /// Ogni oggetto viene creato solo se non esiste, quindi sui database esistenti la migrazione non cambia nulla.
    /// </summary>
    public partial class StoricoTrigger : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[ASP_NET_ROLES_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[ASP_NET_ROLES_STORICO] (
    [ID_ASP_NET_ROLES_STORICO] int IDENTITY(1,1) NOT NULL,
    [Id] nvarchar(450) NULL,
    [RUOLO] nvarchar(256) NULL,
    [RUOLONORMALIZZATO] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [Attivo] bit NOT NULL,
    [DtInsertimento] datetime2(7) NOT NULL,
    [DtUltimoAggiornamento] datetime2(7) NULL,
    [IsSelezionabile] bit NOT NULL,
    [UtenteUltimoAggironamento] nvarchar(max) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[ASP_NET_USERS_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[ASP_NET_USERS_STORICO] (
    [ID_USER_STORICO] int IDENTITY(1,1) NOT NULL,
    [Id] nvarchar(450) NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [EMAIL] nvarchar(50) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset(7) NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    [CITTADINANZA] nvarchar(50) NOT NULL,
    [CODICE_FISCALE] nchar(16) NOT NULL,
    [COD_STATO_ISCRIZIONE] int NOT NULL,
    [COGNOME] nvarchar(50) NOT NULL,
    [DT_ACCETTAZIONE_PRIVACY] datetime2(7) NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_NASCITA] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [LUOGO_NASCITA] nvarchar(50) NOT NULL,
    [NAZIONALITA] nvarchar(50) NOT NULL,
    [NOME] nvarchar(50) NOT NULL,
    [NUM_RECAPITO_TEL] nvarchar(20) NULL,
    [PEC] nvarchar(50) NULL,
    [TP_RECAPITO_TEL] nvarchar(3) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[EDIZIONI_AREE_PERTINENZE_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[EDIZIONI_AREE_PERTINENZE_STORICO] (
    [ID_EDIZIONE_AREA_PERTINENZA_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_EDIZIONE_AREA_PERTINENZA] int NOT NULL,
    [ID_EDIZIONE] int NOT NULL,
    [ID_PF_AREA_PERTINENZA] int NOT NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[EDIZIONI_DOCENTI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[EDIZIONI_DOCENTI_STORICO] (
    [ID_EDIZIONE_DOCENTE_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_EDIZIONE_DOCENTE] int NULL,
    [ID_PF_DOCENTE] int NOT NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [ID_EDIZIONE] int NOT NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[ENTI_FORMATORI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[ENTI_FORMATORI_STORICO] (
    [ID_ENTE_FORMATORE_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_ENTE_FORMATORE] int NULL,
    [ID_USER_CREATORE] nvarchar(450) NOT NULL,
    [COD_TIPOLOGIA] varchar(10) NULL,
    [RAGIONE_SOCIALE] nvarchar(100) NULL,
    [COD_FISCALE] varchar(16) NULL,
    [PARTITA_IVA] varchar(11) NULL,
    [ID_ALLEGATO_DOC_DELEGA] int NULL,
    [ID_INDIRIZZO_SL] int NULL,
    [NUM_TELEFONO_SL] varchar(20) NULL,
    [EMAIL_SL] varchar(50) NULL,
    [PEC_SL] varchar(50) NULL,
    [COD_LIST_REGIONI_OPERATIVO] varchar(255) NULL,
    [ID_INDIRIZZO_SOP] int NULL,
    [NUM_TELEFONO_SOP] varchar(20) NULL,
    [EMAIL_SOP] varchar(50) NULL,
    [PEC_SOP] varchar(50) NULL,
    [NOME_REF_SEGR] varchar(50) NULL,
    [COGNOME_REF_SEGR] varchar(50) NULL,
    [NUM_TELEFONO_REF_SEGR] varchar(20) NULL,
    [EMAIL_REF_SEGR] varchar(50) NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[ENTI_VALIDATORI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[ENTI_VALIDATORI_STORICO] (
    [ID_ENTE_VALIDATORE_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_ENTE_VALIDATORE] int NULL,
    [RAGIONE_SOCIALE] nvarchar(100) NULL,
    [COD_FISCALE] varchar(16) NULL,
    [COD_LIST_REGIONI_COMPETENZA] varchar(255) NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[INDIRIZZI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[INDIRIZZI_STORICO] (
    [ID_INDIRIZZO_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_INDIRIZZO] int NULL,
    [INDIRIZZO] nvarchar(100) NULL,
    [CIVICO] varchar(10) NULL,
    [CAP] nvarchar(5) NULL,
    [COD_PROVINCIA] char(2) NULL,
    [COMUNE] nvarchar(50) NULL,
    [NAZIONE] nvarchar(50) NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[PF_AREE_PERTINENZE_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[PF_AREE_PERTINENZE_STORICO] (
    [ID_PF_AREA_PERTINENZA_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_PF_AREA_PERTINENZA] int NULL,
    [COD_REGIONE_2] nvarchar(10) NOT NULL,
    [ID_PROGRAMMA_FORMATIVO] int NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[PF_DOCENTI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[PF_DOCENTI_STORICO] (
    [ID_PF_DOCENTI_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_PF_DOCENTE] int NULL,
    [COD_RUOLO] nvarchar(10) NOT NULL,
    [NOME] nvarchar(50) NOT NULL,
    [COGNOME] nvarchar(50) NOT NULL,
    [CODICE_FISCALE] nvarchar(16) NOT NULL,
    [TITOLO_STUDIO] nvarchar(100) NOT NULL,
    [DT_AGGIORNAMENTO_CV] date NOT NULL,
    [ID_PROGRAMMA_NORMATIVO] int NOT NULL,
    [ID_ALLEGATO_CV] int NOT NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL,
    [FLG_VISIBILITA_PF] bit NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[PF_GRUPPI_ANIMALI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[PF_GRUPPI_ANIMALI_STORICO] (
    [ID_PF_GRUPPO_ANIMALE_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_PF_GRUPPO_ANIMALE] int NULL,
    [COD_GRUPPO_ANIMALE] nvarchar(10) NOT NULL,
    [ID_PROGRAMMA_FORMATIVO] int NOT NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[RAC_USER_ENTI_FORMATORI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[RAC_USER_ENTI_FORMATORI_STORICO] (
    [ID_RAC_USER_ENTI_FORMATORI_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_USER] nvarchar(450) NULL,
    [ID_ENTI_FORMATORI] int NULL,
    [COD_RUOLO_SOGGETTO] varchar(10) NOT NULL,
    [Attivo] bit NOT NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[RAC_USER_ENTI_VALIDATORI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[RAC_USER_ENTI_VALIDATORI_STORICO] (
    [ID_RAC_USER_ENTI_VALIDATORI_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_USER] nvarchar(450) NULL,
    [ID_ENTI_FORMATORI] int NULL,
    [Attivo] bit NOT NULL,
    [DtInsertimento] datetime2(7) NOT NULL,
    [DtUltimoAggiornamento] datetime2(7) NULL,
    [UtenteUltimoAggiornamento] nvarchar(max) NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[SOGGETTI_FORMATI_STORICO]', N'U') IS NULL
CREATE TABLE [dbo].[SOGGETTI_FORMATI_STORICO] (
    [ID_SOGGETTO_FORMATO_STORICO] int IDENTITY(1,1) NOT NULL,
    [ID_SOGGETTO_FORMATO] int NULL,
    [CODICE_FISCALE] nvarchar(100) NOT NULL,
    [NOME] nvarchar(50) NOT NULL,
    [COGNOME] nvarchar(50) NOT NULL,
    [DT_SUPERAMENTO_CORSO] date NOT NULL,
    [ID_EDIZIONE] int NOT NULL,
    [FLG_ATTIVO] bit NOT NULL,
    [DT_INSERIMENTO] datetime2(7) NOT NULL,
    [DT_ULT_AGGIORNAMENTO] datetime2(7) NULL,
    [ID_USER_ULT_AGGIORNAMENTO] nvarchar(450) NULL,
    [DT_SCADENZA_FORMAZIONE] date NOT NULL,
    [DT_STORICO_INSERIMENTO] datetime2(7) NULL
);");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_ASP_NET_ROLES_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_ASP_NET_ROLES_STORICO] ON [dbo].[ASP_NET_ROLES] AFTER UPDATE
AS
BEGIN
    insert into ASP_NET_ROLES_STORICO  (Id, RUOLO, RUOLONORMALIZZATO, ConcurrencyStamp, Attivo, DtInsertimento, DtUltimoAggiornamento, IsSelezionabile, UtenteUltimoAggironamento) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_ASP_NET_USERS_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_ASP_NET_USERS_STORICO] ON [dbo].[ASP_NET_USERS] AFTER UPDATE
AS
BEGIN
     INSERT INTO dbo.ASP_NET_USERS_STORICO (Id, UserName, NormalizedUserName, EMAIL, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, CITTADINANZA, CODICE_FISCALE, COD_STATO_ISCRIZIONE, COGNOME, DT_ACCETTAZIONE_PRIVACY, DT_INSERIMENTO, DT_NASCITA, DT_ULT_AGGIORNAMENTO, FLG_ATTIVO, ID_USER_ULT_AGGIORNAMENTO, LUOGO_NASCITA, NAZIONALITA, NOME, NUM_RECAPITO_TEL, PEC, TP_RECAPITO_TEL)  SELECT * FROM inserted;
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_EDIZIONI_AREE_PERTINENZE_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_EDIZIONI_AREE_PERTINENZE_STORICO] ON [dbo].[EDIZIONI_AREE_PERTINENZE] AFTER UPDATE
AS
BEGIN
    insert into EDIZIONI_AREE_PERTINENZE_STORICO (ID_EDIZIONE_AREA_PERTINENZA, ID_EDIZIONE, ID_PF_AREA_PERTINENZA, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO)  SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_EDIZIONI_DOCENTI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_EDIZIONI_DOCENTI_STORICO] ON [dbo].[EDIZIONI_DOCENTI] AFTER UPDATE
AS
BEGIN
    insert into EDIZIONI_DOCENTI_STORICO (ID_EDIZIONE_DOCENTE, ID_PF_DOCENTE, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO, ID_EDIZIONE)   SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_EDIZIONI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_EDIZIONI_STORICO] ON [dbo].[EDIZIONI] AFTER UPDATE
AS
BEGIN
    insert into EDIZIONI_STORICO (ID_EDIZIONE,
                                  TITOLO,
                                  NUM_MAX_PARTECIPANTI,
                                  DT_INIZIO,
                                  DT_FINE,
                                  SEDE_SVOLGIMENTO,
                                  ENDPOINT_FAD,
                                  EMAIL_SEGRETERIA,
                                  NUM_TEL_SEGRETERIA,
                                  ID_ALLEGATO_EDIZIONE,
                                  ID_INDIRIZZO_SVOLGIMENTO,
                                  FLG_ATTIVO,
                                  DT_INSERIMENTO,
                                  DT_ULT_AGGIORNAMENTO,
                                  ID_USER_ULT_AGGIORNAMENTO,
                                  ID_PROGRAMMA_FORMATIVO,
                                  ID_STATO_EDIZIONE,
                                  NOTE_STATO,
                                  ID_EDIZIONE_ORIGINARIO,
                                  COD_FLAG_CLONAZIONE,
                                  DT_ASS_RESP_RISP_DM)   SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_ENTI_FORMATORI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_ENTI_FORMATORI_STORICO] ON [dbo].[ENTI_FORMATORI] AFTER UPDATE
AS
BEGIN
    insert into ENTI_FORMATORI_STORICO (ID_ENTE_FORMATORE          , ID_USER_CREATORE, COD_TIPOLOGIA, RAGIONE_SOCIALE, COD_FISCALE, PARTITA_IVA, ID_ALLEGATO_DOC_DELEGA, ID_INDIRIZZO_SL, NUM_TELEFONO_SL, EMAIL_SL, PEC_SL, COD_LIST_REGIONI_OPERATIVO, ID_INDIRIZZO_SOP, NUM_TELEFONO_SOP, EMAIL_SOP, PEC_SOP, NOME_REF_SEGR, COGNOME_REF_SEGR, NUM_TELEFONO_REF_SEGR, EMAIL_REF_SEGR, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_ENTI_VALIDATORI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_ENTI_VALIDATORI_STORICO] ON [dbo].[ENTI_VALIDATORI] AFTER UPDATE
AS
BEGIN
    insert into ENTI_VALIDATORI_STORICO (ID_ENTE_VALIDATORE          ,RAGIONE_SOCIALE, COD_FISCALE, COD_LIST_REGIONI_COMPETENZA, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_INDIRIZZI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_INDIRIZZI_STORICO] ON [dbo].[INDIRIZZI] AFTER UPDATE
AS
BEGIN
    insert into INDIRIZZI_STORICO (ID_INDIRIZZO,INDIRIZZO, CIVICO, CAP, COD_PROVINCIA, COMUNE, NAZIONE, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_PF_DOCENTI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_PF_DOCENTI_STORICO] ON [dbo].[PF_DOCENTI] AFTER UPDATE
AS
BEGIN
    insert into PF_DOCENTI_STORICO (ID_PF_DOCENTE, COD_RUOLO, NOME, COGNOME, CODICE_FISCALE, TITOLO_STUDIO, DT_AGGIORNAMENTO_CV, ID_PROGRAMMA_NORMATIVO, ID_ALLEGATO_CV, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO, FLG_VISIBILITA_PF)   SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_PF_GRUPPI_ANIMALI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_PF_GRUPPI_ANIMALI_STORICO] ON [dbo].[PF_GRUPPI_ANIMALI] AFTER UPDATE
AS
BEGIN
    insert into PF_GRUPPI_ANIMALI_STORICO (ID_PF_GRUPPO_ANIMALE, COD_GRUPPO_ANIMALE, ID_PROGRAMMA_FORMATIVO, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO)   SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_PROGRAMMI_FORMATIVI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_PROGRAMMI_FORMATIVI_STORICO] ON [dbo].[PROGRAMMI_FORMATIVI] AFTER UPDATE
AS
BEGIN
    INSERT INTO PROGRAMMI_FORMATIVI_STORICO (
        ID_PROGRAMMA_FORMATIVO, TITOLO, TP_PRODUZIONE, COD_RUOLO_DESTINATARIO, 
        FLG_RIDUZIONE_ORARIO_30, FLG_RIDUZIONE_ORARIO_20, COD_METODOLOGIA_DIDATTICA, 
        COD_TP_VERIFICA_FINALE, DT_PRESENTAZIONE, ID_STATO, NOTE_STATO, 
        DT_ULT_AGG_STATO, ID_USER_ULT_AGG_STATO, ID_NORMA_RIFERIMENTO, 
        ID_ENTE_FORMATORE, ID_ALLEGATO_PF, FLG_ATTIVO, DT_INSERIMENTO, 
        DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO, FLG_GEST_EXT
    )
    SELECT 
        ID_PROGRAMMA_FORMATIVO, TITOLO, TP_PRODUZIONE, COD_RUOLO_DESTINATARIO, 
        FLG_RIDUZIONE_ORARIO_30, FLG_RIDUZIONE_ORARIO_20, COD_METODOLOGIA_DIDATTICA, 
        COD_TP_VERIFICA_FINALE, DT_PRESENTAZIONE, ID_STATO, NOTE_STATO, 
        DT_ULT_AGG_STATO, ID_USER_ULT_AGG_STATO, ID_NORMA_RIFERIMENTO, 
        ID_ENTE_FORMATORE, ID_ALLEGATO_PF, FLG_ATTIVO, DT_INSERIMENTO, 
        DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO, FLG_GEST_EXT
    FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_RAC_USER_ENTI_FORMATORI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_RAC_USER_ENTI_FORMATORI_STORICO] ON [dbo].[RAC_USER_ENTI_FORMATORI] AFTER UPDATE
AS
BEGIN
    insert into RAC_USER_ENTI_FORMATORI_STORICO (ID_USER, ID_ENTI_FORMATORI, COD_RUOLO_SOGGETTO, Attivo) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_RAC_USER_ENTI_VALIDATORI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_RAC_USER_ENTI_VALIDATORI_STORICO] ON [dbo].[RAC_USER_ENTI_VALIDATORI] AFTER UPDATE
AS
BEGIN
    insert into RAC_USER_ENTI_VALIDATORI_STORICO (ID_USER, ID_ENTI_FORMATORI, Attivo, DtInsertimento, DtUltimoAggiornamento, UtenteUltimoAggiornamento) SELECT * FROM inserted
END');");

            migrationBuilder.Sql(@"IF OBJECT_ID(N'[dbo].[TRG_SOGGETTI_FORMATI_STORICO]', N'TR') IS NULL
EXEC(N'CREATE TRIGGER [dbo].[TRG_SOGGETTI_FORMATI_STORICO] ON [dbo].[SOGGETTI_FORMATI] AFTER UPDATE
AS
BEGIN
    insert into SOGGETTI_FORMATI_STORICO (ID_SOGGETTO_FORMATO, CODICE_FISCALE, NOME, COGNOME, DT_SUPERAMENTO_CORSO, ID_EDIZIONE, FLG_ATTIVO, DT_INSERIMENTO, DT_ULT_AGGIORNAMENTO, ID_USER_ULT_AGGIORNAMENTO, DT_SCADENZA_FORMAZIONE)  SELECT * FROM inserted
END');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Nessuna azione: le tabelle di storico contengono dati e sui database esistenti preesistevano a questa migrazione.
        }
    }
}
