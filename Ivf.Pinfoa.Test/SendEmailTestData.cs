using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace Ivf.Pinfoa.Test;

public static class SendEmailTestData
{
    /// <summary>
    /// Configurazione minima per i ViewModel. Con <paramref name="cartellaProva"/> valorizzata
    /// attiva la modalità di prova (nessun invio, messaggi salvati su file).
    /// </summary>
    public static IConfiguration CreateConfiguration(string? cartellaProva = null)
        => new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                [Constants.EmailPickupDirectory] = cartellaProva
            })
            .Build();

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
            Email = email ?? string.Empty,
            CodiceFiscale = "RSSMRA80A01F205X",
            Nome = "Mario",
            Cognome = "Rossi",
            LuogoNascita = "Milano",
            Cittadinanza = "ITA",
            Nazionalita = "ITA",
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
            Attivo = attivo,
            IndirizzoSedeLegale = null!,
            IndirizzoSedeOperativa = null!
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
