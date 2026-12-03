# Invio email massivo — Design

Data: 2026-09-15
Branch: `collaudo`

## Obiettivo

Dare ad Amministratori e Operatori IZSLER una pagina da cui inviare una
comunicazione email, scritta al momento, a un intero gruppo di destinatari:
Enti Formatori, Enti Validatori o Consultatori.

Il mittente è sempre l'email di sistema già configurata a database. Titolo e
testo sono liberi, con limiti di 100 e 255 caratteri.

## Contesto esistente

- App Blazor Server, pagine con pattern `Pagina.razor` + `Pagina.razor.cs` e
  ViewModel scoped registrato in `Program.cs`.
- Menu applicativo: `RadzenMenu` in `Shared/MainLayout.razor:44`, con voci
  `MENU` (→ `RICERCA`, `OPERAZIONI`) e `MyPINFOA`. I flag di ruolo
  (`isAmministratore`, `isOperatoreIzsler`, …) sono campi pubblici del layout,
  passato ai figli come `CascadingParameter`.
- Link utili in home: `Pages/Home.razor:31`.
- Invio email esistente: `ViewModels/BaseViewModel.cs:168`
  (`SendEmailConfirm`), MailKit, config SMTP letta da `DZ_ENDPOINT`
  codice `SMTP` (host, porta in `TNS`, credenziali, mittente JSON nel campo
  `NOTE`) più `DZ_CLASSIFICATION` codice `Dz_SmtpUseSsl` per `SecureSocketOptions`.
  Oggetto e corpo vengono da un template su `DZ_CLASSIFICATION` (`VLR2`/`VLR3`).
- Ruoli applicativi: `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`.
- Stato iscrizione completa: `DatabaseUtils.COD_STATO_ISCRITTO` = 9.
- Test: xUnit + EF Core InMemory + Moq in `Ivf.Pinfoa.Test`.

## Modello dati

Nessuna modifica di schema. Si leggono tabelle esistenti:

| Tabella                   | Uso                                                        |
| ------------------------- | ---------------------------------------------------------- |
| `ENTI_FORMATORI` (DbSet `DatiEnteFormatore`) | `EmailRefSegr` (referente), `EmailSop` (UO operativa), `Attivo` |
| `RAC_USER_ENTI_FORMATORI` | Utenti collegati a un ente formatore, con proprio `Attivo`  |
| `AspNetUsers`             | `Email`, `Attivo`, `CodiceStatoIscrizione`                  |
| `AspNetUserRoles`/`Roles` | Filtro per ruolo applicativo                                |
| `DZ_ENDPOINT` / `DZ_CLASSIFICATION` | Config SMTP, già in uso                           |

## Navigazione e accesso

**Menu.** In `Shared/MainLayout.razor`, dentro `<RadzenMenuItem Text="MENU">`,
dopo il blocco `OPERAZIONI`:

```razor
@if (isAmministratore || isOperatoreIzsler)
{
    <RadzenMenuItem Text="AMMINISTRAZIONE" Icon="admin_panel_settings">
        <RadzenMenuItem Text="Invio Email"
                        Click="@(async () => await linkWithLoading("sendEmail"))"
                        Icon="mail" />
    </RadzenMenuItem>
}
```

`AMMINISTRAZIONE` nasce come contenitore per le future funzioni amministrative;
oggi contiene solo `Invio Email`.

**Link utile in home.** In `Pages/Home.razor`, nella lista dei link utili, voce
"Invio Email" verso `/sendEmail`, visibile solo se `mainLayout.isOperatoreIzsler`.
Stesso markup degli altri link (`<li class="d-flex flex-row
justify-content-between container-link bg-tertiary mb-3">`).

**Guardia sulla pagina.** Le pagine esistenti si affidano alla sola visibilità
del menu (gli attributi `[Authorize(Roles=…)]` sono commentati ovunque). Qui
serve un controllo esplicito, perché la pagina invia email a tutta la platea.
In `OnInitializedAsync` di `SendEmail.razor.cs`: lettura del ruolo tramite
`DtoUser.GetRole` + `RoleUtils`; se non è Amministratore né Operatore IZSLER →
`NavigationManager.NavigateTo("/Home")`. Il form non viene renderizzato finché
il controllo non è passato (flag `accessoConsentito`, contenuto dentro
`<AuthorizeView><Authorized>`).

## Pagina

File nuovi:

- `Ivf.Pinfoa.Web/Pages/SendEmail.razor` — `@page "/sendEmail"`
- `Ivf.Pinfoa.Web/Pages/SendEmail.razor.cs`
- `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs` — `: BaseViewModel`,
  registrato `AddScoped` in `Program.cs` accanto agli altri ViewModel.

Layout dentro `RadzenTemplateForm` + `RadzenCard Class="step-container"`, come
`Pages/Searched/SearchEntiValidatori.razor`.

| Campo             | Controllo                            | Vincoli                           |
| ----------------- | ------------------------------------ | --------------------------------- |
| Gruppo da inviare | `RadzenDropDown`                     | obbligatorio, 3 valori statici    |
| Titolo Email      | `RadzenTextBox MaxLength="100"`      | obbligatorio, 1–100 caratteri     |
| Testo Email       | `RadzenTextArea MaxLength="255" Rows="6"` | obbligatorio, 1–255 caratteri |

Validazione con `RadzenRequiredValidator` e `RadzenLengthValidator`. Sotto la
textarea un contatore `@(testo.Length)/255`.

I gruppi sono un enum, non stringhe:

```csharp
public enum GruppoDestinatari
{
    EntiFormatori,
    EntiValidatori,
    Consultatori
}
```

Etichette a video: "Enti Formatori", "Enti Validatori", "Consultatori".

**Pulsanti** in fondo (`d-flex justify-content-end gap-2`):

- **Cancella** — `ButtonStyle.Light`, svuota i tre campi, nessuna conferma.
- **Invia** — `ButtonStyle.Primary`, disabilitato durante l'invio.

### Flusso di Invia

1. Validazione form (validator Radzen).
2. Calcolo destinatari: `BuildMessagesAsync` costruisce i messaggi senza
   inviarli.
3. Zero destinatari → SweetAlert informativo, nessun invio, form invariato.
4. Popup di conferma SweetAlert: *"Stai per inviare l'email a N destinatari del
   gruppo X. Procedere?"* L'azione non è annullabile: la conferma mostra il
   conteggio.
5. Conferma → spinner (`MainLayout.loading`, come `linkWithLoading`), invio
   sincrono.
6. SweetAlert di riepilogo: email inviate, fallite, enti scartati per referente
   mancante. Se non ci sono stati errori il form viene svuotato.

## Destinatari

Query nel `SendEmailViewModel`, in sola lettura (`AsNoTracking`).

### Enti Formatori — un messaggio per ente

```csharp
_dbContext.DatiEnteFormatore.AsNoTracking()
    .Include(e => e.RacUserEntiFormatori).ThenInclude(r => r.User)
    .Where(e => e.Attivo)
```

- **TO**: `EmailRefSegr`.
- **CC**: `EmailSop`, solo se valorizzata.
- **BCC**: email degli utenti collegati con `Rac.Attivo && User.Attivo &&
  User.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO`, email non
  vuota.
- Ente con `EmailRefSegr` vuota o solo spazi → **scartato**: nessuna email,
  conteggio nel riepilogo, log della ragione sociale.

### Enti Validatori — un messaggio (o più, per lo split)

```csharp
_dbContext.Users.AsNoTracking()
    .Where(u => u.Attivo
             && u.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO
             && u.Email != null && u.Email != ""
             && u.UserRoles.Any(ur =>
                    ur.Role.NormalizedName!.Trim() == RoleUtils.ROLE_ENTE_VALIDATORE))
```

TO = indirizzo mittente di sistema; tutti i destinatari in **BCC**. Il ruolo
`REFERENTE` non è incluso.

### Consultatori

Identico al precedente con `RoleUtils.ROLE_CONSULTATORE`.

### Regole comuni

- Deduplica degli indirizzi case-insensitive, per messaggio.
- Split a blocchi: massimo `MaxDestinatariPerMessaggio` indirizzi BCC per
  messaggio (costante nel ViewModel, default 100). Oltre la soglia si generano
  più messaggi identici con blocchi diversi di destinatari. Serve a non farsi
  rifiutare o troncare la lista da server SMTP con limiti per messaggio.
  Non si applica agli Enti Formatori, dove i BCC sono i pochi utenti dell'ente.

## Invio

`BaseViewModel` guadagna due membri riusabili:

- `GetSmtpSettings()` — legge `DZ_ENDPOINT` codice `SMTP` e `DZ_CLASSIFICATION`
  codice `Dz_SmtpUseSsl`, deserializza `SmtpSender` dal campo `NOTE`,
  restituisce `null` se la configurazione è incompleta.
- `SendMessagesAsync(SmtpSettings, IEnumerable<MimeMessage>)` — apre **una sola**
  connessione (`ConnectAsync` + `AuthenticateAsync`), invia i messaggi in
  sequenza, `DisconnectAsync` in `finally`. Ogni messaggio ha il proprio
  try/catch: un indirizzo malformato non ferma il batch. Restituisce i conteggi
  inviate/fallite.

`SendEmailConfirm` viene rifattorizzato per usare questi due membri. La sua
logica di template (`VLR2`/`VLR3` e sostituzione dei placeholder) resta
invariata: cambia solo da dove prende configurazione e connessione.

**Composizione del messaggio:**

- Mittente: `SmtpSender` dal campo `NOTE` di `DZ_ENDPOINT` (email di sistema).
- Oggetto: il titolo inserito, senza modifiche.
- Corpo: `TextPart("html")` con il testo passato per
  `HtmlEncoder.Default.Encode(...)` e poi `\n` → `<br>`. L'HTML scritto
  dall'utente non viene mai interpretato.

## Confine testabile

Il ViewModel separa due responsabilità:

- `BuildMessagesAsync(gruppo, titolo, testo, sender)` →
  `(List<MimeMessage>, RiepilogoInvio)`. Legge dal `DbContext`, non tocca la
  rete. Contiene filtri, TO/CC/BCC, scarti, dedup, split e escape HTML.
- `SendMessagesAsync(...)` in `BaseViewModel` — solo I/O SMTP.

`RiepilogoInvio` porta: numero destinatari totali, numero messaggi, enti
scartati (con ragione sociale), e dopo l'invio inviate/fallite.

## Gestione errori

| Caso                                        | Comportamento                                                        |
| ------------------------------------------- | -------------------------------------------------------------------- |
| SMTP non configurato                        | SweetAlert "Servizio email non configurato", `LogError`, nessun invio |
| Zero destinatari per il gruppo              | SweetAlert informativo, nessun invio, form invariato                  |
| Singolo messaggio fallito                   | catch per messaggio, conteggio `fallite`, log del destinatario, il batch prosegue |
| Connessione SMTP caduta a metà              | catch sul batch, SweetAlert con parziale (`N inviate su M`), log dell'eccezione |
| Utente lascia la pagina durante l'invio     | l'invio lato server completa; nessun `StateHasChanged` su componente disposto |

## Log

Con `ILogger` / `LogHelper`, come il resto del progetto:

- inizio invio: utente, gruppo, numero destinatari, titolo;
- enti scartati per referente mancante, con ragione sociale;
- ogni fallimento di invio, con destinatario ed eccezione;
- esito finale: inviate, fallite.

Il testo dell'email non viene loggato.

## Test

`Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`, xUnit su `PinfoaDbContext`
InMemory, tutti su `BuildMessagesAsync` (nessuna connessione SMTP):

1. Enti Formatori: TO = `EmailRefSegr`, CC = `EmailSop`, BCC = utenti attivi e
   iscritti dell'ente.
2. Ente senza `EmailRefSegr` → scartato e contato; gli altri enti partono.
3. Ente senza `EmailSop` → messaggio valido con CC vuoto.
4. Utenti non attivi, con iscrizione incompleta o email vuota → esclusi dai BCC.
5. Ente non attivo → escluso.
6. Enti Validatori: un messaggio, BCC con soli `ENTE_VALIDATORE`, nessun
   `REFERENTE`.
7. Consultatori: stesso comportamento con `CONSULTATORE`.
8. Dedup degli indirizzi case-insensitive.
9. Oltre 100 destinatari → più messaggi da max 100 BCC, nessuna perdita né
   duplicato.
10. Testo con `<script>` e a capo → HTML escapato, `\n` convertiti in `<br>`.
11. Zero destinatari → nessun messaggio e riepilogo coerente.

## Fuori perimetro

- Allegati, destinatari singoli, selezione puntuale dei destinatari.
- Storico degli invii a database (l'esito resta su log e riepilogo a video).
- Invio in background o accodato: l'invio è sincrono, con spinner.
- Template grafico dell'email: il corpo è testo semplice su una riga HTML.

## Modalità di prova (aggiunta post-implementazione)

Chiave di appsettings `EmailPickupDirectory`, letta in `BaseViewModel.SendMessagesAsync`, cioè
il punto da cui passa **ogni** email dell'applicazione (invio massivo e `SendEmailConfirm`).

- **Vuota o assente** → invio reale, comportamento invariato. È il valore in `appsettings.json` e
  `appsettings.PRO.json`.
- **Valorizzata** → nessuna connessione SMTP: ogni messaggio viene scritto come file `.eml` nella
  cartella indicata, con nome `yyyyMMdd-HHmmss-NNNN.eml`. Il file conserva TO, CC, **BCC** e corpo, e
  si apre con un normale client di posta. È il valore in `appsettings.COL.json`, `appsettings.DEV.json`
  e `appsettings.Development.json` (`EmailNonInviate`).

Un percorso relativo è risolto rispetto alla cartella dell'applicazione (`AppContext.BaseDirectory`);
un percorso assoluto è usato così com'è. La cartella viene creata se non esiste.

`EsitoInvioMessaggi.CartellaSalvataggio` è valorizzata solo in modalità di prova, e la pagina la usa
per dire esplicitamente a video che non è stata inviata alcuna email e dove sono finiti i file —
altrimenti l'operatore crederebbe di aver mandato la comunicazione.
