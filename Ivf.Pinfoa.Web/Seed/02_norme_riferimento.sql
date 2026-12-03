-- Generato dall'ambiente di sviluppo PINFOA. Script idempotente: inserisce i dati solo se la tabella e' vuota.
-- Norme di riferimento. Gli Id sono richiamati da DZ_CLASSIFICATION (RUODESTFOR.VLR3).
SET NOCOUNT ON;
IF NOT EXISTS (SELECT 1 FROM [NORME_RIFERIMENTO])
BEGIN
    SET IDENTITY_INSERT [NORME_RIFERIMENTO] ON;
    INSERT INTO [NORME_RIFERIMENTO] ([ID_NORMA_RIFERIMENTO], [NOME], [DESCRIZIONE], [NOTE], [FLG_SELEZIONABILE], [FLG_ATTIVO], [DT_INSERIMENTO], [DT_ULT_AGGIORNAMENTO], [NOME_BREVE]) VALUES
        (2, N'Decreto Min. Salute 6 settembre 2023 - GU n.243 del 17-10-2023', N'Decreto Min. Salute 6 settembre 2023 - GU n.243 del 17-10-2023', N'Decreto Min. Salute 6 settembre 2023 - GU n.243 del 17-10-2023', 1, 1, '2024-03-01T14:49:38.000', '2024-03-01T14:49:33.000', N'DM del 6/9/2023'),
        (4, N'Decreto Min. Salute 03 aprile 2025 - GU n.120 del 26-5-2025', N'Decreto Min. Salute 03 aprile 2025 - GU n.120 del 26-5-2025', N'Decreto Min. Salute 03 aprile 2025 - GU n.120 del 26-5-2025', 1, 1, '2024-03-01T14:49:38.000', '2024-03-01T14:49:33.000', N'DM del 3/4/2025');
    SET IDENTITY_INSERT [NORME_RIFERIMENTO] OFF;
END
