# Avviso popup al login — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Mostrare a ogni utente, subito dopo il login, un popup bloccante con gli avvisi pubblicati a database, riapribile dalla home tramite il link utile "Avviso da PINFOA".

**Architecture:** Gli avvisi sono righe della tabella di decodifica esistente `DZ_CLASSIFICATION` con `CODICE = 'AVVISOUSER'`; la colonna `VLR0` seleziona il ruolo destinatario. Un cookie marcatore scritto sull'evento `OnSignedIn` del cookie handler ASP.NET Identity distingue "nuovo login" da "ricarica pagina", coprendo in un solo punto tutti i flussi di autenticazione. `MainLayout` carica gli avvisi del ruolo e apre un dialog Radzen bloccante; `Home` riusa la stessa lista per il link utile.

**Tech Stack:** .NET 10, Blazor Server, EF Core 10 + SQL Server, ASP.NET Core Identity, Radzen.Blazor 10.2.1, xUnit 2.9.3 + `Microsoft.EntityFrameworkCore.InMemory` + Moq.

**Spec di riferimento:** `docs/superpowers/specs/2026-09-14-avviso-popup-login-design.md`

## Global Constraints

- Target framework: `net10.0`. `<Nullable>enable</Nullable>` e `<ImplicitUsings>enable</ImplicitUsings>` su tutti e tre i progetti.
- Nessuna modifica di schema del database e nessuna migration EF. Si riusa `DZ_CLASSIFICATION` così com'è.
- Codice avviso: `'AVVISOUSER'` — esattamente 10 caratteri, la colonna `CODICE` è `varchar(10)`.
- Mappatura `VLR0` → ruolo: `1`=`AMMINISTRATORE`, `2`=`OPERATORE_IZSLER`, `3`=`ENTE_VALIDATORE`, `4`=`REFERENTE`, `5`=`ENTE_FORMATORE`, `6`=`CONSULTATORE`, `NULL`=tutti. Non esiste e non va creato un ruolo `MINISTERO`: il codice `4` punta a `REFERENTE`.
- Etichetta del link utile e titolo di ripiego del popup: `"Avviso da PINFOA"` (esatto, con le maiuscole indicate).
- Il testo in `VLR3` è HTML ed è reso con `MarkupString`. È contenuto scritto solo da chi amministra il database; nessun utente dell'applicazione può inserirlo o modificarlo.
- Il popup si chiude solo col bottone `Chiudi`: niente X, niente click sull'overlay, niente ESC.
- Nessuna eccezione della lettura avvisi deve poter impedire il login.
- Commenti e nomi in italiano, come il resto del codice.

## Stato iniziale della suite di test

**Prima di iniziare, la suite ha già 5 test rossi**: tutti in `Ivf.Pinfoa.Test/ApiControllerTests.cs`
(`AddSoggettoFormato_*`). Baseline verificata: `Non superati: 5. Superati: 11. Totale: 16`.

Non sono causati da questo lavoro e **non vanno sistemati qui**. Per questo ogni
task di test in questo piano usa `--filter`, così si guarda solo la propria classe.

Comando di build usato in tutto il piano (baseline: `Errori: 0`, 854 warning preesistenti):

```bash
dotnet build Pinfoa.sln -v q --nologo
```

## File Structure

Nuovi:

| File | Responsabilità |
| --- | --- |
| `Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs` | Record `AvvisoUtente` + lettura degli avvisi attivi per un ruolo |
| `Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor` | Rendering del popup bloccante |
| `Ivf.Pinfoa.Web/wwwroot/js/avviso.js` | Lettura e cancellazione del cookie marcatore |
| `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql` | Script di esempio per inserire gli avvisi |
| `Ivf.Pinfoa.Test/RoleUtilsTests.cs` | Test della mappatura ruolo → codice |
| `Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs` | Test della query avvisi |

Modificati:

| File | Modifica |
| --- | --- |
| `Ivf.Pinfoa.Web/Utility/GeneralUtils.cs` | Costanti del codice avviso, del cookie e dell'etichetta |
| `Ivf.Pinfoa.Web/Utility/RoleUtils.cs` | `GetCodiceRuolo` + costanti dei codici ruolo |
| `Ivf.Pinfoa.Web/Program.cs` | `ConfigureApplicationCookie` con `OnSignedIn` |
| `Ivf.Pinfoa.Web/Pages/_Host.cshtml` | Inclusione di `avviso.js` |
| `Ivf.Pinfoa.Web/Shared/MainLayout.razor` | Caricamento avvisi, apertura popup, membri pubblici |
| `Ivf.Pinfoa.Web/Pages/Home.razor` | Link utile "Avviso da PINFOA" |

**Nota sulla decomposizione dei test.** La spec elencava un solo file di test. Il
piano ne usa due, uno per unità testata: `RoleUtils` e `DtoAvvisoUtente` sono
componenti distinti e si rivedono meglio separati.

---

### Task 1: Costanti e mappatura ruolo → codice

**Files:**
- Modify: `Ivf.Pinfoa.Web/Utility/GeneralUtils.cs:30` (dopo `DZ_CODE_BLOCCO_INVIO`)
- Modify: `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`
- Test: `Ivf.Pinfoa.Test/RoleUtilsTests.cs` (nuovo)

**Interfaces:**
- Consumes: niente. È il primo task.
- Produces:
  - `GeneralUtils.DZ_CODE_AVVISO_UTENTE` → `string`, valore `"AVVISOUSER"`
  - `GeneralUtils.COOKIE_AVVISO_PENDING` → `string`, valore `"PinfoaAvvisoPending"`
  - `GeneralUtils.LABEL_AVVISO_PINFOA` → `string`, valore `"Avviso da PINFOA"`
  - `RoleUtils.GetCodiceRuolo(string? role)` → `int?`

- [ ] **Step 1: Scrivi il test che fallisce**

Crea `Ivf.Pinfoa.Test/RoleUtilsTests.cs`:

```csharp
using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Test;

public class RoleUtilsTests
{
    [Theory]
    [InlineData("AMMINISTRATORE", 1)]
    [InlineData("OPERATORE_IZSLER", 2)]
    [InlineData("ENTE_VALIDATORE", 3)]
    [InlineData("REFERENTE", 4)]
    [InlineData("ENTE_FORMATORE", 5)]
    [InlineData("CONSULTATORE", 6)]
    public void GetCodiceRuolo_RestituisceIlCodiceDelRuolo(string role, int atteso)
    {
        Assert.Equal(atteso, RoleUtils.GetCodiceRuolo(role));
    }

    [Theory]
    [InlineData("ente_formatore", 5)]
    [InlineData("  ENTE_FORMATORE  ", 5)]
    public void GetCodiceRuolo_IgnoraMaiuscoleESpazi(string role, int atteso)
    {
        Assert.Equal(atteso, RoleUtils.GetCodiceRuolo(role));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("MINISTERO")]
    [InlineData("RUOLO_INESISTENTE")]
    public void GetCodiceRuolo_RestituisceNullSeRuoloSconosciuto(string? role)
    {
        Assert.Null(RoleUtils.GetCodiceRuolo(role));
    }

    [Fact]
    public void Costanti_HannoIValoriAttesi()
    {
        Assert.Equal("AVVISOUSER", GeneralUtils.DZ_CODE_AVVISO_UTENTE);
        Assert.Equal(10, GeneralUtils.DZ_CODE_AVVISO_UTENTE.Length);
        Assert.Equal("PinfoaAvvisoPending", GeneralUtils.COOKIE_AVVISO_PENDING);
        Assert.Equal("Avviso da PINFOA", GeneralUtils.LABEL_AVVISO_PINFOA);
    }
}
```

- [ ] **Step 2: Esegui il test e verifica che fallisca**

```bash
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q --filter "FullyQualifiedName~RoleUtilsTests"
```

Atteso: errore di compilazione, `'RoleUtils' non contiene una definizione per 'GetCodiceRuolo'` e `'GeneralUtils' non contiene una definizione per 'DZ_CODE_AVVISO_UTENTE'`.

- [ ] **Step 3: Aggiungi le costanti**

In `Ivf.Pinfoa.Web/Utility/GeneralUtils.cs`, subito dopo la riga
`public static string DZ_CODE_BLOCCO_INVIO = "BLOCKINVIO";`:

```csharp
    // Avviso mostrato all'utente al login (righe di DZ_CLASSIFICATION)
    public static string DZ_CODE_AVVISO_UTENTE = "AVVISOUSER";
    // Cookie marcatore scritto al login, consumato dal client per mostrare il popup una volta sola
    public static string COOKIE_AVVISO_PENDING = "PinfoaAvvisoPending";
    // Etichetta del link utile e titolo di ripiego del popup
    public static string LABEL_AVVISO_PINFOA = "Avviso da PINFOA";
```

- [ ] **Step 4: Aggiungi la mappatura ruolo**

In `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`, dopo le costanti `ROLE_*` esistenti:

```csharp
    public const int COD_RUOLO_AMMINISTRATORE = 1;
    public const int COD_RUOLO_OPERATORE_IZSLER = 2;
    public const int COD_RUOLO_ENTE_VALIDATORE = 3;
    public const int COD_RUOLO_REFERENTE = 4;
    public const int COD_RUOLO_ENTE_FORMATORE = 5;
    public const int COD_RUOLO_CONSULTATORE = 6;

    /// <summary>
    /// Traduce il nome del ruolo nel codice numerico usato in DZ_CLASSIFICATION.VLR0.
    /// Restituisce null per ruolo vuoto o sconosciuto.
    /// </summary>
    public static int? GetCodiceRuolo(string? role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            return null;
        }

        var r = role.ToUpper().Trim();

        if (r.Equals(ROLE_AMMINISTRATORE)) return COD_RUOLO_AMMINISTRATORE;
        if (r.Equals(ROLE_OPERATORE_IZSLER)) return COD_RUOLO_OPERATORE_IZSLER;
        if (r.Equals(ROLE_ENTE_VALIDATORE)) return COD_RUOLO_ENTE_VALIDATORE;
        if (r.Equals(ROLE_REFERENTE)) return COD_RUOLO_REFERENTE;
        if (r.Equals(ROLE_ENTE_FORMATORE)) return COD_RUOLO_ENTE_FORMATORE;
        if (r.Equals(ROLE_CONSULTATORE)) return COD_RUOLO_CONSULTATORE;

        return null;
    }
```

- [ ] **Step 5: Esegui i test e verifica che passino**

```bash
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q --filter "FullyQualifiedName~RoleUtilsTests"
```

Atteso: `Superati: 14. Non superati: 0.`

- [ ] **Step 6: Commit**

```bash
git add Ivf.Pinfoa.Web/Utility/GeneralUtils.cs Ivf.Pinfoa.Web/Utility/RoleUtils.cs Ivf.Pinfoa.Test/RoleUtilsTests.cs
git commit -m "feat: mappatura ruolo -> codice VLR0 e costanti avviso"
```

---

### Task 2: Lettura degli avvisi dal database

**Files:**
- Create: `Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs`
- Test: `Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs` (nuovo)

**Interfaces:**
- Consumes: `GeneralUtils.DZ_CODE_AVVISO_UTENTE`, `RoleUtils.GetCodiceRuolo(string?)` dal Task 1.
- Produces:
  - `record AvvisoUtente(string? Titolo, string Testo)` nel namespace `Ivf.Pinfoa.Web.Models.DTO`
  - `DtoAvvisoUtente(PinfoaDbContext dbContext)` — costruttore primario
  - `DtoAvvisoUtente.GetAvvisi(string? role)` → `List<AvvisoUtente>`, mai `null`

**Contesto per chi implementa:**
`DzClassification` (`Ivf.Pinfoa.Data/Models/DzClassification.cs`) mappa la tabella
`DZ_CLASSIFICATION`. `Val0`→`VLR0` (`int?`), `Val2`→`VLR2` (`string?`),
`Val3`→`VLR3` (`string?`), `Ordine`→`ORDINE` (`int?`), `Attivo`→`FLG_ATTIVO` (`bool`).
`LogHelper` sta nel namespace `Ivf.Pinfoa.Web`, quindi si risolve senza `using`
da dentro `Ivf.Pinfoa.Web.Models.DTO`.

- [ ] **Step 1: Scrivi i test che falliscono**

Crea `Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs`:

```csharp
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Test;

public class DtoAvvisoUtenteTests
{
    private static PinfoaDbContext CreaDb(params DzClassification[] righe)
    {
        var options = new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        var db = new PinfoaDbContext(options);
        db.DzClassification.AddRange(righe);
        db.SaveChanges();
        return db;
    }

    private static DzClassification Riga(
        int? vlr0,
        string? titolo,
        string? testo,
        int ordine,
        bool attivo = true,
        string codice = "AVVISOUSER") => new()
    {
        Codice = codice,
        Val0 = vlr0,
        Val2 = titolo,
        Val3 = testo,
        Ordine = ordine,
        Attivo = attivo,
        DtInsertimento = DateTime.Now
    };

    [Fact]
    public void GetAvvisi_IncludeAvvisiDelRuoloEAvvisiGenerici()
    {
        using var db = CreaDb(
            Riga(null, "Generico", "Testo generico", 1),
            Riga(5, "Enti Formatori", "Testo enti formatori", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Equal(2, avvisi.Count);
        Assert.Equal("Generico", avvisi[0].Titolo);
        Assert.Equal("Enti Formatori", avvisi[1].Titolo);
    }

    [Fact]
    public void GetAvvisi_EscludeAvvisiDiAltriRuoli()
    {
        using var db = CreaDb(
            Riga(3, "Ente Validatore", "Non deve comparire", 1),
            Riga(5, "Ente Formatore", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_EscludeRigheDisattivate()
    {
        using var db = CreaDb(
            Riga(null, "Spento", "Non deve comparire", 1, attivo: false),
            Riga(null, "Acceso", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_EscludeAltriCodici()
    {
        using var db = CreaDb(
            Riga(null, "Blocco", "Non deve comparire", 1, codice: "BLOCKINVIO"),
            Riga(null, "Avviso", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_OrdinaPerOrdine()
    {
        using var db = CreaDb(
            Riga(null, "Terzo", "C", 30),
            Riga(null, "Primo", "A", 10),
            Riga(null, "Secondo", "B", 20));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Equal(new[] { "A", "B", "C" }, avvisi.Select(a => a.Testo).ToArray());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void GetAvvisi_ScartaRigheSenzaTesto(string? testo)
    {
        using var db = CreaDb(
            Riga(null, "Vuoto", testo, 1),
            Riga(null, "Pieno", "Deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_RuoloSconosciutoRiceveSoloIGenerici()
    {
        using var db = CreaDb(
            Riga(null, "Generico", "Deve comparire", 1),
            Riga(5, "Enti Formatori", "Non deve comparire", 2));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("RUOLO_INESISTENTE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_IgnoraVlr0FuoriDallIntervalloDeiRuoli()
    {
        using var db = CreaDb(
            Riga(99, "Codice inesistente", "Non deve comparire", 1),
            Riga(0, "Codice zero", "Non deve comparire", 2),
            Riga(5, "Ente Formatore", "Deve comparire", 3));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Equal("Deve comparire", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_TitoloVuotoNonScartaLaRiga()
    {
        using var db = CreaDb(Riga(null, null, "Testo senza titolo", 1));

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Single(avvisi);
        Assert.Null(avvisi[0].Titolo);
        Assert.Equal("Testo senza titolo", avvisi[0].Testo);
    }

    [Fact]
    public void GetAvvisi_SenzaRigheRestituisceListaVuota()
    {
        using var db = CreaDb();

        var avvisi = new DtoAvvisoUtente(db).GetAvvisi("ENTE_FORMATORE");

        Assert.Empty(avvisi);
    }
}
```

- [ ] **Step 2: Esegui i test e verifica che falliscano**

```bash
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q --filter "FullyQualifiedName~DtoAvvisoUtenteTests"
```

Atteso: errore di compilazione, `Non è stato possibile trovare il nome del tipo o dello spazio dei nomi 'DtoAvvisoUtente'`.

- [ ] **Step 3: Scrivi l'implementazione minima**

Crea `Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs`:

```csharp
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Models.DTO;

/// <summary>
/// Un avviso da mostrare all'utente. Titolo può mancare, il testo mai.
/// </summary>
public record AvvisoUtente(string? Titolo, string Testo);

/// <summary>
/// Legge gli avvisi attivi (DZ_CLASSIFICATION con CODICE = 'AVVISOUSER')
/// destinati a un ruolo. Le righe con VLR0 nullo valgono per tutti i ruoli.
/// </summary>
public class DtoAvvisoUtente(PinfoaDbContext dbContext)
{
    public List<AvvisoUtente> GetAvvisi(string? role)
    {
        try
        {
            var codiceRuolo = RoleUtils.GetCodiceRuolo(role);

            return dbContext.DzClassification.AsNoTracking()
                .Where(x => x.Codice == GeneralUtils.DZ_CODE_AVVISO_UTENTE
                            && x.Attivo
                            && (x.Val0 == null || x.Val0 == codiceRuolo)
                            && x.Val3 != null
                            && x.Val3 != "")
                .OrderBy(x => x.Ordine)
                .Select(x => new AvvisoUtente(x.Val2, x.Val3!))
                .ToList();
        }
        catch (Exception ex)
        {
            // Un avviso non deve mai impedire il login: si logga e si prosegue a vuoto
            LogHelper.Error(
                LogHelper.GetCurrentModule(),
                LogHelper.GetCurrentMethod(),
                "Error",
                ex.Message,
                ex.StackTrace ?? string.Empty);
            return new List<AvvisoUtente>();
        }
    }
}
```

- [ ] **Step 4: Esegui i test e verifica che passino**

```bash
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q --filter "FullyQualifiedName~DtoAvvisoUtenteTests"
```

Atteso: `Superati: 11. Non superati: 0.`

- [ ] **Step 5: Commit**

```bash
git add Ivf.Pinfoa.Web/Models/DTO/DtoAvvisoUtente.cs Ivf.Pinfoa.Test/DtoAvvisoUtenteTests.cs
git commit -m "feat: lettura avvisi utente da DZ_CLASSIFICATION"
```

---

### Task 3: Cookie marcatore del login

**Files:**
- Modify: `Ivf.Pinfoa.Web/Program.cs:16` (using) e `:49` (dopo `AddDefaultIdentity`)
- Create: `Ivf.Pinfoa.Web/wwwroot/js/avviso.js`
- Modify: `Ivf.Pinfoa.Web/Pages/_Host.cshtml:24` (dopo `compression.js`)

**Interfaces:**
- Consumes: `GeneralUtils.COOKIE_AVVISO_PENDING` dal Task 1.
- Produces: funzione JavaScript `pinfoaAvviso.consumaFlagLogin()` → `boolean`. Restituisce `true` una sola volta dopo ogni login; cancella il cookie nella stessa chiamata. Il Task 5 la invoca con `JS.InvokeAsync<bool>("pinfoaAvviso.consumaFlagLogin")`.

**Perché questo punto di aggancio.** Tutti i flussi di autenticazione dell'app
passano da `SignInManager.SignInAsync` o `PasswordSignInAsync`
(`Areas/Identity/Pages/Account/Login.cshtml.cs:123`,
`Areas/Identity/Pages/Account/Register.cshtml.cs:166`,
`Controllers/SpidController.cs:167` e `:307`,
`Pages/LoginEntryPointConsultatori.razor:205`,
`Pages/LoginEntryPointEnti.razor:205`,
`Utility/UserUtility.cs:156`) e quindi fanno scattare `OnSignedIn` del cookie
handler. Un solo aggancio li copre tutti.

I due `LoginEntryPoint*.razor` chiamano `SignInAsync` dentro `OnInitializedAsync`,
cioè in fase di prerender, unico momento in cui la risposta HTTP è ancora
scrivibile. Il cookie marcatore viene scritto nello stesso identico punto del
cookie di autenticazione: dove funziona uno funziona l'altro.

Il cookie non è `HttpOnly` perché il client deve leggerlo e cancellarlo. Contiene
solo il valore `"1"`: nessun dato dell'utente, nessun accesso concesso.

- [ ] **Step 1: Aggiungi l'hook sul cookie di autenticazione**

In `Ivf.Pinfoa.Web/Program.cs`, aggiungi alla lista di `using` in testa al file:

```csharp
using Ivf.Pinfoa.Web.Utility;
```

Poi, subito dopo il blocco `AddDefaultIdentity` (riga 48-49, quello che termina
con `.AddEntityFrameworkStores<PinfoaDbContext>().AddDefaultTokenProviders().AddDefaultUI();`):

```csharp
        // Marcatore di "login appena avvenuto": scritto qui perché tutti i flussi
        // di autenticazione (Identity, SPID, enti, consultatori) passano dal
        // cookie handler. Il client lo legge e lo cancella per mostrare il popup
        // degli avvisi una volta sola per login.
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Events.OnSignedIn = ctx =>
            {
                ctx.Response.Cookies.Append(GeneralUtils.COOKIE_AVVISO_PENDING, "1", new CookieOptions
                {
                    HttpOnly = false, // deve essere leggibile da JavaScript
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = ctx.Request.IsHttps,
                    Path = "/"
                });
                return Task.CompletedTask;
            };
        });
```

- [ ] **Step 2: Crea lo script client**

Crea `Ivf.Pinfoa.Web/wwwroot/js/avviso.js`:

```js
window.pinfoaAvviso = {
    // Legge e cancella il cookie marcatore in un'unica operazione:
    // il popup automatico esce una volta sola per login.
    consumaFlagLogin: function () {
        const m = document.cookie.match(/(?:^|;\s*)PinfoaAvvisoPending=([^;]*)/);
        if (!m) {
            return false;
        }
        document.cookie = "PinfoaAvvisoPending=; Max-Age=0; path=/";
        return m[1] === "1";
    }
};
```

- [ ] **Step 3: Includi lo script nella pagina host**

In `Ivf.Pinfoa.Web/Pages/_Host.cshtml`, subito dopo la riga
`<script src="js/compression.js"></script>` (riga 24):

```html
    <script src="js/avviso.js"></script>
```

- [ ] **Step 4: Compila e verifica**

```bash
dotnet build Pinfoa.sln -v q --nologo
```

Atteso: `Errori: 0`.

- [ ] **Step 5: Commit**

```bash
git add Ivf.Pinfoa.Web/Program.cs Ivf.Pinfoa.Web/wwwroot/js/avviso.js Ivf.Pinfoa.Web/Pages/_Host.cshtml
git commit -m "feat: cookie marcatore del login per il popup avvisi"
```

---

### Task 4: Componente popup

**Files:**
- Create: `Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor`

**Interfaces:**
- Consumes: `AvvisoUtente` dal Task 2.
- Produces: componente `AvvisoPinfoaDialog` con un solo parametro,
  `[Parameter] public List<AvvisoUtente> Avvisi { get; set; }`. Il Task 5 lo apre
  con `DialogService.OpenAsync<AvvisoPinfoaDialog>` passando
  `new Dictionary<string, object> { { "Avvisi", Avvisi } }`.

**Regole di rendering:** la prima riga mostra solo il testo, perché il suo titolo
è già il titolo del dialog. Dalla seconda in poi, il titolo della riga diventa
intestazione di sezione. Un titolo vuoto non produce intestazione.

`_Imports.razor` importa già `Radzen`, `Radzen.Blazor` e `Microsoft.JSInterop`:
non servono using per `RadzenButton`, `RadzenStack` o `DialogService`.

- [ ] **Step 1: Crea il componente**

Crea `Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor`:

```razor
@using Ivf.Pinfoa.Web.Models.DTO
@inject DialogService DialogService

<div class="avviso-pinfoa">
    @for (var i = 0; i < Avvisi.Count; i++)
    {
        var avviso = Avvisi[i];

        @* La prima riga non ripete il titolo: è già il titolo del dialog *@
        if (i > 0 && !string.IsNullOrWhiteSpace(avviso.Titolo))
        {
            <h5 class="fw-bold mt-4">@avviso.Titolo</h5>
        }

        <div class="mb-2">@((MarkupString)avviso.Testo)</div>
    }
</div>

<RadzenStack Orientation="Orientation.Horizontal" JustifyContent="JustifyContent.Center" class="mt-4">
    <RadzenButton Text="Chiudi" ButtonStyle="ButtonStyle.Primary" Click="@(() => DialogService.Close())" />
</RadzenStack>

@code
{
    [Parameter] public List<AvvisoUtente> Avvisi { get; set; } = new();
}
```

- [ ] **Step 2: Compila e verifica**

```bash
dotnet build Pinfoa.sln -v q --nologo
```

Atteso: `Errori: 0`.

- [ ] **Step 3: Commit**

```bash
git add Ivf.Pinfoa.Web/Shared/AvvisoPinfoaDialog.razor
git commit -m "feat: componente popup avviso PINFOA"
```

---

### Task 5: Innesco in MainLayout

**Files:**
- Modify: `Ivf.Pinfoa.Web/Shared/MainLayout.razor:17` (inject), `:196` (campi), `:222` (caricamento), `:280-302` (OnAfterRenderAsync), `:311` (nuovi metodi)

**Interfaces:**
- Consumes: `DtoAvvisoUtente.GetAvvisi(string?)` e `AvvisoUtente` dal Task 2;
  `pinfoaAvviso.consumaFlagLogin()` dal Task 3; `AvvisoPinfoaDialog` dal Task 4;
  `GeneralUtils.LABEL_AVVISO_PINFOA` dal Task 1.
- Produces:
  - `MainLayout.Avvisi` → `List<AvvisoUtente>`, pubblica in lettura, mai `null`
  - `MainLayout.MostraAvvisoAsync()` → `Task`, pubblica. Il Task 6 la chiama dal link utile.

**Attenzione all'ordine delle operazioni.** Oggi `OpenSideDialog()` alla riga 287
non è atteso. Non va trasformato in un `await` inline: bloccherebbe il redirect
degli utenti non autenticati (righe 289-298) e `ToggleLoading(false)` (riga 301)
finché il banner cookie resta aperto. Si cattura invece il `Task` e lo si attende
solo dentro il metodo dell'avviso, in fondo.

- [ ] **Step 1: Aggiungi l'inject di IJSRuntime**

In `Ivf.Pinfoa.Web/Shared/MainLayout.razor`, dopo
`@inject SweetAlertService SweetAlertService` (riga 17):

```razor
@inject IJSRuntime JS
```

- [ ] **Step 2: Aggiungi il campo degli avvisi**

Dopo `public string codFiscaleUtente { get; set; } = string.Empty;` (riga 196):

```csharp
    public List<AvvisoUtente> Avvisi { get; private set; } = new();
```

`@using Ivf.Pinfoa.Web.Models.DTO` è già presente in testa al file (riga 3).

- [ ] **Step 3: Carica gli avvisi al login**

In `OnInitializedAsync`, subito dopo
`isConsultatore = RoleUtils.isConsultatore(role);` (riga 222):

```csharp
                Avvisi = new DtoAvvisoUtente(dbContext).GetAvvisi(role);
```

**Attenzione alla guardia in cui questo punto cade.** La riga 222 sta dentro
`if (!NavigationManager.Uri.ToLower().EndsWith("registration"))`: sulle pagine
di registrazione i dati dell'utente non vengono caricati, quindi `Avvisi` resta
vuota. Il flag del cookie non va consumato lì, o l'utente che completa la
registrazione perde l'avviso di quel login. Sostituisci la condizione letterale
con `if (!IsPaginaRegistrazione())` e usa lo stesso helper anche in
`MostraAvvisoDopoLoginAsync`, così le due decisioni non possono divergere.

- [ ] **Step 4: Riordina OnAfterRenderAsync**

Sostituisci il metodo `OnAfterRenderAsync` (righe 280-302) con:

```csharp
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            cookieConsent = await localStorage.GetItemAsync<string>("ConsensoCookie") == "true";
            // Il task del banner cookie non va atteso qui: bloccherebbe il redirect
            // sotto e la rimozione dello spinner. Lo attende MostraAvvisoDopoLoginAsync.
            Task bannerCookie = Task.CompletedTask;
            if (!cookieConsent)
            {
                bannerCookie = OpenSideDialog();
            }
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            if (!SignInManager.IsSignedIn(user))
            {
                string[] validroutes = new string[] { "mylogin","loginconsultatori", "loginenti","loginentrypoint","identity/account/login", "identity/account/register", "identity/account/logout", "identity/account/accessdenied", "identity/account/forgotpassword", "identity/account/resetpassword", "identity/account/confirmemail", "loginspid", "visualizzaeventoformativo", "cercaeventiformativi"};
                if (NavigationManager.Uri.ToLower() != NavigationManager.BaseUri.ToLower()
                    && !validroutes.Any(x => NavigationManager.Uri.ToLower().Contains(x)))
                {
                    NavigationManager.NavigateTo("/");
                }
            }
            ToggleLoading(false);
            await MostraAvvisoDopoLoginAsync(bannerCookie);
        }
        
    }
```

- [ ] **Step 5: Aggiungi i due metodi dell'avviso**

Subito dopo il metodo `OpenSideDialog` (dopo la riga 312, la graffa che lo chiude):

```csharp
    // Sulle pagine di registrazione OnInitializedAsync non carica i dati dell'utente,
    // avvisi compresi: la stessa condizione governa il caricamento e il consumo del flag
    private bool IsPaginaRegistrazione() => NavigationManager.Uri.ToLower().EndsWith("registration");

    private async Task MostraAvvisoDopoLoginAsync(Task bannerCookie)
    {
        try
        {
            // Il task del banner cookie va sempre atteso, anche quando non si apre alcun
            // avviso, altrimenti le sue eccezioni andrebbero perse in silenzio. Attenderlo
            // prima di toccare il flag evita anche che un ricaricamento a banner aperto
            // bruci l'avviso, e che i due dialog si sovrappongano.
            await bannerCookie;

            // Sulle pagine di registrazione gli avvisi non sono stati caricati: lasciare il
            // flag intatto fa uscire l'avviso quando l'utente arriva in home a registrazione
            // conclusa, invece di bruciarlo qui a vuoto.
            if (IsPaginaRegistrazione())
            {
                return;
            }

            // consumaFlagLogin legge e cancella il cookie marcatore: da qui in poi va
            // invocata sempre, anche senza avvisi attivi, per non lasciarlo sporco.
            if (!await JS.InvokeAsync<bool>("pinfoaAvviso.consumaFlagLogin"))
            {
                return;
            }

            await MostraAvvisoAsync();
        }
        catch (Exception ex)
        {
            // Un avviso non deve mai disturbare il login: un'eccezione che sfuggisse da
            // OnAfterRenderAsync terminerebbe il circuito Blazor
            LogHelper.Error("MainLayout", "MostraAvvisoDopoLoginAsync", "Error", ex.Message, ex.StackTrace ?? string.Empty);
        }
    }

    public async Task MostraAvvisoAsync()
    {
        if (Avvisi.Count == 0)
        {
            return;
        }

        var titolo = string.IsNullOrWhiteSpace(Avvisi[0].Titolo)
            ? GeneralUtils.LABEL_AVVISO_PINFOA
            : Avvisi[0].Titolo!;

        await DialogService.OpenAsync<AvvisoPinfoaDialog>(
            titolo,
            new Dictionary<string, object> { { "Avvisi", Avvisi } },
            new DialogOptions
            {
                ShowTitle = true,
                ShowClose = false,
                CloseDialogOnOverlayClick = false,
                CloseDialogOnEsc = false,
                Resizable = false,
                Draggable = false,
                Width = "600px"
            });
    }
```

- [ ] **Step 6: Compila e verifica**

```bash
dotnet build Pinfoa.sln -v q --nologo
```

Atteso: `Errori: 0`.

- [ ] **Step 7: Commit**

```bash
git add Ivf.Pinfoa.Web/Shared/MainLayout.razor
git commit -m "feat: popup avvisi all'accesso in MainLayout"
```

---

### Task 6: Link utile in home

**Files:**
- Modify: `Ivf.Pinfoa.Web/Pages/Home.razor:32` (dentro la `<ul>` dei link utili)

**Interfaces:**
- Consumes: `MainLayout.Avvisi` e `MainLayout.MostraAvvisoAsync()` dal Task 5;
  `GeneralUtils.LABEL_AVVISO_PINFOA` dal Task 1.
- Produces: niente.

`Home.razor` ha già `[CascadingParameter] MainLayout mainLayout` (riga 128) e
`@using Ivf.Pinfoa.Web.Utility` (riga 6). Il link riusa la stessa lista `Avvisi`
che ha popolato il popup: popup e link restano coerenti e la query gira una sola
volta per circuito.

- [ ] **Step 1: Aggiungi il link**

In `Ivf.Pinfoa.Web/Pages/Home.razor`, come prima voce della lista, subito dopo
`<ul class="w-100" style="max-width: 500px">` (riga 32):

```razor
                        @if (mainLayout.Avvisi.Count > 0)
                        {
                            <a onclick="@(async () => await mainLayout.MostraAvvisoAsync())" style="cursor: pointer">
                                <li class="d-flex flex-row justify-content-between container-link bg-tertiary mb-3">
                                    <div class="fw-bold">@GeneralUtils.LABEL_AVVISO_PINFOA</div>
                                    <span class="material-symbols-outlined">
                                        east
                                    </span>
                                </li>
                            </a>
                        }
```

- [ ] **Step 2: Compila e verifica**

```bash
dotnet build Pinfoa.sln -v q --nologo
```

Atteso: `Errori: 0`.

- [ ] **Step 3: Commit**

```bash
git add Ivf.Pinfoa.Web/Pages/Home.razor
git commit -m "feat: link utile Avviso da PINFOA in home"
```

---

### Task 7: Script SQL di esempio

**Files:**
- Create: `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql`

**Interfaces:**
- Consumes: il codice `'AVVISOUSER'` e la mappatura `VLR0` definiti nel Task 1.
- Produces: niente codice. È documentazione operativa per chi amministra il database.

La cartella `Script/` contiene già `01_SbiancaIscrizioniIncomplete.ps1` …
`04_ArchiviazionePratiche.ps1`: si prosegue la numerazione.

Le righe di esempio nascono **disattivate** (`FLG_ATTIVO = 0`) per non far
comparire avvisi finti al primo rilascio.

- [ ] **Step 1: Crea lo script**

Crea `Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql`:

```sql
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
```

- [ ] **Step 2: Commit**

```bash
git add Ivf.Pinfoa.Web/Script/05_AvvisiUtente.sql
git commit -m "docs: script SQL di esempio per gli avvisi utente"
```

---

### Task 8: Verifica funzionale end-to-end

**Files:** nessuno. Solo verifica.

**Interfaces:**
- Consumes: tutto quanto costruito dai Task 1-7.
- Produces: niente.

Questa è l'unica verifica possibile del percorso completo: `Program.cs`, il
cookie, il JavaScript e i componenti Blazor non sono coperti da test unitari.

- [ ] **Step 1: Esegui build e test**

```bash
dotnet build Pinfoa.sln -v q --nologo
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q --filter "FullyQualifiedName~RoleUtilsTests|FullyQualifiedName~DtoAvvisoUtenteTests"
```

Atteso: `Errori: 0` e `Superati: 25. Non superati: 0.`

Poi la suite intera, per confermare che nulla è peggiorato rispetto alla baseline:

```bash
dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --nologo -v q
```

Atteso: `Non superati: 5. Superati: 36. Totale: 41.` I 5 rossi sono i preesistenti
`ApiControllerTests.AddSoggettoFormato_*`. Se ne compaiono altri, è una regressione.

- [ ] **Step 2: Attiva un avviso di prova sul database di sviluppo**

```sql
INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, VLR2, VLR3, ORDINE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('AVVISOUSER', NULL, 'Avviso da PINFOA', '<p>Prova <b>avviso generico</b>.</p>', 1, 1, GETDATE());

INSERT INTO DZ_CLASSIFICATION (CODICE, VLR0, VLR2, VLR3, ORDINE, FLG_ATTIVO, DT_INSERIMENTO)
VALUES ('AVVISOUSER', 5, 'Enti Formatori', '<p>Prova avviso per Enti Formatori.</p>', 2, 1, GETDATE());
```

- [ ] **Step 3: Avvia l'applicazione**

```bash
dotnet run --project Ivf.Pinfoa.Web/Ivf.Pinfoa.Web.csproj
```

- [ ] **Step 4: Percorri la lista di verifica**

Con un utente `ENTE_FORMATORE`:

1. Login. Il popup esce da solo, titolo `Avviso da PINFOA`, con entrambi i testi e l'intestazione di sezione `Enti Formatori` sopra il secondo.
2. Il popup non si chiude cliccando fuori, né premendo ESC, e non ha la X. Si chiude solo col bottone `Chiudi`.
3. Chiuso il popup, si arriva in home. Il link `Avviso da PINFOA` è la prima voce dei link utili.
4. Il link riapre il popup con lo stesso contenuto.
5. Ricarica la pagina con F5: il popup **non** riesce da solo. Il link resta.
6. Logout e nuovo login: il popup riesce.

Con un utente `CONSULTATORE`: al login vede solo l'avviso generico, non quello degli Enti Formatori.

Con `FLG_ATTIVO = 0` su entrambe le righe: nessun popup al login e nessun link in home.

Al primo accesso da browser senza consenso cookie: esce prima il banner cookie; l'avviso compare solo dopo la chiusura del banner, mai sovrapposto.

- [ ] **Step 5: Pulisci i dati di prova**

```sql
DELETE FROM DZ_CLASSIFICATION WHERE CODICE = 'AVVISOUSER';
```

Poi rilancia lo script `05_AvvisiUtente.sql` se vuoi lasciare gli esempi spenti.

- [ ] **Step 6: Commit finale**

Se i passi precedenti non hanno richiesto correzioni, non c'è niente da committare.
Altrimenti committa le correzioni:

```bash
git add -A
git commit -m "fix: correzioni dalla verifica funzionale del popup avvisi"
```

---

## Copertura della spec

| Requisito della spec | Task |
| --- | --- |
| Riga `DZ_CLASSIFICATION` con `CODICE='AVVISOUSER'` | 1, 2, 7 |
| Mappatura `VLR0` → ruolo, `NULL` = tutti | 1 |
| Costanti in `GeneralUtils` | 1 |
| `RoleUtils.GetCodiceRuolo` | 1 |
| `DtoAvvisoUtente` con try/catch e log | 2 |
| Più righe attive, ordinate per `ORDINE` | 2 |
| Righe con `VLR3` vuoto scartate | 2 |
| Hook `OnSignedIn` in `Program.cs` | 3 |
| `avviso.js` + inclusione in `_Host.cshtml` | 3 |
| `AvvisoPinfoaDialog` con `MarkupString` e sottotitoli | 4 |
| Popup bloccante, solo bottone `Chiudi` | 4, 5 |
| Titolo = prima riga, ripiego `"Avviso da PINFOA"` | 5 |
| Caricamento avvisi in `OnInitializedAsync` | 5 |
| Avviso dopo il banner cookie | 5 |
| Flag consumato sempre | 3, 5 |
| Link utile solo se ci sono avvisi | 6 |
| Script SQL a parte | 7 |
| Test `DtoAvvisoUtente` e `RoleUtils` | 1, 2 |
| Casi limite (nessuna riga, titolo vuoto, ruolo ignoto, `VLR0` fuori 1-6) | 2, 5, 8 |
