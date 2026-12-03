# PINFOA – Piattaforma Nazionale di Formazione degli operatori, trasportatori e professionisti degli animali

Applicazione web per la gestione della formazione in ambito sanità e benessere animale: registrazione degli enti formatori, definizione dei programmi formativi (eventi) e delle edizioni, validazione da parte degli enti validatori, registro dei soggetti formati e consultazione pubblica degli eventi.

Questo documento contiene quanto serve per compilare, configurare e avviare il progetto in un nuovo ambiente (riuso).

## Avvio rapido

Requisiti: Docker con Docker Compose v2.

```bash
git clone <url-repository> pinfoa
cd pinfoa
cp .env.example .env        # modificare password e chiavi
docker compose up -d --build
```

Al primo avvio (2–3 minuti) l'applicazione crea lo schema del database, carica i dati di base (ruoli, dizionari, comuni, norme) e crea l'amministratore indicato nel file `.env`.

| Servizio | Indirizzo |
|---|---|
| Applicazione | http://localhost:8080 |
| Login con email e password | http://localhost:8080/Identity/Account/Login (credenziali `ADMIN_EMAIL` / `ADMIN_PASSWORD` del file `.env`) |
| Email inviate dall'applicazione (Mailpit) | http://localhost:8025 |
| Stato dell'applicazione | http://localhost:8080/health |
| SQL Server | `localhost,1433`, utente `sa`, password `MSSQL_SA_PASSWORD` |

Per fermare: `docker compose down` (aggiungere `-v` per cancellare anche database e allegati).

Su Mac con processore Apple l'immagine di SQL Server gira in emulazione: serve Docker Desktop con Rosetta attivo.

Questo ambiente è pensato per prova e sviluppo. Per l'esercizio vedere §10.3 e §14.

## Licenza

Il codice è distribuito con licenza [GNU GPL v3.0 o successiva](LICENSE). I metadati per il catalogo del riuso sono in [`publiccode.yml`](publiccode.yml).

Loghi e immagini in `Ivf.Pinfoa.Web/wwwroot/img` non sono coperti dalla licenza del codice: alcuni sono marchi istituzionali, altri provengono da banche immagini: chi riusa il progetto deve verificarne i diritti o sostituirli.

## Il progetto

Sintesi delle informazioni pubblicate da IZSLER (pagine consultate a novembre 2026: [Introduzione](https://www.izsler.it/pinfoa/), [Il progetto](https://www.izsler.it/pinfoa/il-progetto/), [Modalità di accesso](https://www.izsler.it/pinfoa/modalita-di-accesso-al-portale/), [Domande frequenti](https://www.izsler.it/pinfoa/domande-frequenti/)). Per il testo vigente fanno fede le pagine originali e la normativa.

**Cos'è.** PINFOA (Piattaforma Nazionale Formazione Operatori, Trasportatori, Professionisti degli animali) è la piattaforma informativa nazionale prevista dal DM 6 settembre 2023. Serve a trasmettere, raccogliere, validare e pubblicare i programmi formativi. Comprende:

- identificazione e accreditamento dei soggetti formatori;
- inserimento e validazione dei programmi;
- ricerca dei programmi autorizzati;
- verifica delle competenze acquisite.

**Chi la promuove.**

- Il Ministero della salute ha emanato il decreto.
- La piattaforma è attivata da IZSLER (Istituto Zooprofilattico Sperimentale della Lombardia e dell'Emilia Romagna "Bruno Ubertini"), nell'ambito del Portale formazione del Centro di referenza nazionale per la Formazione in Sanità Pubblica Veterinaria (CRNFSPV).
- Lo sviluppo software è di Invisiblefarm Srl.

**Riferimenti normativi citati dal sito** (da verificare sul testo vigente):

| Riferimento | Note |
|---|---|
| Regolamento (UE) 2016/429, art. 11 | Conoscenze in materia di sanità animale |
| D.Lgs. 5 agosto 2022, n. 134, art. 24, comma 1 | |
| D.Lgs. 5 agosto 2022, n. 136, art. 10, comma 2 | Il sito riporta "2023". Gli altri decreti attuativi della L. 53/2021 sono del 2022, quindi è probabilmente un refuso: verificare |
| DM 6 settembre 2023 | G.U. Serie Generale n. 243 del 17 ottobre 2023 – [testo](https://www.trovanorme.salute.gov.it/norme/dettaglioAtto?id=96714) |
| DM 23 dicembre 2025 | Modifica del DM 6 settembre 2023 (G.U. 30 gennaio 2026, cod. redazionale 26A00357) |

**Ruoli previsti dal sito, con il corrispondente ruolo applicativo:**

| Ruolo descritto sul sito | Ruolo applicativo |
|---|---|
| Enti formatori (categorie dell'art. 4, c. 1 del DM; le ASL sono incluse alla lett. e) | `ENTE_FORMATORE` |
| Enti validatori (Regioni/Province autonome) | `ENTE_VALIDATORE` |
| Referenti ASL/Regione/PA e Ministero della salute | `REFERENTE` |
| Gestori della piattaforma | `OPERATORE_IZSLER`, `AMMINISTRATORE` |
| Soggetti autenticati che consultano gli elenchi dei formati | `CONSULTATORE` |
| Operatori, trasportatori e professionisti degli animali | Destinatari della formazione, registrati come soggetti formati |

**Flusso in sintesi.**

1. L'ente formatore si registra e inserisce il programma formativo.
2. La Regione competente (ente validatore) lo valida.
3. Il programma validato è pubblicato nel catalogo, consultabile senza autenticazione.
4. L'ente formatore registra i soggetti formati.
5. Gli elenchi dei formati sono consultabili solo dagli utenti autenticati.

Secondo le FAQ, i corsi organizzati senza il percorso autorizzativo del DM non sono validi e non è prevista la validazione retroattiva.

**Accesso.** Le aree riservate sono accessibili con SPID (nel codice è previsto anche CIE tramite FastID). Il catalogo corsi è pubblico.

**Documentazione e contatti.**

- [Manuale tecnico di funzionamento della piattaforma](https://www.izsler.it/pinfoa/home-page/manuale-tecnico-di-funzionamento-della-piattaforma-informativa-nazionale-per-la-formazione-degli-operatori-i-trasportatori-ed-i-professionisti-degli-animali-di-cui-al-dm-6-settembre-2023/)
- Contatto funzionale indicato sul sito: `crf.formazione@izsler.it`
- Nell'applicazione sono riportati anche `formazione@izsler.it` (footer) e `assistenza_si@izsler.it` (note legali): da allineare

---

## Indice

1. [Architettura e stack](#1-architettura-e-stack)
2. [Struttura della repository](#2-struttura-della-repository)
3. [Prerequisiti](#3-prerequisiti)
4. [Configurazione applicativa](#4-configurazione-applicativa)
5. [Database](#5-database)
6. [Dati iniziali](#6-dati-iniziali)
7. [Tabella DZ_CLASSIFICATION](#7-tabella-dz_classification)
8. [Tabella DZ_ENDPOINT](#8-tabella-dz_endpoint)
9. [Avvio in locale (senza Docker)](#9-avvio-in-locale-senza-docker)
10. [Avvio con Docker / Docker Compose e messa in produzione](#10-avvio-con-docker--docker-compose-e-messa-in-produzione)
11. [Batch schedulati](#11-batch-schedulati)
12. [API esterne](#12-api-esterne)
13. [Test](#13-test)
14. [Checklist di primo avvio](#14-checklist-di-primo-avvio)
15. [Sicurezza e note per il riuso](#15-sicurezza-e-note-per-il-riuso)

---

## 1. Architettura e stack

| Componente | Tecnologia |
|---|---|
| Runtime | .NET 10 (`net10.0`) |
| Front-end | Blazor Server + Razor Pages, componenti Radzen Blazor |
| Autenticazione | ASP.NET Core Identity (cookie) + SPID/CIE tramite servizi esterni (FastID / `spid.izsler.it`) |
| API esterne | Controller REST con JWT (`/Api/*`) |
| ORM / DB | Entity Framework Core 10 su **Microsoft SQL Server** |
| Email | MailKit (SMTP), configurazione su DB |
| Log | Serilog (console + file giornaliero, ultimi 3 file) |
| Container | Dockerfile Linux (`Ivf.Pinfoa.Web/Dockerfile`) e Windows (`Ivf.Pinfoa.Web/Dockerfile_win`) |

All'avvio l'applicazione **applica automaticamente le migrazioni EF Core** (`Database.Migrate()` in `Program.cs`): lo schema del database viene creato/aggiornato senza interventi manuali. I **dati** di base (ruoli, dizionari, comuni, primo amministratore) sono caricati dal seed se `Seed:Enabled = true` (vedi §6).

## 2. Struttura della repository

```
Pinfoa.sln
├── Ivf.Pinfoa.Data/          # Modello dati EF Core, DbContext, migrazioni
│   ├── Models/               # Entità + PinfoaDbContext (mapping tabelle/colonne)
│   ├── Models/Migrations/    # Migrazioni iniziali (Identity, prime tabelle)
│   ├── Migrations/           # Migrazioni successive
│   └── Utility/              # Costanti lato dati
├── Ivf.Pinfoa.Web/           # Applicazione web Blazor Server
│   ├── Pages/                # Pagine Blazor/Razor
│   ├── ViewModels/           # Logica applicativa delle pagine
│   ├── Controllers/          # API REST, batch, upload, callback SPID
│   ├── Client/               # Client FastID (SPID/CIE)
│   ├── Certificates/         # Chiave RSA usata per decifrare i dati SPID
│   ├── Script/               # Script PowerShell dei batch + SQL di esempio
│   ├── Seed/                 # Dati iniziali (ruoli, dizionari, comuni, norme) caricati all'avvio
│   ├── appsettings.json      # Configurazione base, senza segreti
│   ├── appsettings.Development.json  # Sviluppo locale con il DB del docker-compose
│   ├── Dockerfile            # Immagine Linux
│   └── Dockerfile_win        # Immagine Windows (nanoserver)
├── Ivf.Pinfoa.Test/          # Test unitari
├── docker-compose.yml        # Ambiente completo: SQL Server + Mailpit + applicazione
├── docker-compose.windows.yml # Solo applicazione, container Windows
├── .env.example              # Parametri del docker-compose (copiare in .env)
├── publiccode.yml            # Metadati per il catalogo del riuso
├── LICENSE                   # GPL-3.0
└── docs/                     # Specifiche, piani e query di supporto
```

## 3. Prerequisiti

- **.NET SDK 10** (per sviluppo locale)
- **SQL Server** 2019 o successivo (anche in container `mcr.microsoft.com/mssql/server`)
- **Docker** (opzionale, per l'esecuzione containerizzata)
- Strumento EF Core CLI (opzionale, solo per generare nuove migrazioni): `dotnet tool install --global dotnet-ef`
- Un server **SMTP** per l'invio delle email
- Per il login SPID/CIE: convenzione con il fornitore del servizio di autenticazione (vedi §8)

## 4. Configurazione applicativa

### 4.1 File `appsettings`

L'applicazione legge, in ordine (ogni livello sovrascrive il precedente):

1. `appsettings.json` (valori base, **nessun segreto**);
2. `appsettings.{ASPNETCORE_ENVIRONMENT}.json`, se presente;
3. variabili d'ambiente, con `__` come separatore (es. `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Seed__AdminEmail`);
4. argomenti da riga di comando.

Nel repository c'è solo `appsettings.Development.json`, che punta al SQL Server del `docker-compose.yml` e contiene valori validi **solo in locale**. I file degli altri ambienti (`appsettings.PRO.json`, ecc.) sono esclusi da Git e dall'immagine Docker: in esercizio i parametri vanno passati come variabili d'ambiente o secret dell'orchestratore.

| Chiave (variabile d'ambiente) | Obbligatoria | Significato |
|---|---|---|
| `ConnectionStrings:DefaultConnection` (`ConnectionStrings__DefaultConnection`) | Sì | Connessione SQL Server. L'utente deve poter eseguire DDL (le migrazioni girano all'avvio). |
| `Jwt:Key` (`Jwt__Key`) | Sì | Chiave di firma dei token JWT delle API esterne, almeno 32 caratteri. Senza chiave l'applicazione non parte. |
| `SpidContext:Url` / `Service` / `ServiceConsultatori` | Solo per il login SPID "storico" | URL e nomi servizio del gateway SPID, distinti per enti e consultatori. |
| `OnlySpid` | No (default `S`) | `S` = ammesso solo SPID/CIE. `N` = abilitato anche il login con email e password (sviluppo, prova). Vedi le avvertenze in §15. |
| `Maintenance` | No | `S` = la home mostra la pagina di manutenzione. |
| `EmailPickupDirectory` | No | Se valorizzata, **le email non vengono inviate** ma salvate come file `.eml` in questa cartella. Vuota = invio reale. |
| `Seed:*` | No | Caricamento dei dati iniziali, vedi §6. |
| `RateLimit:LoginPerMinuto` | No (default 20) | Tentativi di login con password (`/Identity/Account/Login` e `/Api/Login`) ammessi al minuto per indirizzo IP. Oltre il limite la risposta è `429`. Dopo 5 password errate l'account è bloccato per 15 minuti. |
| `SignalR:MaximumReceiveMessageSize` | No (default 10 MB) | Dimensione massima dei messaggi dal browser al circuito Blazor (ricerche salvate nel browser). |
| `DataProtection:KeysPath` (`DataProtection__KeysPath`) | Consigliata in container | Cartella persistente delle chiavi che proteggono cookie di login e token antiforgery. Senza, a ogni riavvio gli utenti vengono disconnessi; con più istanze la cartella va condivisa. Nel `docker-compose.yml` è il volume `dataprotection`. |
### 4.2 Variabili d'ambiente

| Variabile | Default | Significato |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | – | Seleziona il file `appsettings.{ENV}.json`. Con `Development` abilita la pagina di errore dettagliata. |
| `ASPNETCORE_HTTP_PORTS` | `8080` nel container | Porta HTTP in ascolto. |
| `LOG_PATH` | cartella corrente | Cartella dei file di log Serilog (`log-pinfoa_AAAAMMGG.txt`). Nel container: `/app/Log`. |
| `Jwt__Key` | – | Chiave JWT (obbligatoria, vedi §4.1). |
| `ASPNETCORE_FORWARDEDHEADERS_ENABLED` | – | `true` dietro un reverse proxy che invia `X-Forwarded-For`/`X-Forwarded-Proto`: l'app riconosce lo schema HTTPS originale (redirect, cookie `Secure`, URL di ritorno SPID). |
| `OldLogin` | – | `TRUE` = usa le pagine di login SPID storiche (`spid.izsler.it`); altrimenti le pagine `/LoginSpid*` reindirizzano al nuovo flusso FastID (`/LoginEnti`, `/LoginConsultatori`). |
| `MAINTENANCE` | – | `S` = le pagine di login reindirizzano a `/manutenzione`. (Distinta dalla chiave `Maintenance` in appsettings, usata dalla home.) |
| `urlFastId` | – | Letta da `FastIdHelper.getUrlFastId()`; gli URL effettivi FastID sono comunque presi da `DZ_ENDPOINT` (§8). |

### 4.3 Certificato SPID

`Ivf.Pinfoa.Web/Certificates/public.pem` contiene la chiave RSA con cui vengono decifrati i dati utente restituiti dal gateway SPID storico (`/spid/spidcallback`, `/spid/spidconscallback`). In caso di riuso con un gateway diverso la chiave va sostituita con quella concordata con il fornitore.

### 4.4 Cartelle dati

| Cartella (nel container) | Contenuto | Da persistere |
|---|---|---|
| `/app/Allegati` | Allegati caricati (CV docenti, documenti eventi, CSV soggetti formati) | **Sì** |
| `/app/Log` | Log applicativi (se `LOG_PATH=/app/Log`) | Consigliato |
| `/app/EmailNonInviate` | Email salvate in modalità di prova | Solo in test |

## 5. Database

### 5.1 Creazione schema

1. Creare un database vuoto su SQL Server (es. `PinfoaDB`) e un utente con permessi `db_owner` (o almeno DDL + lettura/scrittura).
2. Avviare l'applicazione: le migrazioni in `Ivf.Pinfoa.Data` vengono applicate in automatico e creano tabelle, viste (`V_RICERCA_UTENTI`, `V_SOGGETTI_FORMATI`, `V_CFG_PF_GRUPPI_ANIMALI`, …) e le tabelle `*_STORICO` con i trigger che registrano le modifiche (migrazione `StoricoTrigger`).

Lo schema ottenuto da un database vuoto è stato confrontato con quello dell'ambiente di sviluppo (tabelle, colonne, chiavi esterne, indici, viste, trigger) il 24/11/2026: coincide, salvo la colonna `PROGRAMMI_FORMATIVI.COD_TIPO_CORSO` presente in sviluppo ma introdotta da un ramo di sviluppo non incluso in questa versione.

In alternativa, da riga di comando:

```bash
dotnet ef database update \
  --project Ivf.Pinfoa.Data \
  --startup-project Ivf.Pinfoa.Web
```

Per generare uno script SQL da far eseguire a un DBA:

```bash
dotnet ef migrations script --idempotent \
  --project Ivf.Pinfoa.Data \
  --startup-project Ivf.Pinfoa.Web \
  -o pinfoa-schema.sql
```

### 5.2 Tabelle principali

| Tabella | Contenuto |
|---|---|
| `ASP_NET_USERS`, `ASP_NET_ROLES`, `ASP_NET_USER_ROLES`, … | Identity (utenti, ruoli) con nomi tabella personalizzati |
| `ENTI_FORMATORI`, `RAC_USER_ENTI_FORMATORI` | Enti formatori e loro utenti/delegati |
| `ENTI_VALIDATORI`, `RAC_USER_ENTI_VALIDATORI` | Enti validatori (competenza per area/regione) |
| `PROGRAMMI_FORMATIVI`, `PF_*`, `PROGRAMMI_FORMATIVI_STORICO` | Eventi formativi, docenti, gruppi animali, aree di pertinenza, storico stati |
| `EDIZIONI`, `EDIZIONI_*` | Edizioni degli eventi |
| `SOGGETTI_FORMATI` | Registro dei soggetti formati |
| `NORME_RIFERIMENTO` | Norme di riferimento dei percorsi formativi |
| `COMUNI_PROVINCE` | Anagrafica comuni/province/nazioni |
| `ALLEGATI` | Metadati dei file caricati |
| `DZ_CLASSIFICATION` | Dizionari e parametri applicativi (§7) |
| `DZ_ENDPOINT` | Endpoint e credenziali di servizi esterni (§8) |
| `SWITCH_INVIO_EMAIL_DA_VALIDARE` | Appoggio per il batch di riepilogo email |

## 6. Dati iniziali

Le migrazioni creano lo schema. I dati di base sono caricati all'avvio dal `DatabaseSeeder` (`Utility/DatabaseSeeder.cs`) se `Seed:Enabled = true` (attivo nel `docker-compose.yml` e in `appsettings.Development.json`). Ogni passo è idempotente: se il dato esiste già non viene modificato, quindi l'opzione può restare attiva.

| Passo | Origine | Condizione |
|---|---|---|
| Ruoli (`ASP_NET_ROLES`) | `Seed/01_ruoli.sql` | tabella vuota |
| Norme di riferimento (`NORME_RIFERIMENTO`) | `Seed/02_norme_riferimento.sql` | tabella vuota |
| Dizionari, parametri e template email (`DZ_CLASSIFICATION`) | `Seed/03_dizionari.sql` | lista `CODSTPRFOR` assente |
| Comuni, province e nazioni (`COMUNI_PROVINCE`, 8.126 righe) | `Seed/04_comuni_province.sql` | tabella vuota |
| Server SMTP (`DZ_ENDPOINT` riga `SMTP`) | `Seed:Smtp:Host`, `Port`, `Username`, `Password`, `FromName`, `FromAddress` | riga `SMTP` assente e `Host` valorizzato |
| Chiave dei batch (`DZ_CLASSIFICATION` riga `APIKEYBATC`) | `Seed:BatchApiKey` | riga assente e chiave valorizzata |
| Primo amministratore | `Seed:AdminEmail`, `Seed:AdminPassword` (facoltativi `AdminNome`, `AdminCognome`, `AdminCodiceFiscale`) | nessun utente con ruolo `AMMINISTRATORE` |

Gli script SQL sono stati estratti dall'ambiente di sviluppo il 24/11/2026. Da `DZ_CLASSIFICATION` sono state **escluse**: `APIKEY` e `APIKEYBATC` (credenziali), `MAILREGOLD` (template non più usato), `AVVISOUSER`, `EMAIL_SPOT` e `BLOCKINVIO` (comunicazioni legate a un periodo preciso), `LOGEXP_MIN` e `MAILREG` (già inserite dalle migrazioni). Non sono caricati gli endpoint FastID (SPID/CIE), che dipendono dalla convenzione di ogni ente (§8).

Testi, template email e dizionari riflettono la configurazione IZSLER: chi riusa la piattaforma deve rivederli (riferimenti, indirizzi email, URL `https://pinfoa.izsler.it` nei template).

La password dell'amministratore deve avere almeno 6 caratteri con maiuscola, minuscola, numero e simbolo (regole predefinite di ASP.NET Core Identity). L'amministratore accede da `/Identity/Account/Login`, quindi serve `OnlySpid=N`; in esercizio, dopo aver configurato SPID/CIE, si può riportare `OnlySpid=S`.

### 6.1 Ruoli (`ASP_NET_ROLES`)

Nomi ruolo attesi dal codice (`Utility/RoleUtils.cs`), con il codice numerico usato in `DZ_CLASSIFICATION.VLR0` per gli avvisi:

| Nome ruolo | Codice | Descrizione |
|---|---|---|
| `AMMINISTRATORE` | 1 | Amministratore di piattaforma |
| `OPERATORE_IZSLER` | 2 | Operatore del gestore della piattaforma |
| `ENTE_VALIDATORE` | 3 | Ente validatore (es. Regione / ATS) |
| `REFERENTE` | 4 | Referente (Ministero) |
| `ENTE_FORMATORE` | 5 | Ente formatore |
| `CONSULTATORE` | 6 | Consultatore (verifica attestati) |

Il codice cerca i ruoli per **nome** (`RUOLONORMALIZZATO`). In fase di registrazione la tendina "tipologia utente" mostra i ruoli con `IsSelezionabile = 1` (oggi solo `ENTE_FORMATORE`) e salva l'`Id` del ruolo scelto. Gli Id dello script di seed sono gli stessi degli ambienti esistenti.

## 7. Tabella DZ_CLASSIFICATION

Tabella generica di dizionario: ogni "lista" o parametro è identificato da `CODICE`, ogni riga è un valore.

### 7.1 Colonne

| Colonna | Tipo | Note |
|---|---|---|
| `ID_CLASSIFICATION` | int identity | PK |
| `CODICE` | varchar(10) | Identifica la lista/parametro (vedi tabelle sotto) |
| `VLR0` | int, null | Valore numerico (id, durate, flag, codice ruolo…) |
| `VLR1` | varchar(**10**), null | Codice dell'elemento. Attenzione al limite di 10 caratteri |
| `VLR2` | nvarchar(255), null | Descrizione / oggetto email / titolo |
| `VLR3` | nvarchar(max), null | Testo lungo, HTML, chiavi, riferimenti |
| `ORDINE` | int, null | Ordinamento nelle tendine |
| `NOTE` | | Note libere |
| `FLG_ATTIVO` | bit | Solo le righe con `1` vengono lette |
| `DT_INSERIMENTO` | datetime | Default `GETDATE()` |
| `DT_ULT_AGGIORNAMENTO` | datetime, null | |

**Regola generale per le liste (tendine):** `VLR1` = codice, `VLR2` = descrizione mostrata, `ORDINE` = ordinamento, `FLG_ATTIVO = 1`.

Esempio:

```sql
INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, VLR1, VLR2, VLR3, ORDINE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('TITOLOSTUD', NULL, 'LAUREA', 'Laurea', NULL, 1, 1, GETDATE());
```

### 7.2 Liste (enum `DzType`)

| CODICE | Contenuto | Uso specifico delle colonne |
|---|---|---|
| `TPRECTELE` | Tipo recapito telefonico | standard |
| `CDTIPENFOR` | Tipologia ente formatore | **`VLR1` = `ASP_NET_ROLES.Id`** del ruolo da assegnare |
| `CDRUOLOSOG` | Ruolo del soggetto nell'ente (legale rappresentante, delegato, …) | standard |
| `RUODESTFOR` | Destinatari della formazione (ruolo del formato) | `VLR3` = `NORME_RIFERIMENTO.ID_NORMA_RIFERIMENTO` (filtra i destinatari per norma); `VLR0` = anni di validità della formazione (default 3) |
| `MET_DIDATT` | Metodologia didattica (inserimento evento) | standard; il codice `INPRESENZA` ha logica dedicata |
| `MET_DIDAT2` | Metodologia didattica (ricerca/export) | standard |
| `REGIONI_2` | Aree di competenza / regioni | standard; il codice prevede **21** aree (`TOTALE_AREE_COMPETENZA`); tutte selezionate = "Nazionale" |
| `TP_VER_FIN` | Tipologia verifica finale | standard |
| `CODSTPRFOR` | Stati di evento/edizione | **`VLR0` = id stato numerico**, `VLR1` = stesso id come testo, `VLR2` = descrizione. Stati usati dal codice: 1 In definizione, 2 Da validare, 8 Validato (automatico)/archiviato, 9 Validato, 11, 12, 14 In ratifica, 22 Cancellazione d'ufficio. Le descrizioni vanno riprese dall'ambiente esistente |
| `GRPANIMALE` | Gruppi animali | `VLR0 = 1` = visibile nella ricerca pubblica eventi |
| `RACRUDGRPA` | Relazione destinatario ↔ gruppo animali | usata dalla vista `V_CFG_PF_GRUPPI_ANIMALI` (join su `VLR1`/`VLR3`) |
| `TITOLOSTUD` | Titoli di studio docenti | standard |
| `RUOPROGFOR` | Ruolo nel programma formativo | attesi almeno `RESP_COORD` (Responsabile e coordinatore) e `DOCENTE` |
| `CDTPALLEGA` | Tipi allegato | atteso almeno `ALTRO_ALL` |
| `FORMATO_OK` | Estensioni file ammesse in upload | `VLR1` = estensione **maiuscola senza punto** (es. `PDF`, `P7M`) |
| `MAXDIMALL` | Dimensione massima allegato | `VLR1` = byte (es. `10485760` = 10 MB); viene letta la prima riga |
| `CDSTATOISC`, `CDTPLOGIN`, `CODNAZION` | Stato iscrizione, tipo login, nazioni | presenti nell'enum; tenerle allineate all'ambiente di origine |

### 7.3 Parametri applicativi

| CODICE | Colonne | Significato |
|---|---|---|
| `LOGEXP_MIN` | `VLR0` = minuti | Durata della sessione di login (default 5 se assente; la migrazione inserisce 30) |
| `SMTPSSL` | `VLR0` = valore enum MailKit `SecureSocketOptions` | `0` None, `1` Auto, `2` SslOnConnect, `3` StartTls, `4` StartTlsWhenAvailable. **Obbligatorio** per l'invio email |
| `BLOCKINVIO` | `VLR1` = data inizio, `VLR2` = data fine, `VLR3` = messaggio | Blocca l'invio di eventi nel periodo indicato (date in formato leggibile da `DateTime.Parse`, es. `2026-12-20`) |
| `APIKEY` | `VLR0` = id ente formatore, `VLR1` = username, `VLR2` = password, `VLR3` = API key | Credenziali per le piattaforme esterne che usano `/Api/*`. Se un ente ha una riga `APIKEY`, nell'interfaccia non può creare eventi (li gestisce la piattaforma esterna) |
| `APIKEYBATC` | `VLR3` = chiave | API key richiesta (header `ApiKey`) dai batch `/batch/*` e da `/Api/ForzaAutoValidazione`. **Obbligatoria** se si usano i batch |
| `RANGEGARCH` | `VLR0` = giorni | Anzianità oltre la quale il batch archivia le pratiche (default 180) |
| `IDPRFORDVL` | `VLR0` = id programma formativo | Elenco di eventi da forzare in auto-validazione (`/Api/ForzaAutoValidazione`) |
| `DESTINVEMA` | `VLR3` = indirizzo email | Destinatari dell'invio email una tantum (`/batch/InvioEmailUnaTantum`) |
| `INFO_RIDUZ` | `VLR1` = codice destinatario (`RUODESTFOR`), `VLR0` = 0/20/30, `VLR2` = testo durata corso, `VLR3` = testo riduzione orario | Info su riduzione oraria mostrate nello step 2 dell'evento |
| `INFOTOLTIP` | `VLR1` = chiave tooltip, `VLR3` = testo | Tooltip dei form. Chiavi usate: `S1RUOLOMAN`, `S1TIPOPROD`, `S2GRPANIMA`, `S4DTINI30G` |
| `AVVISOUSER` | `VLR0` = codice ruolo (null = tutti), `VLR2` = titolo, `VLR3` = testo HTML, `ORDINE` | Popup di avviso al login. Script di esempio: `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql` |

### 7.4 Template email

Per ogni template: `VLR2` = oggetto, `VLR3` = corpo HTML. I segnaposto `{NOME}` vengono sostituiti a runtime.

| CODICE | Quando viene inviata | Segnaposto disponibili |
|---|---|---|
| `MAILREG` | Completamento iscrizione ente (inserita dalla migrazione) | proprietà dell'utente in maiuscolo, es. `{NOME}`, `{COGNOME}`, `{EMAIL}` |
| `MAIL_ST_08` | Validazione automatica (batch) | `{TITOLO}` |
| `MAIL_ST_09` | Cambio stato evento → 9 | `{TITOLO}`, `{NOTE}`, `{MAIL}` |
| `MAIL_ST_11` | Cambio stato evento → 11 | `{TITOLO}`, `{NOTE}`, `{MAIL}` |
| `MAIL_ST_12` | Cambio stato evento → 12 | `{TITOLO}`, `{NOTE}`, `{MAIL}` |
| `RECAP_VALI` | Riepilogo eventi da validare (batch `Recap`) | `{TITOLO}`, `{TABELLA}` |
| `EMAILRATIF` | Evento in ratifica, agli enti validatori competenti | `{enteFormatore}`, `{nomeEventoFormativo}`, `{idEventoFormativo}`, `{dataInizio}` |
| `EMAIL_SPOT` | Invio una tantum ai destinatari `DESTINVEMA` | – |

## 8. Tabella DZ_ENDPOINT

| Colonna | Tipo |
|---|---|
| `ID_ENDPOINT` | int identity |
| `COD_ENDPOINT` | varchar(10) |
| `ENDPOINT` | varchar(100) |
| `TNS` | varchar(100) |
| `USERNAME` | varchar(100) |
| `PASSWORD` | varchar(100) |
| `KEY` | varchar(255) |
| `NOTE` | varchar(255) |
| `FLG_ATTIVO`, `DT_INSERIMENTO`, `DT_ULT_AGGIORNAMENTO` | standard |

| COD_ENDPOINT | ENDPOINT | TNS | USERNAME | PASSWORD | KEY | NOTE |
|---|---|---|---|---|---|---|
| `SMTP` | host SMTP | porta (es. `587`) | utente SMTP | password SMTP | – | JSON mittente: `{"Name":"PINFOA","Address":"noreply@dominio.it"}` |
| `FASTIDTOKE` | URL servizio token FastID (enti) | – | `applicationId` | `serviceName` | API key (Bearer) | `attrSet;returnURL;returnURLError` separati da `;` |
| `FASTIDTOKC` | URL servizio token FastID (consultatori) | – | `applicationId` | `serviceName` | API key (Bearer) | `attrSet;returnURL;returnURLError` |
| `FASTIDPROF` | URL servizio `getProfile` FastID | – | – | – | API key (Bearer) | – |
| `FASTIDREDI` | URL pagina di login del provider (a cui si aggiunge `?SpidToken=`) | – | – | – | – | – |

Per SMTP sono necessarie **entrambe** le righe: `DZ_ENDPOINT.SMTP` e `DZ_CLASSIFICATION.SMTPSSL`; se una manca le email non partono e nel log compare `SMTP non configurato`.

Esempio:

```sql
INSERT INTO DZ_ENDPOINT (COD_ENDPOINT, ENDPOINT, TNS, USERNAME, PASSWORD, [KEY], NOTE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('SMTP', 'smtp.dominio.it', '587', 'utente', '<password>', NULL,
        '{"Name":"PINFOA","Address":"noreply@dominio.it"}', 1, GETDATE());

INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, ORDINE, NOTE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('SMTPSSL', 3, 1, 'StartTls', 1, GETDATE());
```

URL di ritorno da comunicare al fornitore SPID/CIE (adattare l'host):

- Flusso FastID: `https://<host>/LoginEntryPointEnti`, `https://<host>/LoginEntryPointConsultatori`, errore `https://<host>/LoginEntryPointError`
- Flusso storico: `https://<host>/spid/spidcallback`, `https://<host>/spid/spidconscallback`

> I percorsi corrispondono alle `@page` di `Pages/LoginEntryPoint*.razor`; `returnURL`/`returnURLError` in `DZ_ENDPOINT.NOTE` devono coincidere con quanto registrato presso il fornitore.

## 9. Avvio in locale per sviluppo

Database e server email dal `docker-compose.yml`, applicazione da IDE o riga di comando:

```bash
cp .env.example .env                 # MSSQL_SA_PASSWORD deve restare uguale a quella di appsettings.Development.json
docker compose up -d db mail
dotnet run --project Ivf.Pinfoa.Web --launch-profile https
```

`appsettings.Development.json` punta a `localhost,1433`, attiva il seed e crea l'amministratore `admin@pinfoa.local` / `Admin_Pinfoa_2026!`. Le email arrivano su Mailpit (http://localhost:8025).

L'app risponde su `https://localhost:7255` e `http://localhost:5046` (profili in `Properties/launchSettings.json`).

Con un SQL Server diverso, sovrascrivere la connection string senza modificare il file versionato, ad esempio con i *user secrets*:

```bash
dotnet user-secrets --project Ivf.Pinfoa.Web set "ConnectionStrings:DefaultConnection" "Server=...;Database=PinfoaDB;..."
```

## 10. Avvio con Docker / Docker Compose e messa in produzione

### 10.1 Immagine

- `Ivf.Pinfoa.Web/Dockerfile` → immagine **Linux** (`mcr.microsoft.com/dotnet/aspnet:10.0`), da usare in esercizio.
- `Ivf.Pinfoa.Web/Dockerfile_win` → immagine **Windows nanoserver** (richiede Docker in modalità Windows containers), usata da `docker-compose.windows.yml`.

Build manuale dalla root della repo:

```bash
docker build -f Ivf.Pinfoa.Web/Dockerfile -t pinfoa-web:local .
```

Il container espone la porta **8080** (HTTP). HTTPS va terminato su reverse proxy (nginx, Traefik, IIS ARR, …).

### 10.2 Docker Compose

`docker-compose.yml` avvia SQL Server 2022 (edizione Developer), Mailpit (server SMTP di test) e l'applicazione, che crea schema e dati al primo avvio. I parametri sono nel file `.env` (modello: `.env.example`). Vedi [Avvio rapido](#avvio-rapido).

Allegati e log sono in volumi Docker (`allegati`, `log`), il database nel volume `mssql-data`.

### 10.3 Messa in produzione

Il `docker-compose.yml` non è adatto all'esercizio così com'è. Indicazioni:

- **Database**: SQL Server con licenza adeguata (l'edizione Developer non è utilizzabile in produzione), utente dedicato con i soli permessi necessari al posto di `sa`, `Encrypt=true` con certificato valido, backup.
- **Segreti**: `ConnectionStrings__DefaultConnection`, `Jwt__Key`, `Seed__AdminPassword` da secret store o variabili protette, mai in file versionati.
- **SMTP reale**: `Seed__Smtp__*` al primo avvio, oppure riga `SMTP` in `DZ_ENDPOINT` (§8).
- **HTTPS**: reverse proxy con certificato davanti al container e `ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`.
- **SPID/CIE**: endpoint FastID in `DZ_ENDPOINT` (§8), poi `OnlySpid=S`.
- **Volumi**: `/app/Allegati` persistente e incluso nei backup; `/app/DataProtection` persistente (`DataProtection__KeysPath`).
- **Monitoraggio**: `GET /health` risponde `Healthy` quando l'applicazione è avviata.

### 10.4 Pubblicazione dell'immagine

Il repository non contiene script di pubblicazione: ogni ente usa il proprio registry e le proprie procedure. Esempio:

```bash
docker build -f Ivf.Pinfoa.Web/Dockerfile -t <registry>/pinfoa:2.6.3 .
docker push <registry>/pinfoa:2.6.3
```

## 11. Batch schedulati

I batch sono endpoint HTTP da richiamare con uno scheduler (Task Scheduler, cron, Kubernetes CronJob…). Script di esempio in `Ivf.Pinfoa.Web/Script/*.ps1`. Tutti, salvo il primo, richiedono l'header `ApiKey` uguale a `DZ_CLASSIFICATION[APIKEYBATC].VLR3`.

| Endpoint | Script | Funzione |
|---|---|---|
| `GET /batch/SbiancaIscrizioniIncomplete` | `01_SbiancaIscrizioniIncomplete.ps1` | Pulisce le iscrizioni rimaste incomplete (nessuna API key) |
| `GET /batch/Recap` | `02_InvioEmailNotifica.ps1` | Email di riepilogo agli enti validatori (`RECAP_VALI`) |
| `GET /batch/Validazione` | `03_ValidazioneAutomatica.ps1` | Validazione automatica degli eventi non validati entro 30 giorni (`MAIL_ST_08`) |
| `GET /batch/ArchiviazionePratiche` | `04_ArchiviazionePratiche.ps1` | Archiviazione pratiche più vecchie di `RANGEGARCH` giorni |
| `GET /batch/InvioEmailUnaTantum` | – | Invio `EMAIL_SPOT` ai destinatari `DESTINVEMA` |

Esempio:

```bash
curl -H "ApiKey: <valore APIKEYBATC>" http://localhost:8080/batch/Validazione
```

Gli script `.ps1` leggono la chiave da `PINFOA_BATCH_APIKEY` e l'indirizzo dell'applicazione da `PINFOA_BASE_URL` (default `http://localhost:5046`).

## 12. API esterne

Le piattaforme esterne degli enti formatori possono inviare dati via REST:

| Endpoint | Descrizione |
|---|---|
| `POST /Api/Login` | Login con body `{username, password}` + header `ApiKey`; credenziali verificate su `DZ_CLASSIFICATION[APIKEY]`; restituisce JWT |
| `POST /Api/AddUser/{idUser}` | Crea/aggiorna utente |
| `POST /Api/AddEventoFormativo/{id}` | Crea/aggiorna evento formativo |
| `DELETE /Api/DeleteEventoFormativo/{id}` | Elimina evento |
| `POST /Api/AddAllegato` | Carica allegato |
| `GET /Api/GetStatoEventoFormativo/{id}` | Stato di un evento |
| `POST /Api/GetStatiEventiFormativi` | Stato di più eventi |
| `POST /Api/AddSoggettoFormato/{id}/{azione}` | Gestione soggetti formati |
| `POST /Api/RatificaEventoFormativo/{id}` | Invio in ratifica |
| `GET /Api/ForzaAutoValidazione` | Auto-validazione forzata (header `ApiKey` = `APIKEYBATC`) |

I token JWT sono firmati con `Jwt:Key`, issuer/audience `Pinfoa`.

Per abilitare un ente: inserire una riga `APIKEY` con `VLR0` = `ENTI_FORMATORI.ID_ENTE_FORMATORE`, `VLR1` = username, `VLR2` = password, `VLR3` = API key generata (es. GUID).

## 13. Test

```bash
dotnet test Ivf.Pinfoa.Test
```

## 14. Checklist di primo avvio

- [ ] SQL Server raggiungibile, database e utente creati
- [ ] `ConnectionStrings__DefaultConnection` e `Jwt__Key` configurati
- [ ] Avvio applicazione → migrazioni applicate senza errori (controllare il log)
- [ ] Primo avvio con `Seed__Enabled=true`: nel log le righe `Seed;Eseguito …` e `Creato l'amministratore iniziale`
- [ ] Testi, template email e dizionari rivisti per il proprio ente (§6)
- [ ] `DZ_ENDPOINT`: `SMTP` + `DZ_CLASSIFICATION.SMTPSSL`; endpoint FastID se si usa SPID/CIE
- [ ] Prova invio email (Mailpit o `EmailPickupDirectory`), poi invio reale
- [ ] Batch schedulati con `APIKEYBATC` configurata
- [ ] Volume `Allegati` persistente e incluso nei backup
- [ ] Reverse proxy HTTPS davanti al container
- [ ] Pagine privacy, cookie e note legali adattate al nuovo titolare

## 15. Sicurezza e note per il riuso

- **Segreti.** Il repository non contiene credenziali: i valori di `appsettings.Development.json` e `.env.example` valgono solo per l'ambiente locale e vanno cambiati in qualunque installazione raggiungibile da altri.
- **Login con email e password (`OnlySpid=N`).** Gli utenti creati dal flusso SPID/CIE, dall'API `/Api/AddUser` e dall'aggiunta delegati ricevono una password casuale che non viene comunicata: accedono solo con SPID/CIE. Il login con password serve per l'amministratore iniziale e per ambienti di prova; in esercizio, configurato SPID/CIE, tenere `OnlySpid=S`. Sui database migrati da versioni precedenti alla 2.6.3 gli utenti già esistenti conservano la password derivata dal codice fiscale: se si abilita il login con password vanno reimpostate, tranne gli account tecnici delle API (`DZ_CLASSIFICATION.APIKEY`).
- **Dati personali e sanitari**: la piattaforma tratta dati anagrafici (codice fiscale, residenza, recapiti) di operatori e soggetti formati. Il riuso richiede le valutazioni previste dal GDPR (Reg. UE 2016/679) da parte del nuovo titolare: informativa (pagine `Privacy*`, `CookiePolicy`, `LegalNotices` da adattare), nomina responsabili, eventuale DPIA, politiche di conservazione dei log e degli allegati.
- **Personalizzazioni da rivedere**: loghi e immagini in `wwwroot/img`, testi delle pagine informative, dominio fittizio per utenti anonimizzati (`@pinfoa.izsler.it`, `@fitt.izsler.it` in `DatabaseUtils.cs`/`GeneralUtils.cs`), template email.
- **HTTPS**: il container ascolta solo HTTP; l'app abilita HSTS e redirect HTTPS fuori da `Development`, quindi va pubblicata dietro un proxy con certificato valido che inoltri gli header `X-Forwarded-*` (`ASPNETCORE_FORWARDEDHEADERS_ENABLED=true`).
