using System.Data;
using System.Text.Json;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Utility;

/// <summary>
/// Caricamento dei dati iniziali per una nuova installazione (riuso).
/// Si attiva con <c>Seed:Enabled = true</c> e viene eseguito all'avvio, dopo le migrazioni.
/// Ogni passo è idempotente: se il dato esiste già non viene toccato, quindi si può lasciare attivo.
///
/// Passi:
/// <list type="number">
/// <item>script SQL della cartella <c>Seed/</c> in ordine alfabetico (ruoli, norme, dizionari, comuni);</item>
/// <item>riga SMTP in DZ_ENDPOINT da <c>Seed:Smtp:*</c>, se assente;</item>
/// <item>chiave dei batch (DZ_CLASSIFICATION APIKEYBATC) da <c>Seed:BatchApiKey</c>, se assente;</item>
/// <item>primo amministratore da <c>Seed:AdminEmail</c> / <c>Seed:AdminPassword</c>, se non esiste nessun amministratore.</item>
/// </list>
/// </summary>
public static class DatabaseSeeder
{
    private const string CartellaSeed = "Seed";
    private const string UtenteSeed = "SEED";

    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        if (!configuration.GetValue<bool>("Seed:Enabled"))
        {
            return;
        }

        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<PinfoaDbContext>();

        await EseguiScriptSqlAsync(db);
        await SeedSmtpAsync(db, configuration);
        await SeedChiaveBatchAsync(db, configuration);
        await SeedAmministratoreAsync(db, scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>(), configuration);
    }

    private static async Task EseguiScriptSqlAsync(PinfoaDbContext db)
    {
        var cartella = Path.Combine(AppContext.BaseDirectory, CartellaSeed);
        if (!Directory.Exists(cartella))
        {
            LogHelper.Warning("Seed", $"Cartella {cartella} non trovata, nessuno script eseguito.");
            return;
        }

        // ADO.NET diretto: gli script contengono template email con segnaposto {NOME}
        // che ExecuteSqlRaw interpreterebbe come parametri di formato.
        var connessione = db.Database.GetDbConnection();
        if (connessione.State != ConnectionState.Open)
        {
            await connessione.OpenAsync();
        }

        foreach (var file in Directory.GetFiles(cartella, "*.sql").OrderBy(f => f, StringComparer.Ordinal))
        {
            await using var comando = connessione.CreateCommand();
            comando.CommandText = await File.ReadAllTextAsync(file);
            comando.CommandTimeout = 300;
            await comando.ExecuteNonQueryAsync();
            LogHelper.Info("Seed", $"Eseguito {Path.GetFileName(file)}");
        }
    }

    private static async Task SeedSmtpAsync(PinfoaDbContext db, IConfiguration configuration)
    {
        var host = configuration["Seed:Smtp:Host"];
        if (string.IsNullOrWhiteSpace(host) || await db.DzEndpoint.AnyAsync(e => e.Codice == "SMTP"))
        {
            return;
        }

        var mittente = JsonSerializer.Serialize(new
        {
            Name = configuration["Seed:Smtp:FromName"] ?? "PINFOA",
            Address = configuration["Seed:Smtp:FromAddress"] ?? "noreply@example.org"
        });

        db.DzEndpoint.Add(new DzEndpoint
        {
            Codice = "SMTP",
            Endpoint = host,
            Tns = configuration["Seed:Smtp:Port"] ?? "25",
            Username = configuration["Seed:Smtp:Username"],
            Password = configuration["Seed:Smtp:Password"],
            Key = string.Empty,
            Note = mittente,
            Attivo = true,
            DtInsertimento = DateTime.Now,
            UtenteUltimoAggiornamento = UtenteSeed
        });
        await db.SaveChangesAsync();
        LogHelper.Info("Seed", $"Configurato SMTP {host}");
    }

    private static async Task SeedChiaveBatchAsync(PinfoaDbContext db, IConfiguration configuration)
    {
        var chiave = configuration["Seed:BatchApiKey"];
        if (string.IsNullOrWhiteSpace(chiave) || await db.DzClassification.AnyAsync(d => d.Codice == ApiKeyUtils.CODICE_APIKEY_BATCH))
        {
            return;
        }

        db.DzClassification.Add(new DzClassification
        {
            Codice = ApiKeyUtils.CODICE_APIKEY_BATCH,
            Val3 = chiave,
            Ordine = 1,
            Note = "Chiave dei batch /batch/*",
            Attivo = true,
            DtInsertimento = DateTime.Now,
            UtenteUltimoAggiornamento = UtenteSeed
        });
        await db.SaveChangesAsync();
        LogHelper.Info("Seed", "Configurata la chiave dei batch");
    }

    private static async Task SeedAmministratoreAsync(PinfoaDbContext db, UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        var email = configuration["Seed:AdminEmail"]?.Trim().ToLower();
        var password = configuration["Seed:AdminPassword"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var ruolo = await db.Roles.FirstOrDefaultAsync(r => r.NormalizedName == RoleUtils.ROLE_AMMINISTRATORE);
        if (ruolo == null)
        {
            LogHelper.Warning("Seed", "Ruolo AMMINISTRATORE assente: amministratore non creato.");
            return;
        }

        if (await db.UserRoles.AnyAsync(ur => ur.RoleId == ruolo.Id))
        {
            return;
        }

        var utente = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            Nome = configuration["Seed:AdminNome"] ?? "Amministratore",
            Cognome = configuration["Seed:AdminCognome"] ?? "Piattaforma",
            // Codice fiscale fittizio: l'amministratore iniziale accede con email e password, non con SPID
            CodiceFiscale = configuration["Seed:AdminCodiceFiscale"] ?? "AMMINISTRATORE00",
            DataNascita = new DateTime(1970, 1, 1),
            LuogoNascita = "N/D",
            Cittadinanza = "ITA",
            Nazionalita = "ITA",
            CodiceStatoIscrizione = DatabaseUtils.COD_STATO_ISCRITTO,
            DtAccettazionePrivacy = DateTime.Now,
            Attivo = true,
            DtInsertimento = DateTime.Now,
            UtenteUltimoAggiornamento = UtenteSeed
        };

        var esito = await userManager.CreateAsync(utente, password);
        if (!esito.Succeeded)
        {
            LogHelper.Warning("Seed", "Amministratore non creato: " + string.Join("; ", esito.Errors.Select(e => e.Description)));
            return;
        }

        db.UserRoles.Add(new ApplicationUserRole { UserId = utente.Id, RoleId = ruolo.Id });
        await db.SaveChangesAsync();
        LogHelper.Info("Seed", "Creato l'amministratore iniziale");
    }
}
