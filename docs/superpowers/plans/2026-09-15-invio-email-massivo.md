# Invio email massivo — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Pagina `/sendEmail` da cui Amministratori e Operatori IZSLER inviano una comunicazione email, scritta al momento, a Enti Formatori, Enti Validatori o Consultatori.

**Architecture:** Un `SendEmailViewModel : BaseViewModel` costruisce i messaggi MimeKit a partire dalle query sui destinatari (logica pura, testabile su EF Core InMemory); `BaseViewModel` guadagna due membri riusabili per leggere la configurazione SMTP e inviare un batch di messaggi su una sola connessione. La pagina Blazor è un form Radzen con conferma prima dell'invio e riepilogo finale.

**Tech Stack:** .NET 10, Blazor Server, EF Core 10, Radzen.Blazor 10.2.1, MailKit 4.17.0, SweetAlert.Blazor 1.6.4, xUnit + Moq + EF Core InMemory.

**Spec di riferimento:** `docs/superpowers/specs/2026-09-15-invio-email-massivo-design.md`

## Global Constraints

- Lingua di UI, messaggi ed etichette: **italiano**.
- Titolo email: max **100** caratteri. Testo email: max **255** caratteri.
- Ruoli abilitati alla pagina: `AMMINISTRATORE`, `OPERATORE_IZSLER` (costanti in `Ivf.Pinfoa.Web/Utility/RoleUtils.cs`).
- Destinatari: solo utenti con `Attivo == true` e `CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO` (valore 9); solo enti formatori con `Attivo == true`.
- DbSet degli enti formatori: **`_dbContext.DatiEnteFormatore`** (non `EntiFormatori`).
- Nessuna modifica allo schema del database, nessuna migration.
- Il testo dell'email non va mai scritto a log.
- Comandi: build `dotnet build Pinfoa.sln`, test `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj`.
- La build parte con 854 warning preesistenti e 0 errori: conta solo che gli **errori** restino 0.
- Ogni task termina con un commit; messaggi in italiano, formato Conventional Commits, con riga finale
  `Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>`.

## File Structure

| File | Responsabilità |
| --- | --- |
| `Ivf.Pinfoa.Web/Models/SmtpSettings.cs` (nuovo) | DTO della configurazione SMTP risolta (host, porta, ssl, credenziali, mittente) |
| `Ivf.Pinfoa.Web/ViewModels/BaseViewModel.cs` (modifica) | `GetSmtpSettings()` e `SendMessagesAsync(...)`; `SendEmailConfirm` rifattorizzato su di essi |
| `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs` (nuovo) | Stato form, enum gruppi, `RiepilogoInvio`, costruzione messaggi per gruppo |
| `Ivf.Pinfoa.Web/Pages/SendEmail.razor` (nuovo) | Markup del form |
| `Ivf.Pinfoa.Web/Pages/SendEmail.razor.cs` (nuovo) | Guardia di ruolo, flusso conferma/invio/riepilogo |
| `Ivf.Pinfoa.Web/Program.cs` (modifica) | Registrazione `AddScoped<SendEmailViewModel>()` |
| `Ivf.Pinfoa.Web/Shared/MainLayout.razor` (modifica) | Voce di menu `AMMINISTRAZIONE` → `Invio Email` |
| `Ivf.Pinfoa.Web/Pages/Home.razor` (modifica) | Link utile "Invio Email" per il profilo Operatore |
| `Ivf.Pinfoa.Test/SendEmailTestData.cs` (nuovo) | Helper di seed per i test (contesto InMemory, utenti, ruoli, enti) |
| `Ivf.Pinfoa.Test/BaseViewModelSmtpTests.cs` (nuovo) | Test di `GetSmtpSettings` |
| `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs` (nuovo) | Test di `BuildCorpoHtml` e `BuildMessagesAsync` |

---

### Task 1: Configurazione SMTP riusabile in BaseViewModel

Estrae dalla `SendEmailConfirm` esistente la lettura della configurazione SMTP e l'invio, così che il nuovo ViewModel non duplichi nulla.

**Files:**
- Create: `Ivf.Pinfoa.Web/Models/SmtpSettings.cs`
- Modify: `Ivf.Pinfoa.Web/ViewModels/BaseViewModel.cs` (metodo `SendEmailConfirm`, riga 168)
- Create (test): `Ivf.Pinfoa.Test/SendEmailTestData.cs`
- Create (test): `Ivf.Pinfoa.Test/BaseViewModelSmtpTests.cs`

**Interfaces:**
- Consumes: `PinfoaDbContext`, `DzEndpoint`, `DzClassification`, `Ivf.Pinfoa.Web.Models.SmtpSender`, `Ivf.Pinfoa.Web.Models.Constants.Dz_SmtpUseSsl` (= `"SMTPSSL"`).
- Produces:
  - `Ivf.Pinfoa.Web.Models.SmtpSettings` con proprietà `Host` (string), `Port` (int), `SecureSocketOptions` (`MailKit.Security.SecureSocketOptions`), `Username` (string?), `Password` (string?), `SenderName` (string), `SenderAddress` (string).
  - `public SmtpSettings? BaseViewModel.GetSmtpSettings()` — `null` se la configurazione è incompleta.
  - `public async Task<(int Inviate, int Fallite)> BaseViewModel.SendMessagesAsync(SmtpSettings settings, IEnumerable<MimeMessage> messaggi)`.
  - `Ivf.Pinfoa.Test.SendEmailTestData` con i metodi statici `CreateDbContext()`, `CreateSmtpSettings()`, `SeedSmtpConfig(...)`, `SeedUtente(...)`, `SeedEnte(...)`, `CollegaUtenteAEnte(...)`.

- [ ] **Step 1: Creare gli helper di test condivisi**

Crea `Ivf.Pinfoa.Test/SendEmailTestData.cs`. Serve da questo task in poi.

Attenzione a due trappole del modello: il costruttore di `RacUserEntiFormatori` inizializza `EntiFormatori = new EntiFormatori()` e quello di `EntiFormatori` inizializza gli indirizzi. Nel seed le navigazioni vanno assegnate a entità già esistenti, altrimenti EF inserisce enti fantasma che falsano i conteggi.

```csharp
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace Ivf.Pinfoa.Test;

public static class SendEmailTestData
{
    public static PinfoaDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<PinfoaDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new PinfoaDbContext(options);
    }

    public static SmtpSettings CreateSmtpSettings() => new()
    {
        Host = "smtp.test",
        Port = 25,
        SecureSocketOptions = SecureSocketOptions.None,
        Username = "utente",
        Password = "segreta",
        SenderName = "PINFOA",
        SenderAddress = "noreply@pinfoa.it"
    };

    public static void SeedSmtpConfig(PinfoaDbContext db, string? note = null, int? val0 = 0)
    {
        db.DzEndpoint.Add(new DzEndpoint
        {
            Codice = "SMTP",
            Endpoint = "smtp.test",
            Tns = "25",
            Username = "utente",
            Password = "segreta",
            Note = note ?? JsonConvert.SerializeObject(new SmtpSender { Name = "PINFOA", Address = "noreply@pinfoa.it" }),
            Attivo = true
        });
        db.DzClassification.Add(new DzClassification
        {
            Codice = Constants.Dz_SmtpUseSsl,
            Val0 = val0,
            Attivo = true
        });
        db.SaveChanges();
    }

    public static ApplicationUser SeedUtente(
        PinfoaDbContext db,
        string? email,
        string ruoloNormalizzato,
        bool attivo = true,
        int statoIscrizione = 9)
    {
        var ruolo = db.Roles.FirstOrDefault(r => r.NormalizedName == ruoloNormalizzato);
        if (ruolo == null)
        {
            ruolo = new ApplicationRole
            {
                Id = Guid.NewGuid().ToString(),
                Name = ruoloNormalizzato,
                NormalizedName = ruoloNormalizzato,
                Attivo = true
            };
            db.Roles.Add(ruolo);
            db.SaveChanges();
        }

        var utente = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = email ?? Guid.NewGuid().ToString(),
            Email = email,
            CodiceFiscale = "RSSMRA80A01F205X",
            Nome = "Mario",
            Cognome = "Rossi",
            LuogoNascita = "Milano",
            Attivo = attivo,
            CodiceStatoIscrizione = statoIscrizione
        };
        db.Users.Add(utente);
        db.SaveChanges();

        db.UserRoles.Add(new ApplicationUserRole
        {
            UserId = utente.Id,
            RoleId = ruolo.Id,
            User = utente,
            Role = ruolo
        });
        db.SaveChanges();

        return utente;
    }

    public static EntiFormatori SeedEnte(
        PinfoaDbContext db,
        string ragioneSociale,
        string? emailRefSegr,
        string? emailSop = null,
        bool attivo = true)
    {
        var ente = new EntiFormatori
        {
            IdUserCreatore = Guid.NewGuid().ToString(),
            RagioneSociale = ragioneSociale,
            EmailRefSegr = emailRefSegr,
            EmailSop = emailSop,
            Attivo = attivo
        };
        db.DatiEnteFormatore.Add(ente);
        db.SaveChanges();
        return ente;
    }

    public static void CollegaUtenteAEnte(
        PinfoaDbContext db,
        EntiFormatori ente,
        ApplicationUser utente,
        bool racAttivo = true)
    {
        db.RacUserEntiFormatori.Add(new RacUserEntiFormatori
        {
            IdUser = utente.Id,
            IdEntiFormatori = ente.IdEnteFormatore,
            CodiceRuoloSoggetto = "1",
            Attivo = racAttivo,
            User = utente,
            EntiFormatori = ente
        });
        db.SaveChanges();
    }
}
```

- [ ] **Step 2: Scrivere i test di GetSmtpSettings**

Crea `Ivf.Pinfoa.Test/BaseViewModelSmtpTests.cs`:

```csharp
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.ViewModels;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;

namespace Ivf.Pinfoa.Test;

public class BaseViewModelSmtpTests
{
    private static BaseViewModel CreateViewModel(PinfoaDbContext db)
        => new(db, Mock.Of<IJSRuntime>(), new LoggerFactory());

    [Fact]
    public void GetSmtpSettings_LeggeLaConfigurazioneDaDatabase()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db);
        var viewModel = CreateViewModel(db);

        var settings = viewModel.GetSmtpSettings();

        Assert.NotNull(settings);
        Assert.Equal("smtp.test", settings!.Host);
        Assert.Equal(25, settings.Port);
        Assert.Equal(SecureSocketOptions.None, settings.SecureSocketOptions);
        Assert.Equal("utente", settings.Username);
        Assert.Equal("PINFOA", settings.SenderName);
        Assert.Equal("noreply@pinfoa.it", settings.SenderAddress);
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeEndpointMancante()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeMittenteSenzaIndirizzo()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db, note: "{\"Name\":\"PINFOA\"}");
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }

    [Fact]
    public void GetSmtpSettings_RestituisceNullSeSslNonConfigurato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedSmtpConfig(db, val0: null);
        var viewModel = CreateViewModel(db);

        Assert.Null(viewModel.GetSmtpSettings());
    }
}
```

- [ ] **Step 3: Eseguire i test e verificare che falliscano**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter BaseViewModelSmtpTests`
Expected: errore di compilazione — `GetSmtpSettings` e il tipo `SmtpSettings` non esistono.

- [ ] **Step 4: Creare SmtpSettings**

Crea `Ivf.Pinfoa.Web/Models/SmtpSettings.cs`:

```csharp
using MailKit.Security;

namespace Ivf.Pinfoa.Web.Models
{
    public class SmtpSettings
    {
        public string Host { get; set; } = string.Empty;
        public int Port { get; set; }
        public SecureSocketOptions SecureSocketOptions { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string SenderAddress { get; set; } = string.Empty;
    }
}
```

- [ ] **Step 5: Aggiungere GetSmtpSettings e SendMessagesAsync a BaseViewModel**

In `Ivf.Pinfoa.Web/ViewModels/BaseViewModel.cs`, subito **prima** di `public async Task SendEmailConfirm(...)` (riga 168), inserisci:

```csharp
    /// <summary>
    /// Legge la configurazione SMTP da DZ_ENDPOINT (codice SMTP) e DZ_CLASSIFICATION (codice SMTPSSL).
    /// Restituisce null se la configurazione è incompleta o non interpretabile.
    /// </summary>
    public SmtpSettings? GetSmtpSettings()
    {
        try
        {
            var smtpconfig = _dbContext.DzEndpoint.FirstOrDefault(x => x.Codice == "SMTP" && x.Attivo);
            var smtpusessl = _dbContext.DzClassification.FirstOrDefault(x => x.Codice == Constants.Dz_SmtpUseSsl && x.Attivo);

            if (smtpconfig == null || smtpusessl == null || !smtpusessl.Val0.HasValue)
            {
                _logger.LogError("SMTP non configurato per uno dei 2 parametri mancante");
                return null;
            }

            var sender = JsonConvert.DeserializeObject<SmtpSender>(smtpconfig.Note ?? string.Empty);
            if (sender == null || string.IsNullOrEmpty(sender.Address))
            {
                _logger.LogError("SMTP sender non configurato");
                return null;
            }

            return new SmtpSettings
            {
                Host = smtpconfig.Endpoint,
                Port = Convert.ToInt32(smtpconfig.Tns),
                SecureSocketOptions = (SecureSocketOptions) smtpusessl.Val0.Value,
                Username = smtpconfig.Username,
                Password = smtpconfig.Password,
                SenderName = sender.Name,
                SenderAddress = sender.Address
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore in GetSmtpSettings : {message}", ex.Message);
            return null;
        }
    }

    /// <summary>
    /// Invia i messaggi riusando una sola connessione SMTP.
    /// Ogni messaggio ha il proprio try/catch: un destinatario rifiutato non ferma il batch.
    /// </summary>
    public async Task<(int Inviate, int Fallite)> SendMessagesAsync(SmtpSettings settings, IEnumerable<MimeMessage> messaggi)
    {
        var inviate = 0;
        var fallite = 0;
        using var client = new SmtpClient();

        try
        {
            await client.ConnectAsync(settings.Host, settings.Port, settings.SecureSocketOptions);
            await client.AuthenticateAsync(settings.Username, settings.Password);

            foreach (var messaggio in messaggi)
            {
                try
                {
                    await client.SendAsync(messaggio);
                    inviate++;
                    _logger.LogInformation("Email inviata a : {Destinatari}", string.Join(";", messaggio.To.Mailboxes.Select(m => m.Address)));
                }
                catch (Exception ex)
                {
                    fallite++;
                    _logger.LogError(ex, "Invio fallito verso {Destinatari} : {message}",
                        string.Join(";", messaggio.To.Mailboxes.Select(m => m.Address)), ex.Message);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore di connessione SMTP : {message}", ex.Message);
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(true);
            }
        }

        return (inviate, fallite);
    }
```

Il file ha già tutti gli `using` necessari (`MailKit.Net.Smtp`, `MailKit.Security`, `MimeKit`, `Newtonsoft.Json`, `Ivf.Pinfoa.Web.Models`).

- [ ] **Step 6: Eseguire i test e verificare che passino**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter BaseViewModelSmtpTests`
Expected: 4 test PASS.

- [ ] **Step 7: Rifattorizzare SendEmailConfirm sui nuovi membri**

Sostituisci **l'intero corpo** del metodo `SendEmailConfirm` con questa versione. Il comportamento resta lo stesso: template letto da `DZ_CLASSIFICATION`, placeholder sostituiti, un solo messaggio a tutti i destinatari in TO.

```csharp
    public async Task SendEmailConfirm(string codice, List<string> to, dynamic dynamicObject)
    {
        try
        {
            var settings = GetSmtpSettings();
            if (settings == null)
            {
                return;
            }

            var emaildata = _dbContext.DzClassification.FirstOrDefault(x => x.Codice == codice && x.Attivo);
            var subject = emaildata?.Val2;
            var body = emaildata?.Val3 ?? string.Empty;

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(settings.SenderName, settings.SenderAddress));

            foreach (var email in to)
            {
                message.To.Add(new MailboxAddress("Recipient Name", email));
            }

            message.Subject = subject;

            var properties = (IDictionary<string, object>)dynamicObject;
            body = properties.Aggregate(body, (current, property) => current.Replace("{" + property.Key + "}", property.Value.ToString()));
            message.Body = new TextPart("html")
            {
                Text = body
            };

            await SendMessagesAsync(settings, new[] { message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore in SendEmailConfirm : {message}", ex.Message);
        }
    }
```

- [ ] **Step 8: Compilare la soluzione**

Run: `dotnet build Pinfoa.sln`
Expected: `Errori: 0`.

- [ ] **Step 9: Rieseguire tutti i test**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj`
Expected: tutti PASS, nessuna regressione sui test preesistenti.

- [ ] **Step 10: Commit**

```bash
git add Ivf.Pinfoa.Web/Models/SmtpSettings.cs Ivf.Pinfoa.Web/ViewModels/BaseViewModel.cs Ivf.Pinfoa.Test/SendEmailTestData.cs Ivf.Pinfoa.Test/BaseViewModelSmtpTests.cs
git commit -m "$(cat <<'EOF'
refactor: estrae configurazione e invio SMTP in BaseViewModel

GetSmtpSettings e SendMessagesAsync riusano una sola connessione SMTP e
diventano il punto unico di lettura della configurazione. SendEmailConfirm
usa gli stessi membri, senza cambiare comportamento.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

### Task 2: Scheletro del SendEmailViewModel e corpo HTML

Introduce il ViewModel con lo stato del form, l'enum dei gruppi, il riepilogo e la conversione del testo in HTML sicuro.

**Files:**
- Create: `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs`
- Create (test): `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`

**Interfaces:**
- Consumes: `BaseViewModel(PinfoaDbContext, IJSRuntime, LoggerFactory)`, `SmtpSettings` (Task 1).
- Produces:
  - `enum Ivf.Pinfoa.Web.ViewModels.GruppoDestinatari { EntiFormatori, EntiValidatori, Consultatori }`
  - `class Ivf.Pinfoa.Web.ViewModels.RiepilogoInvio` con `int DestinatariTotali`, `int MessaggiTotali`, `List<string> EntiScartati` (sola lettura, inizializzata), `int Inviate`, `int Fallite`.
  - `class SendEmailViewModel : BaseViewModel` con `const int MaxDestinatariPerMessaggio = 100`, proprietà `GruppoDestinatari? Gruppo`, `string Titolo`, `string Testo`, metodo `void Pulisci()` e `static string BuildCorpoHtml(string? testo)`.

- [ ] **Step 1: Scrivere i test di BuildCorpoHtml e Pulisci**

Crea `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`:

```csharp
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.ViewModels;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;

namespace Ivf.Pinfoa.Test;

public class SendEmailViewModelTests
{
    private static SendEmailViewModel CreateViewModel(PinfoaDbContext db)
        => new(db, Mock.Of<IJSRuntime>(), new LoggerFactory());

    [Fact]
    public void BuildCorpoHtml_EscapaHtmlEConverteGliACapo()
    {
        var corpo = SendEmailViewModel.BuildCorpoHtml("<b>ciao</b>\nmondo");

        Assert.Equal("&lt;b&gt;ciao&lt;/b&gt;<br>mondo", corpo);
    }

    [Fact]
    public void BuildCorpoHtml_GestisceACapoWindows()
    {
        var corpo = SendEmailViewModel.BuildCorpoHtml("riga1\r\nriga2\rriga3");

        Assert.Equal("riga1<br>riga2<br>riga3", corpo);
    }

    [Fact]
    public void BuildCorpoHtml_RestituisceStringaVuotaSeTestoNullo()
    {
        Assert.Equal(string.Empty, SendEmailViewModel.BuildCorpoHtml(null));
    }

    [Fact]
    public void Pulisci_SvuotaTuttiICampi()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);
        viewModel.Gruppo = GruppoDestinatari.Consultatori;
        viewModel.Titolo = "Titolo";
        viewModel.Testo = "Testo";

        viewModel.Pulisci();

        Assert.Null(viewModel.Gruppo);
        Assert.Equal(string.Empty, viewModel.Titolo);
        Assert.Equal(string.Empty, viewModel.Testo);
    }
}
```

- [ ] **Step 2: Eseguire i test e verificare che falliscano**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: errore di compilazione — `SendEmailViewModel` e `GruppoDestinatari` non esistono.

- [ ] **Step 3: Creare il ViewModel**

Crea `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs`:

```csharp
using System.Text.Encodings.Web;
using Ivf.Pinfoa.Data.Model;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

/// <summary>
/// Gruppi di destinatari selezionabili nella pagina di invio email.
/// </summary>
public enum GruppoDestinatari
{
    EntiFormatori,
    EntiValidatori,
    Consultatori
}

/// <summary>
/// Esito della preparazione e dell'invio di una comunicazione massiva.
/// </summary>
public class RiepilogoInvio
{
    public int DestinatariTotali { get; set; }
    public int MessaggiTotali { get; set; }
    public List<string> EntiScartati { get; } = new();
    public int Inviate { get; set; }
    public int Fallite { get; set; }
}

public class SendEmailViewModel : BaseViewModel
{
    /// <summary>
    /// Numero massimo di indirizzi in copia nascosta per singolo messaggio.
    /// Oltre questa soglia la lista viene spezzata in più messaggi.
    /// </summary>
    public const int MaxDestinatariPerMessaggio = 100;

    public GruppoDestinatari? Gruppo { get; set; }
    public string Titolo { get; set; } = string.Empty;
    public string Testo { get; set; } = string.Empty;

    public SendEmailViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf) : base(db, jS, lf)
    {
    }

    public void Pulisci()
    {
        Gruppo = null;
        Titolo = string.Empty;
        Testo = string.Empty;
    }

    /// <summary>
    /// Converte il testo inserito dall'utente in HTML: ogni riga viene escapata
    /// e gli a capo diventano &lt;br&gt;. L'HTML scritto dall'utente non viene interpretato.
    /// </summary>
    public static string BuildCorpoHtml(string? testo)
    {
        if (string.IsNullOrEmpty(testo))
        {
            return string.Empty;
        }

        var righe = testo.Replace("\r\n", "\n").Replace("\r", "\n").Split('\n');
        return string.Join("<br>", righe.Select(riga => HtmlEncoder.Default.Encode(riga)));
    }
}
```

- [ ] **Step 4: Eseguire i test e verificare che passino**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: 4 test PASS.

- [ ] **Step 5: Commit**

```bash
git add Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs Ivf.Pinfoa.Test/SendEmailViewModelTests.cs
git commit -m "$(cat <<'EOF'
feat: scheletro del SendEmailViewModel

Enum dei gruppi destinatari, riepilogo di invio e conversione del testo
in HTML con escape e a capo preservati.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

### Task 3: Messaggi per il gruppo Enti Formatori

Un messaggio per ente attivo: referente in TO, sede operativa in CC, utenti collegati in BCC.

**Files:**
- Modify: `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs`
- Modify (test): `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`

**Interfaces:**
- Consumes: `SmtpSettings`, `RiepilogoInvio`, `GruppoDestinatari`, `SendEmailTestData`, `DatabaseUtils.COD_STATO_ISCRITTO`.
- Produces: `public async Task<(List<MimeMessage> Messaggi, RiepilogoInvio Riepilogo)> BuildMessagesAsync(GruppoDestinatari gruppo, string titolo, string testo, SmtpSettings settings)` — in questo task gestisce solo `GruppoDestinatari.EntiFormatori`; gli altri due valori restituiscono lista vuota finché non arriva il Task 4.

- [ ] **Step 1: Scrivere i test del gruppo Enti Formatori**

Aggiungi in `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs` (servono gli `using Ivf.Pinfoa.Web.Utility;` e `using MimeKit;` in testa al file):

```csharp
    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ReferenteInToSedeOperativaInCcUtentiInBcc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var ente = SendEmailTestData.SeedEnte(db, "Ente Alfa", "referente@alfa.it", "uo@alfa.it");
        var utente = SendEmailTestData.SeedUtente(db, "utente@alfa.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, utente);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        var messaggio = Assert.Single(messaggi);
        Assert.Equal("referente@alfa.it", Assert.Single(messaggio.To.Mailboxes).Address);
        Assert.Equal("uo@alfa.it", Assert.Single(messaggio.Cc.Mailboxes).Address);
        Assert.Equal("utente@alfa.it", Assert.Single(messaggio.Bcc.Mailboxes).Address);
        Assert.Equal("Oggetto", messaggio.Subject);
        Assert.Equal(1, riepilogo.MessaggiTotali);
        Assert.Equal(3, riepilogo.DestinatariTotali);
        Assert.Empty(riepilogo.EntiScartati);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ScartaEnteSenzaReferenteEProsegue()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Senza Referente", emailRefSegr: "   ");
        SendEmailTestData.SeedEnte(db, "Ente Beta", "referente@beta.it");
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Single(messaggi);
        Assert.Equal("Ente Senza Referente", Assert.Single(riepilogo.EntiScartati));
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_SenzaSedeOperativaNonMetteNullaInCc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Gamma", "referente@gamma.it", emailSop: null);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(Assert.Single(messaggi).Cc.Mailboxes);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_EscludeUtentiNonAttiviONonIscritti()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var ente = SendEmailTestData.SeedEnte(db, "Ente Delta", "referente@delta.it");
        var attivo = SendEmailTestData.SeedUtente(db, "buono@delta.it", RoleUtils.ROLE_ENTE_FORMATORE);
        var disattivo = SendEmailTestData.SeedUtente(db, "disattivo@delta.it", RoleUtils.ROLE_ENTE_FORMATORE, attivo: false);
        var nonIscritto = SendEmailTestData.SeedUtente(db, "parziale@delta.it", RoleUtils.ROLE_ENTE_FORMATORE, statoIscrizione: 1);
        var senzaEmail = SendEmailTestData.SeedUtente(db, null, RoleUtils.ROLE_ENTE_FORMATORE);
        var racDisattivo = SendEmailTestData.SeedUtente(db, "staccato@delta.it", RoleUtils.ROLE_ENTE_FORMATORE);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, attivo);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, disattivo);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, nonIscritto);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, senzaEmail);
        SendEmailTestData.CollegaUtenteAEnte(db, ente, racDisattivo, racAttivo: false);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("buono@delta.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_EscludeEntiNonAttivi()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Chiuso", "referente@chiuso.it", attivo: false);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Empty(riepilogo.EntiScartati);
        Assert.Equal(0, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_EntiFormatori_ScartaEnteConIndirizzoReferenteMalformato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedEnte(db, "Ente Storto", "non-un-indirizzo");
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiFormatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Equal("Ente Storto", Assert.Single(riepilogo.EntiScartati));
    }
```

- [ ] **Step 2: Eseguire i test e verificare che falliscano**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: errore di compilazione — `BuildMessagesAsync` non esiste.

- [ ] **Step 3: Implementare BuildMessagesAsync per gli Enti Formatori**

In `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs` aggiungi gli using mancanti in testa al file:

```csharp
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Microsoft.EntityFrameworkCore;
using MimeKit;
```

e questi membri nella classe:

```csharp
    /// <summary>
    /// Costruisce i messaggi per il gruppo scelto senza inviarli.
    /// Non apre alcuna connessione: tutta la logica di selezione dei destinatari sta qui.
    /// </summary>
    public async Task<(List<MimeMessage> Messaggi, RiepilogoInvio Riepilogo)> BuildMessagesAsync(
        GruppoDestinatari gruppo, string titolo, string testo, SmtpSettings settings)
    {
        var riepilogo = new RiepilogoInvio();
        var corpoHtml = BuildCorpoHtml(testo);

        var messaggi = gruppo switch
        {
            GruppoDestinatari.EntiFormatori => await BuildMessaggiEntiFormatoriAsync(titolo, corpoHtml, settings, riepilogo),
            _ => new List<MimeMessage>()
        };

        riepilogo.MessaggiTotali = messaggi.Count;
        riepilogo.DestinatariTotali = messaggi
            .SelectMany(m => m.To.Mailboxes.Concat(m.Cc.Mailboxes).Concat(m.Bcc.Mailboxes))
            .Select(mb => mb.Address)
            .Where(indirizzo => !string.Equals(indirizzo, settings.SenderAddress, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();

        return (messaggi, riepilogo);
    }

    private async Task<List<MimeMessage>> BuildMessaggiEntiFormatoriAsync(
        string titolo, string corpoHtml, SmtpSettings settings, RiepilogoInvio riepilogo)
    {
        var enti = await _dbContext.DatiEnteFormatore.AsNoTracking()
            .Include(e => e.RacUserEntiFormatori)
            .ThenInclude(r => r.User)
            .Where(e => e.Attivo)
            .ToListAsync();

        var messaggi = new List<MimeMessage>();

        foreach (var ente in enti)
        {
            var messaggio = CreateMessage(settings, titolo, corpoHtml);

            if (!TryAddAddress(messaggio.To, ente.EmailRefSegr))
            {
                var descrizione = string.IsNullOrWhiteSpace(ente.RagioneSociale)
                    ? $"Ente {ente.IdEnteFormatore}"
                    : ente.RagioneSociale;
                riepilogo.EntiScartati.Add(descrizione);
                _logger.LogWarning("Ente formatore senza referente valido, scartato: {Ente}", descrizione);
                continue;
            }

            TryAddAddress(messaggio.Cc, ente.EmailSop);

            var utenti = (ente.RacUserEntiFormatori ?? new List<RacUserEntiFormatori>())
                .Where(r => r.Attivo
                            && r.User != null
                            && r.User.Attivo
                            && r.User.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO
                            && !string.IsNullOrWhiteSpace(r.User.Email))
                .Select(r => r.User.Email!.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase);

            foreach (var email in utenti)
            {
                TryAddAddress(messaggio.Bcc, email);
            }

            messaggi.Add(messaggio);
        }

        return messaggi;
    }

    private static MimeMessage CreateMessage(SmtpSettings settings, string titolo, string corpoHtml)
    {
        var messaggio = new MimeMessage();
        messaggio.From.Add(new MailboxAddress(settings.SenderName, settings.SenderAddress));
        messaggio.Subject = titolo;
        messaggio.Body = new TextPart("html") { Text = corpoHtml };
        return messaggio;
    }

    /// <summary>
    /// Aggiunge l'indirizzo alla lista se valorizzato e formalmente valido.
    /// Un indirizzo malformato viene scartato e loggato, senza interrompere il batch.
    /// </summary>
    private bool TryAddAddress(InternetAddressList lista, string? indirizzo)
    {
        if (string.IsNullOrWhiteSpace(indirizzo))
        {
            return false;
        }

        try
        {
            lista.Add(MailboxAddress.Parse(indirizzo.Trim()));
            return true;
        }
        catch (ParseException)
        {
            _logger.LogWarning("Indirizzo email non valido scartato: {Indirizzo}", indirizzo);
            return false;
        }
    }
```

- [ ] **Step 4: Eseguire i test e verificare che passino**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: 10 test PASS.

- [ ] **Step 5: Commit**

```bash
git add Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs Ivf.Pinfoa.Test/SendEmailViewModelTests.cs
git commit -m "$(cat <<'EOF'
feat: messaggi per il gruppo Enti Formatori

Un messaggio per ente attivo: referente in TO, sede operativa in CC,
utenti collegati attivi e iscritti in BCC. Gli enti senza referente
valido vengono scartati e contati nel riepilogo.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

### Task 4: Messaggi per Enti Validatori e Consultatori

Un solo messaggio con tutti gli utenti in BCC, spezzato a blocchi da 100.

**Files:**
- Modify: `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs`
- Modify (test): `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`

**Interfaces:**
- Consumes: quanto prodotto dal Task 3 (`BuildMessagesAsync`, `CreateMessage`, `TryAddAddress`).
- Produces: `BuildMessagesAsync` completo su tutti e tre i valori di `GruppoDestinatari`.

- [ ] **Step 1: Scrivere i test dei due gruppi per ruolo**

Aggiungi in `Ivf.Pinfoa.Test/SendEmailViewModelTests.cs`:

```csharp
    [Fact]
    public async Task BuildMessagesAsync_EntiValidatori_UnSoloMessaggioConTuttiInBcc()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "val1@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        SendEmailTestData.SeedUtente(db, "val2@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        SendEmailTestData.SeedUtente(db, "referente@test.it", RoleUtils.ROLE_REFERENTE);
        SendEmailTestData.SeedUtente(db, "consultatore@test.it", RoleUtils.ROLE_CONSULTATORE);
        var settings = SendEmailTestData.CreateSmtpSettings();
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiValidatori, "Oggetto", "Testo", settings);

        var messaggio = Assert.Single(messaggi);
        Assert.Equal(settings.SenderAddress, Assert.Single(messaggio.To.Mailboxes).Address);
        var bcc = messaggio.Bcc.Mailboxes.Select(m => m.Address).OrderBy(a => a).ToList();
        Assert.Equal(new[] { "val1@test.it", "val2@test.it" }, bcc);
        Assert.Equal(2, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_Consultatori_PrendeSoloIlRuoloConsultatore()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "cons1@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "val1@test.it", RoleUtils.ROLE_ENTE_VALIDATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("cons1@test.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_EscludeUtentiNonAttiviONonIscritti()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "buono@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "disattivo@test.it", RoleUtils.ROLE_CONSULTATORE, attivo: false);
        SendEmailTestData.SeedUtente(db, "parziale@test.it", RoleUtils.ROLE_CONSULTATORE, statoIscrizione: 1);
        SendEmailTestData.SeedUtente(db, null, RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal("buono@test.it", Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes).Address);
    }

    [Fact]
    public async Task BuildMessagesAsync_DeduplicaGliIndirizziIgnorandoMaiuscole()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "doppio@test.it", RoleUtils.ROLE_CONSULTATORE);
        SendEmailTestData.SeedUtente(db, "DOPPIO@test.it", RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Single(Assert.Single(messaggi).Bcc.Mailboxes);
        Assert.Equal(1, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_SpezzaLaListaOltreLaSoglia()
    {
        using var db = SendEmailTestData.CreateDbContext();
        for (var i = 0; i < SendEmailViewModel.MaxDestinatariPerMessaggio + 5; i++)
        {
            SendEmailTestData.SeedUtente(db, $"cons{i}@test.it", RoleUtils.ROLE_CONSULTATORE);
        }
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Equal(2, messaggi.Count);
        Assert.Equal(SendEmailViewModel.MaxDestinatariPerMessaggio, messaggi[0].Bcc.Mailboxes.Count());
        Assert.Equal(5, messaggi[1].Bcc.Mailboxes.Count());
        Assert.Equal(SendEmailViewModel.MaxDestinatariPerMessaggio + 5, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_NessunDestinatarioRestituisceListaVuota()
    {
        using var db = SendEmailTestData.CreateDbContext();
        var viewModel = CreateViewModel(db);

        var (messaggi, riepilogo) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.EntiValidatori, "Oggetto", "Testo", SendEmailTestData.CreateSmtpSettings());

        Assert.Empty(messaggi);
        Assert.Equal(0, riepilogo.MessaggiTotali);
        Assert.Equal(0, riepilogo.DestinatariTotali);
    }

    [Fact]
    public async Task BuildMessagesAsync_IlCorpoDelMessaggioEQuelloGenerato()
    {
        using var db = SendEmailTestData.CreateDbContext();
        SendEmailTestData.SeedUtente(db, "cons@test.it", RoleUtils.ROLE_CONSULTATORE);
        var viewModel = CreateViewModel(db);

        var (messaggi, _) = await viewModel.BuildMessagesAsync(
            GruppoDestinatari.Consultatori, "Oggetto", "<b>ciao</b>\nmondo", SendEmailTestData.CreateSmtpSettings());

        var corpo = Assert.IsType<TextPart>(Assert.Single(messaggi).Body);
        Assert.Equal("&lt;b&gt;ciao&lt;/b&gt;<br>mondo", corpo.Text);
    }
```

- [ ] **Step 2: Eseguire i test e verificare che falliscano**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: FAIL — i gruppi `EntiValidatori` e `Consultatori` restituiscono ancora liste vuote.

- [ ] **Step 3: Implementare i due gruppi per ruolo**

In `Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs` aggiungi `using Ivf.Pinfoa.Web.Utility;` in testa al file, sostituisci lo `switch` dentro `BuildMessagesAsync` con:

```csharp
        var messaggi = gruppo switch
        {
            GruppoDestinatari.EntiFormatori => await BuildMessaggiEntiFormatoriAsync(titolo, corpoHtml, settings, riepilogo),
            GruppoDestinatari.EntiValidatori => await BuildMessaggiPerRuoloAsync(RoleUtils.ROLE_ENTE_VALIDATORE, titolo, corpoHtml, settings),
            GruppoDestinatari.Consultatori => await BuildMessaggiPerRuoloAsync(RoleUtils.ROLE_CONSULTATORE, titolo, corpoHtml, settings),
            _ => new List<MimeMessage>()
        };
```

e aggiungi il metodo:

```csharp
    /// <summary>
    /// Un messaggio con tutti gli utenti del ruolo in copia nascosta, spezzato
    /// in blocchi da MaxDestinatariPerMessaggio indirizzi.
    /// </summary>
    private async Task<List<MimeMessage>> BuildMessaggiPerRuoloAsync(
        string ruoloNormalizzato, string titolo, string corpoHtml, SmtpSettings settings)
    {
        var indirizzi = await _dbContext.Users.AsNoTracking()
            .Where(u => u.Attivo
                        && u.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO
                        && u.Email != null && u.Email != ""
                        && u.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim() == ruoloNormalizzato))
            .Select(u => u.Email!)
            .ToListAsync();

        var distinti = indirizzi
            .Select(e => e.Trim())
            .Where(e => e.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var messaggi = new List<MimeMessage>();

        for (var i = 0; i < distinti.Count; i += MaxDestinatariPerMessaggio)
        {
            var blocco = distinti.Skip(i).Take(MaxDestinatariPerMessaggio).ToList();
            var messaggio = CreateMessage(settings, titolo, corpoHtml);
            messaggio.To.Add(new MailboxAddress(settings.SenderName, settings.SenderAddress));

            var aggiunti = blocco.Count(email => TryAddAddress(messaggio.Bcc, email));
            if (aggiunti > 0)
            {
                messaggi.Add(messaggio);
            }
        }

        return messaggi;
    }
```

- [ ] **Step 4: Eseguire i test e verificare che passino**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj --filter SendEmailViewModelTests`
Expected: 17 test PASS.

- [ ] **Step 5: Rieseguire l'intera suite**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj`
Expected: tutti PASS.

- [ ] **Step 6: Commit**

```bash
git add Ivf.Pinfoa.Web/ViewModels/SendEmailViewModel.cs Ivf.Pinfoa.Test/SendEmailViewModelTests.cs
git commit -m "$(cat <<'EOF'
feat: messaggi per Enti Validatori e Consultatori

Un messaggio con tutti gli utenti del ruolo in copia nascosta, indirizzi
deduplicati e lista spezzata in blocchi da 100 destinatari.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

### Task 5: Pagina /sendEmail

Form Radzen, guardia di ruolo, conferma con conteggio, invio e riepilogo.

**Files:**
- Create: `Ivf.Pinfoa.Web/Pages/SendEmail.razor`
- Create: `Ivf.Pinfoa.Web/Pages/SendEmail.razor.cs`
- Modify: `Ivf.Pinfoa.Web/Program.cs` (dopo la riga 105, `AddScoped<SearchPortFolioFormativoViewModel>()`)

**Interfaces:**
- Consumes: `SendEmailViewModel`, `GruppoDestinatari`, `RiepilogoInvio`, `BaseViewModel.GetSmtpSettings()`, `BaseViewModel.SendMessagesAsync(...)`, `DtoUser.GetRole(ClaimsPrincipal)`, `RoleUtils`.
- Produces: rotta `/sendEmail`.

- [ ] **Step 1: Registrare il ViewModel nella DI**

In `Ivf.Pinfoa.Web/Program.cs`, subito dopo `builder.Services.AddScoped<SearchPortFolioFormativoViewModel>();` (riga 105):

```csharp
        builder.Services.AddScoped<SendEmailViewModel>();
```

- [ ] **Step 2: Creare il markup della pagina**

Crea `Ivf.Pinfoa.Web/Pages/SendEmail.razor`:

```razor
@page "/sendEmail"

@using Ivf.Pinfoa.Data.Model
@using Ivf.Pinfoa.Web.Shared
@using Ivf.Pinfoa.Web.Utility
@using Ivf.Pinfoa.Web.ViewModels
@using Microsoft.AspNetCore.Identity
@using SweetAlert.Blazor

@inject NavigationManager NavigationManager
@inject AuthenticationStateProvider AuthenticationStateProvider
@inject PinfoaDbContext dbContext
@inject ILoggerFactory LoggerFactory
@inject SweetAlertService SweetAlertService
@inject DialogService Dialog
@inject SendEmailViewModel ViewModel

<PageTitle>Invio Email</PageTitle>

<AuthorizeView>
    <Authorized>
        @if (accessoConsentito)
        {
            <div class="container-step">

                <div class="d-flex flex-row align-items-center justify-content-between gap-3">
                    <h2 class="mb-0">Invio Email</h2>
                </div>

                <RadzenTemplateForm TItem="SendEmailViewModel" Data="@ViewModel" Submit="@(async (SendEmailViewModel _) => await Invia())">
                    <RadzenCard Class="step-container">

                        <div class="row align-content-center">
                            <div class="col-md-6 mb-3">
                                <RadzenLabel Text="Gruppo da inviare" Component="DropDownGruppo" />
                                <RadzenDropDown @bind-Value="ViewModel.Gruppo" Data="@gruppi" Name="DropDownGruppo"
                                                TextProperty="Descrizione" ValueProperty="Valore"
                                                Placeholder="Seleziona gruppo" AllowClear="true" class="w-100" />
                                <RadzenRequiredValidator Component="DropDownGruppo" Text="Selezionare il gruppo destinatario" />
                            </div>
                        </div>

                        <div class="row align-content-center">
                            <div class="col-md-12 mb-3">
                                <RadzenLabel Text="Titolo Email" Component="TitoloEmail" />
                                <RadzenTextBox @bind-Value="ViewModel.Titolo" Name="TitoloEmail" MaxLength="100" class="w-100" />
                                <RadzenRequiredValidator Component="TitoloEmail" Text="Inserire il titolo dell'email" />
                                <RadzenLengthValidator Component="TitoloEmail" Max="100" Text="Il titolo non può superare i 100 caratteri" />
                            </div>
                        </div>

                        <div class="row align-content-center">
                            <div class="col-md-12 mb-3">
                                <RadzenLabel Text="Testo Email" Component="TestoEmail" />
                                <RadzenTextArea @bind-Value="ViewModel.Testo" Name="TestoEmail" MaxLength="255" Rows="6" class="w-100" />
                                <div class="text-muted small">@(ViewModel.Testo?.Length ?? 0)/255</div>
                                <RadzenRequiredValidator Component="TestoEmail" Text="Inserire il testo dell'email" />
                                <RadzenLengthValidator Component="TestoEmail" Max="255" Text="Il testo non può superare i 255 caratteri" />
                            </div>
                        </div>

                        <div class="button-container">
                            <div class="d-flex justify-content-end gap-2" style="margin-top: 40px;">
                                <RadzenButton ButtonStyle="ButtonStyle.Light" ButtonType="ButtonType.Button"
                                              Text="Cancella" Click="@(() => Cancella())" Disabled="@invioInCorso" />
                                <RadzenButton ButtonStyle="ButtonStyle.Primary" ButtonType="ButtonType.Submit"
                                              Text="Invia" Disabled="@invioInCorso" />
                            </div>
                        </div>

                    </RadzenCard>
                </RadzenTemplateForm>

            </div>
        }
    </Authorized>
</AuthorizeView>
```

- [ ] **Step 3: Creare il code-behind**

Crea `Ivf.Pinfoa.Web/Pages/SendEmail.razor.cs`:

```csharp
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Shared;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Web.ViewModels;
using Microsoft.AspNetCore.Components;
using Radzen;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.Pages
{
    public partial class SendEmail
    {
        [CascadingParameter] public MainLayout mainLayout { get; set; }

        private bool accessoConsentito;
        private bool invioInCorso;
        private string utenteCorrente = string.Empty;

        private record GruppoOption(GruppoDestinatari Valore, string Descrizione);

        private readonly List<GruppoOption> gruppi = new()
        {
            new GruppoOption(GruppoDestinatari.EntiFormatori, "Enti Formatori"),
            new GruppoOption(GruppoDestinatari.EntiValidatori, "Enti Validatori"),
            new GruppoOption(GruppoDestinatari.Consultatori, "Consultatori")
        };

        protected override async Task OnInitializedAsync()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            utenteCorrente = authState.User.Identity?.Name ?? string.Empty;
            var dtoUser = new DtoUser(dbContext, LoggerFactory);
            var role = await dtoUser.GetRole(authState.User);

            accessoConsentito = RoleUtils.isAmministratore(role) || RoleUtils.isOperatoreIszler(role);

            if (!accessoConsentito)
            {
                NavigationManager.NavigateTo("/Home", true);
            }
        }

        private void Cancella()
        {
            ViewModel.Pulisci();
        }

        private async Task Invia()
        {
            if (ViewModel.Gruppo == null)
            {
                return;
            }

            var settings = ViewModel.GetSmtpSettings();
            if (settings == null)
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Invio Email",
                    Text = "Servizio email non configurato. Contattare l'assistenza.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var gruppo = ViewModel.Gruppo.Value;
            var descrizioneGruppo = gruppi.First(g => g.Valore == gruppo).Descrizione;

            var (messaggi, riepilogo) = await ViewModel.BuildMessagesAsync(
                gruppo, ViewModel.Titolo, ViewModel.Testo, settings);

            if (messaggi.Count == 0)
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Invio Email",
                    Text = $"Nessun destinatario trovato per il gruppo {descrizioneGruppo}.",
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var conferma = await Dialog.Confirm(
                $"Stai per inviare l'email a {riepilogo.DestinatariTotali} destinatari del gruppo {descrizioneGruppo}. Procedere?",
                "Invio Email",
                new ConfirmOptions { OkButtonText = "Si", CancelButtonText = "No" });

            if (conferma != true)
            {
                return;
            }

            var logger = LoggerFactory.CreateLogger<SendEmail>();
            logger.LogInformation(
                "Invio email massivo avviato da {Utente} - gruppo {Gruppo} - destinatari {Destinatari} - messaggi {Messaggi} - titolo {Titolo}",
                utenteCorrente, descrizioneGruppo, riepilogo.DestinatariTotali, riepilogo.MessaggiTotali, ViewModel.Titolo);

            invioInCorso = true;
            mainLayout?.ToggleLoading(true);

            try
            {
                var (inviate, fallite) = await ViewModel.SendMessagesAsync(settings, messaggi);
                riepilogo.Inviate = inviate;
                riepilogo.Fallite = fallite;
            }
            finally
            {
                invioInCorso = false;
                mainLayout?.ToggleLoading(false);
            }

            logger.LogInformation(
                "Invio email massivo concluso - gruppo {Gruppo} - inviate {Inviate} - fallite {Fallite} - enti scartati {Scartati}",
                descrizioneGruppo, riepilogo.Inviate, riepilogo.Fallite, riepilogo.EntiScartati.Count);

            var righe = new List<string>
            {
                $"Email inviate: {riepilogo.Inviate}",
                $"Email non inviate: {riepilogo.Fallite}"
            };

            if (riepilogo.EntiScartati.Count > 0)
            {
                righe.Add($"Enti senza referente, esclusi: {riepilogo.EntiScartati.Count}");
            }

            await SweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Invio Email",
                Text = string.Join(" - ", righe),
                DangerMode = riepilogo.Fallite > 0,
                Button = new { Text = "Chiudi" }
            });

            if (riepilogo.Fallite == 0)
            {
                ViewModel.Pulisci();
            }
        }
    }
}
```

- [ ] **Step 4: Compilare**

Run: `dotnet build Pinfoa.sln`
Expected: `Errori: 0`.

- [ ] **Step 5: Verificare a mano che la pagina risponda**

Run: `dotnet run --project Ivf.Pinfoa.Web`
Apri `https://localhost:<porta>/sendEmail` con un utente Amministratore: il form compare con i tre campi e i due pulsanti. Ripeti con un utente Consultatore: la pagina rimanda a `/Home`.
Ferma l'applicazione con Ctrl+C.

- [ ] **Step 6: Commit**

```bash
git add Ivf.Pinfoa.Web/Pages/SendEmail.razor Ivf.Pinfoa.Web/Pages/SendEmail.razor.cs Ivf.Pinfoa.Web/Program.cs
git commit -m "$(cat <<'EOF'
feat: pagina di invio email massivo

Form con gruppo, titolo e testo, guardia sui ruoli Amministratore e
Operatore IZSLER, conferma con il conteggio dei destinatari e riepilogo
finale dell'invio.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

### Task 6: Voce di menu e link utile

Rende raggiungibile la pagina da menu e home.

**Files:**
- Modify: `Ivf.Pinfoa.Web/Shared/MainLayout.razor` (dopo la chiusura del blocco `OPERAZIONI`, riga 99)
- Modify: `Ivf.Pinfoa.Web/Pages/Home.razor` (lista dei link utili, riga 31 e seguenti)

**Interfaces:**
- Consumes: rotta `/sendEmail` (Task 5), flag `isAmministratore` / `isOperatoreIzsler` di `MainLayout`.
- Produces: nessuna API nuova.

- [ ] **Step 1: Aggiungere la voce di menu**

In `Ivf.Pinfoa.Web/Shared/MainLayout.razor`, subito **dopo** la chiusura del `RadzenMenuItem Text="OPERAZIONI"` e la sua `}` di chiusura (riga 99), ancora **dentro** il `RadzenMenuItem Text="MENU"`:

```razor
                                    @if (isAmministratore || isOperatoreIzsler)
                                    {
                                        <RadzenMenuItem Text="AMMINISTRAZIONE" Icon="admin_panel_settings">
                                            <RadzenMenuItem Text="Invio Email" Click="@(async () => await linkWithLoading("sendEmail"))" Icon="mail"></RadzenMenuItem>
                                        </RadzenMenuItem>
                                    }
```

- [ ] **Step 2: Aggiungere il link utile in home**

In `Ivf.Pinfoa.Web/Pages/Home.razor`, dentro `<ul class="w-100" style="max-width: 500px">`, subito **prima** del blocco `@if (mainLayout.isConsultatore)`:

```razor
                        @if (mainLayout.isOperatoreIzsler)
                        {
                            <a onclick="@(async () => await LinkWithLoading("/sendEmail",string.Empty))" style="cursor: pointer">
                                <li class="d-flex flex-row justify-content-between container-link bg-tertiary mb-3">
                                    <div class="fw-bold">Invio Email</div>
                                    <span class="material-symbols-outlined">
                                        east
                                    </span>
                                </li>
                            </a>
                        }
```

- [ ] **Step 3: Compilare**

Run: `dotnet build Pinfoa.sln`
Expected: `Errori: 0`.

- [ ] **Step 4: Verificare a mano menu e link**

Run: `dotnet run --project Ivf.Pinfoa.Web`
- Con utente Amministratore: `MENU → AMMINISTRAZIONE → Invio Email` porta a `/sendEmail`.
- Con utente Operatore IZSLER: stessa voce di menu, più il link "Invio Email" fra i link utili in home.
- Con utente Ente Formatore: nessuna voce `AMMINISTRAZIONE`, nessun link utile.
Ferma l'applicazione con Ctrl+C.

- [ ] **Step 5: Eseguire l'intera suite di test**

Run: `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj`
Expected: tutti PASS.

- [ ] **Step 6: Commit**

```bash
git add Ivf.Pinfoa.Web/Shared/MainLayout.razor Ivf.Pinfoa.Web/Pages/Home.razor
git commit -m "$(cat <<'EOF'
feat: voce di menu AMMINISTRAZIONE e link utile Invio Email

La voce compare ad Amministratori e Operatori IZSLER; il link fra quelli
utili in home solo al profilo Operatore.

Co-Authored-By: Claude Opus 5 (1M context) <noreply@anthropic.com>
EOF
)"
```

---

## Verifica finale

- [ ] `dotnet build Pinfoa.sln` → `Errori: 0`
- [ ] `dotnet test Ivf.Pinfoa.Test/Ivf.Pinfoa.Test.csproj` → tutti i test PASS
- [ ] Prova end-to-end su ambiente di collaudo: invio reale a ciascuno dei tre gruppi, con verifica che l'email arrivi al referente dell'ente formatore, che la UO operativa sia in copia e che gli altri destinatari non siano visibili
