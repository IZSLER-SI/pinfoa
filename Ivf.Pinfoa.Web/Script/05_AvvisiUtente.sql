-- =============================================================================
-- Avvisi mostrati all'utente al login (popup) e riapribili dal link utile
-- "Avviso da PINFOA" in home.
--
-- Tabella: DZ_CLASSIFICATION
--   CODICE     'AVVISOUSER', valore fisso
--   VLR0       ruolo destinatario, NULL = tutti i ruoli
--                1 AMMINISTRATORE
--                2 OPERATORE_IZSLER
--                3 ENTE_VALIDATORE
--                4 REFERENTE        (il "Ministero")
--                5 ENTE_FORMATORE
--                6 CONSULTATORE
--   VLR1       non usato
--   VLR2       titolo, max 255 caratteri
--   VLR3       testo, HTML consentito
--   ORDINE     ordine di concatenazione nel popup
--   FLG_ATTIVO 1 attivo, 0 spento
--
-- Più righe attive confluiscono in un unico popup, ordinate per ORDINE.
-- Il titolo della riga con ORDINE più basso diventa il titolo del popup;
-- le righe successive mostrano il proprio titolo come intestazione di sezione.
--
-- Le righe qui sotto sono di esempio e nascono SPENTE (FLG_ATTIVO = 0).
-- =============================================================================

-- Avviso per tutti i ruoli
INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, VLR1, VLR2, VLR3, ORDINE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('AVVISOUSER', NULL, NULL,
        'Avviso da PINFOA',
        '<p>Testo dell''avviso rivolto a tutti gli utenti.</p>',
        1, 0, GETDATE());

-- Avviso per i soli Enti Formatori
INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, VLR1, VLR2, VLR3, ORDINE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('AVVISOUSER', 5, NULL,
        'Enti Formatori',
        '<p>Testo rivolto ai soli Enti Formatori.</p><ul><li>Prima voce</li><li>Seconda voce</li></ul>',
        2, 0, GETDATE());

-- Accendere un avviso
-- UPDATE DZ_CLASSIFICATION SET FLG_ATTIVO = 1, DT_ULT_AGGIORNAMENTO = GETDATE()
-- WHERE CODICE = 'AVVISOUSER' AND ORDINE = 1;

-- Spegnere tutti gli avvisi
-- UPDATE DZ_CLASSIFICATION SET FLG_ATTIVO = 0, DT_ULT_AGGIORNAMENTO = GETDATE()
-- WHERE CODICE = 'AVVISOUSER';

-- Verificare cosa è attivo
-- SELECT ID_CLASSIFICATION, VLR0, VLR2, ORDINE, FLG_ATTIVO
-- FROM DZ_CLASSIFICATION WHERE CODICE = 'AVVISOUSER' ORDER BY ORDINE;
