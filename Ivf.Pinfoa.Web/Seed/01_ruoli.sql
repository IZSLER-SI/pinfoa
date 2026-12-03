-- Generato dall'ambiente di sviluppo PINFOA. Script idempotente: inserisce i dati solo se la tabella e' vuota.
-- Ruoli applicativi. Gli Id devono restare questi: il codice ne usa alcuni direttamente.
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM [ASP_NET_ROLES])
BEGIN
    INSERT INTO [ASP_NET_ROLES] ([Id], [RUOLO], [RUOLONORMALIZZATO], [ConcurrencyStamp], [Attivo], [DtInsertimento], [DtUltimoAggiornamento], [IsSelezionabile], [UtenteUltimoAggironamento]) VALUES
        (N'029A8B97-B1EF-402A-BD62-25E6B59447DA', N'Ente Validatore', N'ENTE_VALIDATORE', NULL, 1, '2024-01-08T00:00:00.000', NULL, 0, NULL),
        (N'0A8E9082-08AB-46B8-B547-75EEEEE4627A', N'Ente Formatore', N'ENTE_FORMATORE', NULL, 1, '2024-01-08T00:00:00.000', NULL, 1, NULL),
        (N'2dc37319-e3a5-49f0-b1cd-36f680c4b75d', N'Operatore IZSLER', N'OPERATORE_IZSLER', NULL, 1, '2024-02-06T12:16:55.730', NULL, 0, NULL),
        (N'A93CA3EF-CD00-4F17-BAE4-136A1D060824', N'Amministratore', N'AMMINISTRATORE', NULL, 1, '2024-01-08T00:00:00.000', NULL, 0, NULL),
        (N'E62AAA83-4A9B-4268-A35C-5C6BE1A1FF0B', N'Referente', N'REFERENTE', NULL, 1, '2024-01-08T00:00:00.000', NULL, 0, NULL),
        (N'E62AAA83-4A9B-4268-A35C-5C6BE1A1FF0Z', N'Consultatore', N'CONSULTATORE', NULL, 1, '2024-01-08T00:00:00.000', NULL, 0, NULL);
END
