/* =============================================================================
   Verifica dei destinatari dell'invio email massivo (pagina /sendEmail)

   Ogni query replica un filtro applicato dal codice, così da poter confrontare
   a mano i numeri con quelli mostrati dalla pagina.

   Regole implementate dal programma:
   - utente ammesso  : FLG_ATTIVO = 1 AND COD_STATO_ISCRIZIONE = 9 AND EMAIL valorizzata
   - ente ammesso    : FLG_ATTIVO = 1 AND EMAIL_REF_SEGR valorizzata
   - deduplica degli indirizzi: senza distinzione fra maiuscole e minuscole
     (le collation SQL Server predefinite sono già case-insensitive)
   ============================================================================= */


/* -----------------------------------------------------------------------------
   1. ENTI FORMATORI — un messaggio per ente
      TO  = EMAIL_REF_SEGR, CC = EMAIL_SOP (se valorizzata), BCC = utenti collegati
      Il numero di righe di questa query = numero di messaggi che partiranno.
   ----------------------------------------------------------------------------- */
SELECT
    ef.ID_ENTE_FORMATORE,
    ef.RAGIONE_SOCIALE,
    ef.EMAIL_REF_SEGR                              AS destinatario_TO,
    NULLIF(LTRIM(RTRIM(ISNULL(ef.EMAIL_SOP, ''))), '') AS destinatario_CC,
    (
        SELECT COUNT(DISTINCT u.EMAIL)
        FROM RAC_USER_ENTI_FORMATORI rac
        JOIN ASP_NET_USERS u ON u.Id = rac.ID_USER
        WHERE rac.ID_ENTI_FORMATORI = ef.ID_ENTE_FORMATORE
          AND rac.Attivo = 1
          AND u.FLG_ATTIVO = 1
          AND u.COD_STATO_ISCRIZIONE = 9
          AND LTRIM(RTRIM(ISNULL(u.EMAIL, ''))) <> ''
    )                                              AS destinatari_BCC
FROM ENTI_FORMATORI ef
WHERE ef.FLG_ATTIVO = 1
  AND LTRIM(RTRIM(ISNULL(ef.EMAIL_REF_SEGR, ''))) <> ''
ORDER BY ef.RAGIONE_SOCIALE;


/* -----------------------------------------------------------------------------
   2. ENTI FORMATORI SCARTATI — nessuna email per questi enti
      Compaiono nel riepilogo come "Enti senza referente valido".
   ----------------------------------------------------------------------------- */
SELECT
    ef.ID_ENTE_FORMATORE,
    ef.RAGIONE_SOCIALE,
    ef.EMAIL_REF_SEGR,
    ef.EMAIL_SOP
FROM ENTI_FORMATORI ef
WHERE ef.FLG_ATTIVO = 1
  AND LTRIM(RTRIM(ISNULL(ef.EMAIL_REF_SEGR, ''))) = ''
ORDER BY ef.RAGIONE_SOCIALE;


/* -----------------------------------------------------------------------------
   3. ENTI FORMATORI — dettaglio degli utenti in copia nascosta
      Da confrontare con il contenuto dei file .eml salvati in modalità di prova.
   ----------------------------------------------------------------------------- */
SELECT
    ef.RAGIONE_SOCIALE,
    ef.EMAIL_REF_SEGR      AS destinatario_TO,
    u.EMAIL                AS destinatario_BCC,
    u.COGNOME,
    u.NOME,
    r.RUOLONORMALIZZATO    AS ruolo
FROM ENTI_FORMATORI ef
JOIN RAC_USER_ENTI_FORMATORI rac ON rac.ID_ENTI_FORMATORI = ef.ID_ENTE_FORMATORE
JOIN ASP_NET_USERS u             ON u.Id = rac.ID_USER
LEFT JOIN ASP_NET_USER_ROLES ur  ON ur.UserId = u.Id
LEFT JOIN ASP_NET_ROLES r        ON r.Id = ur.RoleId
WHERE ef.FLG_ATTIVO = 1
  AND LTRIM(RTRIM(ISNULL(ef.EMAIL_REF_SEGR, ''))) <> ''
  AND rac.Attivo = 1
  AND u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND LTRIM(RTRIM(ISNULL(u.EMAIL, ''))) <> ''
ORDER BY ef.RAGIONE_SOCIALE, u.COGNOME, u.NOME;


/* -----------------------------------------------------------------------------
   4. ENTI VALIDATORI — tutti in copia nascosta, un messaggio ogni 100 indirizzi
      Il ruolo REFERENTE NON è incluso: è una scelta esplicita.
   ----------------------------------------------------------------------------- */
SELECT DISTINCT
    u.EMAIL,
    u.COGNOME,
    u.NOME
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
  AND u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
ORDER BY u.COGNOME, u.NOME;


/* -----------------------------------------------------------------------------
   5. CONSULTATORI — stessa logica del gruppo precedente
   ----------------------------------------------------------------------------- */
SELECT DISTINCT
    u.EMAIL,
    u.COGNOME,
    u.NOME
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'CONSULTATORE'
  AND u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
ORDER BY u.COGNOME, u.NOME;


/* -----------------------------------------------------------------------------
   6. RIEPILOGO — i numeri da confrontare con quelli della pagina
      "messaggi" = quanti invii partiranno, "destinatari" = quante persone.
   ----------------------------------------------------------------------------- */
SELECT
    'Enti Formatori' AS gruppo,
    (SELECT COUNT(*)
     FROM ENTI_FORMATORI ef
     WHERE ef.FLG_ATTIVO = 1
       AND LTRIM(RTRIM(ISNULL(ef.EMAIL_REF_SEGR, ''))) <> '') AS messaggi,
    NULL AS destinatari_in_bcc
UNION ALL
SELECT
    'Enti Validatori',
    (COUNT(DISTINCT u.EMAIL) + 99) / 100,
    COUNT(DISTINCT u.EMAIL)
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
  AND u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
UNION ALL
SELECT
    'Consultatori',
    (COUNT(DISTINCT u.EMAIL) + 99) / 100,
    COUNT(DISTINCT u.EMAIL)
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'CONSULTATORE'
  AND u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> '';


/* -----------------------------------------------------------------------------
   7. QUALITÀ DEL DATO — indirizzi che il programma scarterà

      Il parsing degli indirizzi è severo: rifiuta ciò che non ha un dominio e
      ciò che non è un singolo indirizzo. Per un ENTE FORMATORE un referente
      scartato significa che l'intero ente resta senza comunicazione.
   ----------------------------------------------------------------------------- */

-- 7a. Referenti con PIÙ indirizzi nello stesso campo: l'ente viene scartato in blocco
SELECT ID_ENTE_FORMATORE, RAGIONE_SOCIALE, EMAIL_REF_SEGR
FROM ENTI_FORMATORI
WHERE FLG_ATTIVO = 1
  AND (EMAIL_REF_SEGR LIKE '%;%' OR EMAIL_REF_SEGR LIKE '%,%');

-- 7b. Referenti formalmente sospetti: senza @, oppure senza punto nel dominio
SELECT ID_ENTE_FORMATORE, RAGIONE_SOCIALE, EMAIL_REF_SEGR
FROM ENTI_FORMATORI
WHERE FLG_ATTIVO = 1
  AND LTRIM(RTRIM(ISNULL(EMAIL_REF_SEGR, ''))) <> ''
  AND (EMAIL_REF_SEGR NOT LIKE '%_@_%.__%' OR EMAIL_REF_SEGR LIKE '% %');

-- 7c. Sedi operative sospette: si perde solo la copia, l'ente riceve comunque
SELECT ID_ENTE_FORMATORE, RAGIONE_SOCIALE, EMAIL_SOP
FROM ENTI_FORMATORI
WHERE FLG_ATTIVO = 1
  AND LTRIM(RTRIM(ISNULL(EMAIL_SOP, ''))) <> ''
  AND (EMAIL_SOP NOT LIKE '%_@_%.__%' OR EMAIL_SOP LIKE '% %'
       OR EMAIL_SOP LIKE '%;%' OR EMAIL_SOP LIKE '%,%');

-- 7d. Utenti ammessi ma con indirizzo sospetto: finiranno fra gli "indirizzi non validi"
SELECT DISTINCT
    r.RUOLONORMALIZZATO AS ruolo,
    u.EMAIL,
    u.COGNOME,
    u.NOME
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE u.FLG_ATTIVO = 1
  AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
  AND LTRIM(RTRIM(r.RUOLONORMALIZZATO)) IN ('ENTE_VALIDATORE', 'CONSULTATORE', 'ENTE_FORMATORE')
  AND (u.EMAIL NOT LIKE '%_@_%.__%' OR u.EMAIL LIKE '% %'
       OR u.EMAIL LIKE '%;%' OR u.EMAIL LIKE '%,%')
ORDER BY r.RUOLONORMALIZZATO, u.COGNOME, u.NOME;


/* -----------------------------------------------------------------------------
   8. CONTROLLI SUI CRITERI DI ESCLUSIONE — quante persone restano fuori e perché
      Utile se i numeri della pagina sembrano più bassi del previsto.
   ----------------------------------------------------------------------------- */
SELECT
    LTRIM(RTRIM(r.RUOLONORMALIZZATO)) AS ruolo,
    COUNT(*)                                                                    AS totale_utenti,
    SUM(CASE WHEN u.FLG_ATTIVO = 0 THEN 1 ELSE 0 END)                           AS esclusi_non_attivi,
    SUM(CASE WHEN u.COD_STATO_ISCRIZIONE <> 9 THEN 1 ELSE 0 END)                AS esclusi_iscrizione_incompleta,
    SUM(CASE WHEN ISNULL(u.EMAIL, '') = '' THEN 1 ELSE 0 END)                   AS esclusi_senza_email,
    SUM(CASE WHEN u.FLG_ATTIVO = 1
              AND u.COD_STATO_ISCRIZIONE = 9
              AND ISNULL(u.EMAIL, '') <> '' THEN 1 ELSE 0 END)                  AS ammessi
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
GROUP BY LTRIM(RTRIM(r.RUOLONORMALIZZATO))
ORDER BY ruolo;


/* -----------------------------------------------------------------------------
   9. ENTI VALIDATORI — ruolo oppure appartenenza all'ente?

   Il programma seleziona i validatori SOLO per ruolo (ASP_NET_ROLES), senza
   guardare RAC_USER_ENTI_VALIDATORI né lo stato dell'ente di appartenenza.
   Per gli enti formatori invece l'ente disattivato viene escluso.

   ATTENZIONE allo schema: in RAC_USER_ENTI_VALIDATORI la colonna con l'id
   dell'ente si chiama ID_ENTI_FORMATORI (nome fuorviante, ma è quello reale).

   Queste query servono a capire se la differenza esiste sui dati veri.
   ----------------------------------------------------------------------------- */

-- 9a. Confronto fra le due popolazioni
SELECT
    (SELECT COUNT(DISTINCT u.Id)
     FROM ASP_NET_USERS u
     JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
     JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
     WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
       AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
       AND ISNULL(u.EMAIL, '') <> '')                       AS destinatari_oggi_per_ruolo,
    (SELECT COUNT(DISTINCT u.Id)
     FROM ASP_NET_USERS u
     JOIN ASP_NET_USER_ROLES ur  ON ur.UserId = u.Id
     JOIN ASP_NET_ROLES r        ON r.Id = ur.RoleId
     JOIN RAC_USER_ENTI_VALIDATORI rac ON rac.ID_USER = u.Id
     JOIN ENTI_VALIDATORI ev     ON ev.ID_ENTE_VALIDATORE = rac.ID_ENTI_FORMATORI
     WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
       AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
       AND ISNULL(u.EMAIL, '') <> ''
       AND rac.Attivo = 1 AND ev.FLG_ATTIVO = 1)            AS destinatari_se_filtrassimo_per_ente;

-- 9b. Chi riceve oggi pur appartenendo a un ente validatore DISATTIVATO
SELECT u.EMAIL, u.COGNOME, u.NOME, ev.RAGIONE_SOCIALE AS ente_validatore, ev.FLG_ATTIVO AS ente_attivo
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur  ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r        ON r.Id = ur.RoleId
JOIN RAC_USER_ENTI_VALIDATORI rac ON rac.ID_USER = u.Id
JOIN ENTI_VALIDATORI ev     ON ev.ID_ENTE_VALIDATORE = rac.ID_ENTI_FORMATORI
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
  AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
  AND (ev.FLG_ATTIVO = 0 OR rac.Attivo = 0)
ORDER BY ev.RAGIONE_SOCIALE, u.COGNOME;

-- 9c. Chi riceve oggi pur non essendo legato ad alcun ente validatore
SELECT u.EMAIL, u.COGNOME, u.NOME
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
  AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
  AND NOT EXISTS (SELECT 1 FROM RAC_USER_ENTI_VALIDATORI rac WHERE rac.ID_USER = u.Id)
ORDER BY u.COGNOME, u.NOME;

-- 9d. REFERENTI legati a enti validatori: oggi ESCLUSI per scelta esplicita.
--     Da rileggere se il gruppo doveva significare "tutti gli utenti dell'ente validatore".
SELECT u.EMAIL, u.COGNOME, u.NOME, ev.RAGIONE_SOCIALE AS ente_validatore, ev.FLG_ATTIVO AS ente_attivo
FROM ASP_NET_USERS u
JOIN ASP_NET_USER_ROLES ur  ON ur.UserId = u.Id
JOIN ASP_NET_ROLES r        ON r.Id = ur.RoleId
JOIN RAC_USER_ENTI_VALIDATORI rac ON rac.ID_USER = u.Id
JOIN ENTI_VALIDATORI ev     ON ev.ID_ENTE_VALIDATORE = rac.ID_ENTI_FORMATORI
WHERE LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'REFERENTE'
  AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
  AND ISNULL(u.EMAIL, '') <> ''
ORDER BY ev.RAGIONE_SOCIALE, u.COGNOME;

-- 9e. Enti validatori attivi SENZA alcun utente che riceverà la comunicazione
SELECT ev.ID_ENTE_VALIDATORE, ev.RAGIONE_SOCIALE
FROM ENTI_VALIDATORI ev
WHERE ev.FLG_ATTIVO = 1
  AND NOT EXISTS (
        SELECT 1
        FROM RAC_USER_ENTI_VALIDATORI rac
        JOIN ASP_NET_USERS u       ON u.Id = rac.ID_USER
        JOIN ASP_NET_USER_ROLES ur ON ur.UserId = u.Id
        JOIN ASP_NET_ROLES r       ON r.Id = ur.RoleId
        WHERE rac.ID_ENTI_FORMATORI = ev.ID_ENTE_VALIDATORE
          AND rac.Attivo = 1
          AND LTRIM(RTRIM(r.RUOLONORMALIZZATO)) = 'ENTE_VALIDATORE'
          AND u.FLG_ATTIVO = 1 AND u.COD_STATO_ISCRIZIONE = 9
          AND ISNULL(u.EMAIL, '') <> '')
ORDER BY ev.RAGIONE_SOCIALE;
