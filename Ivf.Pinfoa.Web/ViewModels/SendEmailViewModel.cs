using System.Text.Encodings.Web;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using MimeKit;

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
    public List<string> IndirizziScartati { get; } = new();
    public int Inviate { get; set; }
    public int Fallite { get; set; }
    public int DestinatariNonRaggiunti { get; set; }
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

    public SendEmailViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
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
            GruppoDestinatari.EntiValidatori => await BuildMessaggiPerRuoloAsync(RoleUtils.ROLE_ENTE_VALIDATORE, titolo, corpoHtml, settings, riepilogo),
            GruppoDestinatari.Consultatori => await BuildMessaggiPerRuoloAsync(RoleUtils.ROLE_CONSULTATORE, titolo, corpoHtml, settings, riepilogo),
            _ => new List<MimeMessage>()
        };

        riepilogo.MessaggiTotali = messaggi.Count;
        riepilogo.DestinatariTotali = ContaDestinatari(messaggi, settings.SenderAddress);

        return (messaggi, riepilogo);
    }

    /// <summary>
    /// Conta i destinatari distinti (To+Cc+Bcc) di un insieme di messaggi, escludendo l'indirizzo
    /// di sistema usato come To "segnaposto" nei gruppi per ruolo. Usato sia per il riepilogo
    /// complessivo sia per sapere quanti destinatari erano coinvolti nei messaggi falliti.
    /// </summary>
    public static int ContaDestinatari(IEnumerable<MimeMessage> messaggi, string senderAddress)
    {
        return messaggi
            .SelectMany(m => m.To.Mailboxes.Concat(m.Cc.Mailboxes).Concat(m.Bcc.Mailboxes))
            .Select(mb => mb.Address)
            .Where(indirizzo => !string.Equals(indirizzo, senderAddress, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Count();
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

    /// <summary>
    /// Un messaggio con tutti gli utenti del ruolo in copia nascosta, spezzato
    /// in blocchi da MaxDestinatariPerMessaggio indirizzi.
    /// </summary>
    private async Task<List<MimeMessage>> BuildMessaggiPerRuoloAsync(
        string ruoloNormalizzato, string titolo, string corpoHtml, SmtpSettings settings, RiepilogoInvio riepilogo)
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

            var aggiunti = 0;
            foreach (var email in blocco)
            {
                if (TryAddAddress(messaggio.Bcc, email))
                {
                    aggiunti++;
                }
                else
                {
                    riepilogo.IndirizziScartati.Add(email);
                }
            }

            if (aggiunti > 0)
            {
                messaggi.Add(messaggio);
            }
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
    /// Opzioni di parsing che rifiutano indirizzi senza dominio (es. "non-un-indirizzo"),
    /// che MimeKit accetterebbe altrimenti con le opzioni predefinite.
    /// </summary>
    private static readonly ParserOptions StrictAddressParserOptions = new()
    {
        AllowAddressesWithoutDomain = false
    };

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
            lista.Add(MailboxAddress.Parse(StrictAddressParserOptions, indirizzo.Trim()));
            return true;
        }
        catch (ParseException)
        {
            _logger.LogWarning("Indirizzo email non valido scartato: {Indirizzo}", LogHelper.Maschera(indirizzo));
            return false;
        }
    }
}
