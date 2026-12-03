# Avviso popup al login — Design

Data: 2026-09-14
Branch: `collaudo`

## Obiettivo

Mostrare a ogni utente, subito dopo il login, un popup bloccante con gli avvisi
pubblicati dall'amministrazione. L'utente deve chiudere il popup per proseguire.
Un link utile in home, "Avviso da PINFOA", permette di riaprire il popup in
qualsiasi momento.

Testo e destinatari degli avvisi sono configurati a database nella tabella
`DZ_CLASSIFICATION`, senza rilascio di codice.

## Contesto esistente

- App Blazor Server (`AddServerSideBlazor`, `Program.cs:52`).
- `DZ_CLASSIFICATION` è la tabella di decodifica generica
  (`Ivf.Pinfoa.Data/Models/DzClassification.cs`, mapping in
  `PinfoaDbContext.cs:436`).
- Esiste già una funzione dello stesso tipo: la regola `BLOCKINVIO`, letta in
  `Shared/MainLayout.razor:249` tramite `DtoUser.GetDzClassification`. Questo
  design ne segue il pattern.
- I link utili stanno in `Pages/Home.razor:31`.
- I popup usano Radzen `DialogService` (già iniettato in `MainLayout`) oppure
  `SweetAlertService`.
- Ruoli applicativi in `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`.

## Modello dati

Nessuna modifica di schema: si riusa `DZ_CLASSIFICATION`.

| Colonna      | Uso                                                          |
| ------------ | ------------------------------------------------------------ |
| `CODICE`     | `'AVVISOUSER'` — valore fisso, 10 caratteri (limite colonna)   |
| `VLR0`       | Codice ruolo destinatario. `NULL` = avviso per tutti i ruoli   |
| `VLR1`       | Non usato                                                      |
| `VLR2`       | Titolo dell'avviso, max 255 caratteri                          |
| `VLR3`       | Testo dell'avviso, HTML consentito, lunghezza illimitata       |
| `ORDINE`     | Ordine di concatenazione nel popup                             |
| `FLG_ATTIVO` | Attiva o disattiva l'avviso                                    |

### Mappatura `VLR0` → ruolo

| `VLR0` | Ruolo (`RoleUtils`)         |
| ------ | --------------------------- |
| `1`    | `AMMINISTRATORE`            |
| `2`    | `OPERATORE_IZSLER`          |
| `3`    | `ENTE_VALIDATORE`           |
| `4`    | `REFERENTE`                 |
| `5`    | `ENTE_FORMATORE`            |
| `6`    | `CONSULTATORE`              |
| `NULL` | Tutti i ruoli               |

`REFERENTE` corrisponde a quello che nel linguaggio di progetto viene chiamato
"Ministero". Non esiste né va creato un ruolo `MINISTERO`.

### Selezione degli avvisi

Un utente vede tutte le righe che soddisfano:

```
CODICE = 'AVVISOUSER'
AND FLG_ATTIVO = 1
AND (VLR0 IS NULL OR VLR0 = <codice ruolo utente>)
AND VLR3 IS NOT NULL AND VLR3 <> ''
ORDER BY ORDINE
```

Più righe possono risultare attive contemporaneamente: confluiscono tutte in un
unico popup, nell'ordine dato da `ORDINE`.

### Dati

Le righe vengono inserite a mano dall'amministrazione del database. Il repository
fornisce uno script di esempio `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql` con
gli `INSERT` documentati. Nessuna migration EF: lo schema non cambia.

## Architettura

Cinque unità, ognuna con una responsabilità sola.

### 1. Costanti — `Ivf.Pinfoa.Web/Utility/GeneralUtils.cs`

```csharp
public static string DZ_CODE_AVVISO_UTENTE = "AVVISOUSER";
public static string COOKIE_AVVISO_PENDING = "PinfoaAvvisoPending";
```

Accanto a `DZ_CODE_BLOCCO_INVIO`, che segue lo stesso schema.

### 2. Mappatura ruolo — `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`

```csharp
public static int? GetCodiceRuolo(string role)
```

Traduce il nome del ruolo nel codice numerico `VLR0`. Restituisce `null` per
ruolo vuoto o sconosciuto.

### 3. Lettura dati — `Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs` (nuovo)

```csharp
public record AvvisoUtente(string? Titolo, string Testo);

public class DtoAvvisoUtente(PinfoaDbContext db)
{
    public List<AvvisoUtente> GetAvvisi(string role);
}
```

Esegue la query descritta sopra. Racchiusa in `try/catch`: in caso di eccezione
registra l'errore con `LogHelper.Error` e restituisce lista vuota. Il login non
deve mai fallire per colpa di un avviso.

Dipende solo da `PinfoaDbContext` e `RoleUtils`, quindi è testabile con
`Microsoft.EntityFrameworkCore.InMemory`, già in uso nel progetto di test.

### 4. Rilevazione del login — cookie scritto su `OnSignedIn`

Il popup deve riuscire a ogni login, e non a ogni ricarica di pagina. In Blazor
Server ogni navigazione con `forceLoad: true` ricrea il circuito, quindi non
basta uno stato in memoria.

Tutti i flussi di autenticazione dell'applicazione passano da
`SignInManager.SignInAsync` o `PasswordSignInAsync`:

- `Areas/Identity/Pages/Account/Login.cshtml.cs:123`
- `Areas/Identity/Pages/Account/Register.cshtml.cs:166`
- `Controllers/SpidController.cs:167` e `:307`
- `Pages/LoginEntryPointConsultatori.razor:205`
- `Pages/LoginEntryPointEnti.razor:205`
- `Utility/UserUtility.cs:156`

Tutti fanno quindi scattare l'evento `OnSignedIn` del cookie handler. Un solo
punto di aggancio li copre tutti.

`Program.cs`, subito dopo `AddDefaultIdentity` (riga 48):

```csharp
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Events.OnSignedIn = ctx =>
    {
        ctx.Response.Cookies.Append(GeneralUtils.COOKIE_AVVISO_PENDING, "1", new CookieOptions
        {
            HttpOnly = false,          // deve essere leggibile da JavaScript
            IsEssential = true,
            SameSite = SameSiteMode.Lax,
            Secure = ctx.Request.IsHttps,
            Path = "/"
        });
        return Task.CompletedTask;
    };
});
```

Il cookie non è `HttpOnly` perché il client deve leggerlo e cancellarlo. Non
contiene dati dell'utente: solo il valore `"1"`, marcatore di "login appena
avvenuto". Non è un cookie di autenticazione e non concede alcun accesso.

Nuovo file `Ivf.Pinfoa.Web/wwwroot/js/avviso.js`, incluso in
`Pages/_Host.cshtml` accanto a `compression.js` (riga 24):

```js
window.pinfoaAvviso = {
    consumaFlagLogin: function () {
        const m = document.cookie.match(/(?:^|;\s*)PinfoaAvvisoPending=([^;]*)/);
        if (!m) return false;
        document.cookie = "PinfoaAvvisoPending=; Max-Age=0; path=/";
        return m[1] === "1";
    }
};
```

Legge e cancella il cookie in un'unica operazione: il popup automatico esce una
volta sola per login.

**Vincolo di prerender.** `LoginEntryPointEnti.razor` e
`LoginEntryPointConsultatori.razor` chiamano `SignInAsync` dentro
`OnInitializedAsync`, cioè durante il prerender, unico momento in cui la
risposta HTTP è ancora scrivibile. Il cookie marcatore viene scritto nello
stesso punto del cookie di autenticazione: dove funziona uno funziona l'altro.

### 5. Popup — `Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor` (nuovo)

```csharp
[Parameter] public List<AvvisoUtente> Avvisi { get; set; }
```

Rendering:

- La prima riga mostra solo il testo: il suo titolo è già il titolo del dialog.
- Ogni riga successiva mostra il proprio `VLR2` come intestazione di sezione,
  seguita dal testo.
- Il testo è reso con `@((MarkupString)a.Testo)` per interpretare l'HTML.
- Un solo bottone, `Chiudi`, che chiama `DialogService.Close()`.

L'HTML in `VLR3` è scritto esclusivamente da chi amministra il database, quindi
è considerato contenuto fidato. Gli utenti dell'applicazione non possono in
alcun modo inserire o modificare queste righe.

Layout risultante:

```
┌─ Avviso da PINFOA ──────────────┐
│                                 │
│ Manutenzione programmata il...  │
│                                 │
│ ── Enti Formatori ──            │
│ Scadenza invio eventi...        │
│                                 │
│            [ Chiudi ]           │
└─────────────────────────────────┘
```

## Innesco — `Shared/MainLayout.razor`

Membri pubblici nuovi, nello stile di `isBloccatoInvio` e
`getMessaggioBloccatoInvio`:

```csharp
public List<AvvisoUtente> Avvisi { get; private set; } = new();
public async Task MostraAvvisoAsync();
```

`MostraAvvisoAsync` apre il dialog:

```csharp
public async Task MostraAvvisoAsync()
{
    if (Avvisi.Count == 0) return;
    await DialogService.OpenAsync<AvvisoPinfoaDialog>(
        Avvisi[0].Titolo ?? "Avviso da PINFOA",
        new Dictionary<string, object> { { "Avvisi", Avvisi } },
        new DialogOptions
        {
            ShowClose = false,
            CloseDialogOnOverlayClick = false,
            CloseDialogOnEsc = false,
            Width = "600px"
        });
}
```

Le tre opzioni a `false` rendono il popup bloccante: si chiude solo col bottone.

**`OnInitializedAsync`** — nel blocco che già carica ruolo e `BLOCKINVIO`
(righe 214-264), dopo il calcolo di `role`:

```csharp
Avvisi = new DtoAvvisoUtente(dbContext).GetAvvisi(role);
```

**`OnAfterRenderAsync(firstRender)`** — riordino minimo del blocco esistente
(righe 281-289):

```csharp
cookieConsent = await localStorage.GetItemAsync<string>("ConsensoCookie") == "true";
if (!cookieConsent)
{
    await OpenSideDialog();   // OpenSideAsync completa alla chiusura del banner
}
if (await JS.InvokeAsync<bool>("pinfoaAvviso.consumaFlagLogin"))
{
    await MostraAvvisoAsync();
}
```

`DialogService.OpenSideAsync` restituisce un task che completa alla chiusura del
banner: l'`await` garantisce che l'avviso esca dopo il consenso cookie, senza
sovrapposizione di dialog.

Il flag viene consumato sempre, anche in assenza di avvisi attivi, per non
lasciare il cookie sporco.

Richiede `@inject IJSRuntime JS`.

## Link utile — `Pages/Home.razor`

Prima voce della lista dei link utili (riga 32):

```razor
@if (mainLayout.Avvisi.Count > 0)
{
    <a onclick="@(async () => await mainLayout.MostraAvvisoAsync())" style="cursor: pointer">
        <li class="d-flex flex-row justify-content-between container-link bg-tertiary mb-3">
            <div class="fw-bold">Avviso da PINFOA</div>
            <span class="material-symbols-outlined">east</span>
        </li>
    </a>
}
```

Il link legge la stessa lista `Avvisi` che ha popolato il popup: popup e link
restano sempre coerenti e la query viene eseguita una sola volta per circuito.
Il link compare solo se esiste almeno un avviso attivo per l'utente.

## Flusso

```
Login (qualunque flusso)
  └─ OnSignedIn scrive cookie PinfoaAvvisoPending=1
       └─ MainLayout.OnInitializedAsync carica Avvisi per il ruolo
            └─ MainLayout.OnAfterRenderAsync (firstRender)
                 ├─ se serve: banner cookie, atteso fino alla chiusura
                 └─ consumaFlagLogin() -> true
                      └─ popup bloccante, chiuso solo dal bottone Chiudi

Home
  └─ se Avvisi.Count > 0: link "Avviso da PINFOA" -> MostraAvvisoAsync()
```

## Casi limite

| Caso                              | Comportamento                                              |
| --------------------------------- | ---------------------------------------------------------- |
| Nessuna riga attiva               | Nessun popup, nessun link. Flag cookie consumato comunque   |
| Eccezione sulla query             | Lista vuota, errore a log, login prosegue                   |
| `VLR3` nullo o vuoto              | Riga scartata                                               |
| `VLR2` vuoto sulla prima riga     | Titolo del dialog: `"Avviso da PINFOA"`                     |
| `VLR2` vuoto su righe successive  | Sezione resa senza intestazione                             |
| `VLR0` fuori dall'intervallo 1-6  | Non corrisponde ad alcun ruolo, riga mai mostrata           |
| Ricarica pagina senza nuovo login | Nessun popup automatico. Il link utile resta disponibile    |
| Ruolo utente sconosciuto          | Riceve solo gli avvisi con `VLR0 IS NULL`                   |

## Test

Nuovo `Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs`, xUnit con
`Microsoft.EntityFrameworkCore.InMemory`, come `ApiControllerTests`.

`DtoAvvisoUtente.GetAvvisi`:

- un utente `ENTE_FORMATORE` riceve le righe `VLR0 = 5` e le righe `VLR0 IS NULL`
- lo stesso utente non riceve le righe `VLR0 = 3`
- le righe con `FLG_ATTIVO = 0` sono escluse
- le righe di altri `CODICE` sono escluse
- il risultato è ordinato per `ORDINE`
- le righe con `VLR3` vuoto o nullo sono scartate
- un ruolo sconosciuto riceve solo le righe `VLR0 IS NULL`

`RoleUtils.GetCodiceRuolo`:

- restituisce il codice corretto per tutti e sei i ruoli
- restituisce `null` per stringa vuota, `null` e ruolo inesistente

## File toccati

Nuovi:

- `Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs`
- `Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor`
- `Ivf.Pinfoa.Web/wwwroot/js/avviso.js`
- `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql`
- `Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs`

Modificati:

- `Ivf.Pinfoa.Web/Program.cs` — `ConfigureApplicationCookie` con `OnSignedIn`
- `Ivf.Pinfoa.Web/Pages/_Host.cshtml` — inclusione di `avviso.js`
- `Ivf.Pinfoa.Web/Shared/MainLayout.razor` — caricamento avvisi, apertura popup
- `Ivf.Pinfoa.Web/Pages/Home.razor` — link utile
- `Ivf.Pinfoa.Web/Utility/GeneralUtils.cs` — costanti
- `Ivf.Pinfoa.Web/Utility/RoleUtils.cs` — `GetCodiceRuolo`

## Fuori perimetro

- Nessuna interfaccia di amministrazione per gestire gli avvisi: le righe si
  inseriscono a database.
- Nessun tracciamento di quali avvisi l'utente ha già letto.
- Nessuna finestra temporale di validità (`DT_INIZIO`/`DT_FINE`): l'avviso si
  attiva e disattiva con `FLG_ATTIVO`.
- Nessun ruolo `MINISTERO` nuovo: il codice `4` punta a `REFERENTE`.
