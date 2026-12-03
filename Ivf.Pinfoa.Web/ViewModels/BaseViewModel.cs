using System.Linq.Dynamic.Core;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;
using MimeKit;
using Newtonsoft.Json;
using Radzen;

namespace Ivf.Pinfoa.Web.ViewModels;

/// <summary>
/// Esito onesto di un invio massivo: Inviate + Fallite coincide sempre con il numero di messaggi
/// passati a <see cref="BaseViewModel.SendMessagesAsync"/>, in ogni scenario (connessione mai
/// stabilita, caduta a metà batch, invio completo). MessaggiFalliti riporta i messaggi non inviati,
/// così il chiamante può risalire a quanti destinatari erano coinvolti.
/// </summary>
public class EsitoInvioMessaggi
{
    public int Inviate { get; set; }
    public int Fallite { get; set; }
    public List<MimeMessage> MessaggiFalliti { get; } = new();

    /// <summary>
    /// Valorizzata solo in modalità di prova (appsettings <c>EmailPickupDirectory</c>): percorso della
    /// cartella in cui i messaggi sono stati salvati invece di essere inviati. Null = invio reale.
    /// </summary>
    public string? CartellaSalvataggio { get; set; }
}

public class BaseViewModel
{
    public PinfoaDbContext _dbContext;
    private readonly IJSRuntime _jS;
    public readonly LoggerFactory _loggerFactory;
    public readonly IConfiguration _configuration;
    public ILogger<BaseViewModel> _logger;
    
    public BaseViewModel(PinfoaDbContext dbContext, IJSRuntime jS, LoggerFactory loggerFactory, IConfiguration configuration)
    {
        _dbContext = dbContext;
        _jS = jS;
        _loggerFactory = loggerFactory;
        _configuration = configuration;
        _logger = _loggerFactory.CreateLogger<BaseViewModel>();
    }
    
    public List<dzGenericDTO> GetAllDzGeneric(DzType type, bool defaultValue = false)
    {
        try
        {
            var listRegioni = _dbContext.DzClassification
                .Where(r => r.Codice == type.ToString() && r.Attivo == true)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO() {Codice = x.Val1 ??  "", Valore = x.Val2 ??  ""}).ToList();
            
            if (defaultValue)
            {
                listRegioni.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            
            return listRegioni;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            var listRegioni = new List<dzGenericDTO>();
            if (defaultValue)
            {
                listRegioni.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listRegioni;
        }
    }

    public dzGenericDTO GetDzGeneric(DzType type, string id)
    {
        try
        {
            var listRegioni = _dbContext.DzClassification
                .Where(r => r.Codice == type.ToString() && r.Val1 == id && r.Attivo == true)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO() {Codice = x.Val1 ??  "", Valore = x.Val2 ??  ""})
                .SingleOrDefault();
            
            return listRegioni ?? new dzGenericDTO() {Codice = "", Valore = ""};
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return new dzGenericDTO()
            {
                Codice = "",
                Valore = "",
            };
        }
    }
    
    public static List<T> RemoveDuplicates<T>(List<T> listWithDuplicates)
    {
        var uniqueSet = new HashSet<T>(listWithDuplicates);
        var listWithoutDuplicates = new List<T>(uniqueSet);
        return listWithoutDuplicates;
    }
    
    public List<dzGenericDTO>? SearchRoles(bool defaultValue = false, string? currentUserRole = null)
    {
        try
        {
            var results = _dbContext.Roles
                .Where(r => r.Attivo
                    && (currentUserRole == null || !RoleUtils.isOperatoreIszler(currentUserRole) || r.NormalizedName != RoleUtils.ROLE_AMMINISTRATORE)
                )
                .Select(r => new dzGenericDTO()
                {
                    Codice = r.NormalizedName,
                    Valore = r.Name
                }).ToList();
            if (defaultValue)
            {
                results.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            var listRegioni = new List<dzGenericDTO>();
            if (defaultValue)
            {
                listRegioni.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listRegioni;
        }
    }
    
    public Task<List<dzGenericDTO>> GetProvince(string? regione = null)
    {
        IQueryable<ComuniProvince> province;
        if (regione != null)
        {
            province = _dbContext.ComuniProvince.AsNoTracking().Where(cp => cp.CodiceAreaPertinenza == regione);
        }
        else
        {
            province = _dbContext.ComuniProvince.AsNoTracking();
        }
        
        return Task.FromResult(province.Select(x => new dzGenericDTO() { Codice = x.CodiceProvincia, Valore = x.Provincia }).Distinct().OrderBy(x => x.Valore).ToList());
    }
    
    public Task<List<dzGenericDTO>> GetComuni(string codProvince)
    {
        var comuni = _dbContext.ComuniProvince.AsNoTracking().Where(cp => cp.CodiceProvincia == codProvince);
        return Task.FromResult(comuni.Select(x => new dzGenericDTO() { Codice = x.IdComuniProvince.ToString(), Valore = x.Comune }).OrderBy(x => x.Valore).ToList());
    }
    
    public List<dzGenericDTO> GetStatiAmmessi(bool all = true)
    {
        var listStatiEventi = GetAllDzGeneric(DzType.CODSTPRFOR, true);
        var listStatiEventiTemp = new List<dzGenericDTO>();
        foreach (var stato in listStatiEventi)
        {
            var statoTemp = stato;
            if (all)
            {
                if(!stato.Codice.Equals("1") && !stato.Codice.Equals("8"))
                {
                    listStatiEventiTemp.Add(statoTemp);
                }
            }
            else
            {
                if(!stato.Codice.Equals("8"))
                {
                    listStatiEventiTemp.Add(statoTemp);
                }
            }
        }
        return listStatiEventiTemp;
    }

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
    /// Modalità di prova: invece di aprire la connessione SMTP, salva ogni messaggio come file .eml
    /// nella cartella indicata da appsettings. Il file conserva To, Cc, Bcc e corpo così come sarebbero
    /// partiti, e si apre con un normale client di posta. Nessuna email lascia il server.
    /// Un percorso relativo è risolto rispetto alla cartella dell'applicazione.
    /// </summary>
    private async Task<EsitoInvioMessaggi> SalvaMessaggiSuCartellaAsync(IReadOnlyCollection<MimeMessage> lista, string cartella)
    {
        var percorso = Path.IsPathRooted(cartella) ? cartella : Path.Combine(AppContext.BaseDirectory, cartella);
        var esito = new EsitoInvioMessaggi { CartellaSalvataggio = percorso };

        try
        {
            Directory.CreateDirectory(percorso);
        }
        catch (Exception ex)
        {
            esito.Fallite = lista.Count;
            esito.MessaggiFalliti.AddRange(lista);
            _logger.LogError(ex, "Modalità di prova: impossibile creare la cartella {Cartella} : {message}", percorso, ex.Message);
            return esito;
        }

        _logger.LogWarning("Modalità di prova attiva ({Chiave}): {Totale} messaggi verranno salvati in {Cartella} e NON inviati",
            Constants.EmailPickupDirectory, lista.Count, percorso);

        var progressivo = 0;
        foreach (var messaggio in lista)
        {
            progressivo++;
            var file = Path.Combine(percorso, $"{DateTime.Now:yyyyMMdd-HHmmss}-{progressivo:D4}.eml");

            try
            {
                await messaggio.WriteToAsync(file);
                esito.Inviate++;
                _logger.LogInformation("Email salvata su file per {Destinatari} : {File}", DescriviDestinatari(messaggio), file);
            }
            catch (Exception ex)
            {
                esito.Fallite++;
                esito.MessaggiFalliti.Add(messaggio);
                _logger.LogError(ex, "Salvataggio su file fallito per {Destinatari} : {message}",
                    DescriviDestinatari(messaggio), ex.Message);
            }
        }

        return esito;
    }

    /// <summary>
    /// Elenca To e Bcc di un messaggio per i log (mai il testo/titolo). Il Bcc è incluso perché
    /// per i gruppi per ruolo è l'unico posto dove compaiono i destinatari reali (il To è l'indirizzo di sistema).
    /// </summary>
    private static string DescriviDestinatari(MimeMessage messaggio)
    {
        var indirizzi = messaggio.To.Mailboxes.Concat(messaggio.Bcc.Mailboxes).Select(m => m.Address);
        return string.Join(";", indirizzi);
    }

    /// <summary>
    /// Invia i messaggi riusando una sola connessione SMTP.
    /// Ogni messaggio ha il proprio try/catch: un destinatario rifiutato non ferma il batch.
    /// Il conteggio restituito è sempre coerente con il numero di messaggi passati: se la connessione
    /// non si stabilisce, o cade a metà, i messaggi non inviati sono conteggiati come falliti senza
    /// tentare ulteriori invii su un client non più connesso.
    /// </summary>
    public async Task<EsitoInvioMessaggi> SendMessagesAsync(SmtpSettings settings, IEnumerable<MimeMessage> messaggi)
    {
        var lista = messaggi as IReadOnlyCollection<MimeMessage> ?? messaggi.ToList();

        var cartellaProva = _configuration?.GetValue<string>(Constants.EmailPickupDirectory);
        if (!string.IsNullOrWhiteSpace(cartellaProva))
        {
            return await SalvaMessaggiSuCartellaAsync(lista, cartellaProva.Trim());
        }

        var esito = new EsitoInvioMessaggi();
        using var client = new SmtpClient();
        var connesso = false;

        try
        {
            await client.ConnectAsync(settings.Host, settings.Port, settings.SecureSocketOptions);
            // server SMTP senza autenticazione (es. relay interno o server di test): utente vuoto
            if (!string.IsNullOrEmpty(settings.Username))
            {
                await client.AuthenticateAsync(settings.Username, settings.Password);
            }
            connesso = true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore di connessione SMTP : {message}", ex.Message);
        }

        if (!connesso)
        {
            esito.Fallite = lista.Count;
            esito.MessaggiFalliti.AddRange(lista);
            return esito;
        }

        try
        {
            foreach (var messaggio in lista)
            {
                if (!client.IsConnected)
                {
                    esito.Fallite++;
                    esito.MessaggiFalliti.Add(messaggio);
                    _logger.LogError("Invio non tentato per connessione SMTP non più attiva verso {Destinatari}",
                        DescriviDestinatari(messaggio));
                    continue;
                }

                try
                {
                    await client.SendAsync(messaggio);
                    esito.Inviate++;
                    _logger.LogInformation("Email inviata a : {Destinatari}", DescriviDestinatari(messaggio));
                }
                catch (Exception ex)
                {
                    esito.Fallite++;
                    esito.MessaggiFalliti.Add(messaggio);
                    _logger.LogError(ex, "Invio fallito verso {Destinatari} : {message}",
                        DescriviDestinatari(messaggio), ex.Message);
                }
            }
        }
        finally
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync(true);
            }
        }

        return esito;
    }

    /// <summary>
    /// Segnaposto il cui valore è HTML costruito dal codice (non da input utente) e va inserito così com'è.
    /// Il contenuto variabile al loro interno deve essere già codificato da chi li costruisce.
    /// </summary>
    public static readonly IReadOnlySet<string> SegnapostoHtmlFidati = new HashSet<string> { "TABELLA" };

    /// <summary>
    /// Sostituisce i segnaposto {CHIAVE} del template con i valori, codificati per l'HTML
    /// (titoli, note, nomi degli enti sono scritti dagli utenti), salvo i segnaposto HTML fidati.
    /// </summary>
    public static string SostituisciSegnaposto(string body, IDictionary<string, object?> valori)
    {
        foreach (var (chiave, valore) in valori)
        {
            var testo = valore?.ToString() ?? string.Empty;
            body = body.Replace("{" + chiave + "}", SegnapostoHtmlFidati.Contains(chiave) ? testo : HtmlUtils.Codifica(testo));
        }
        return body;
    }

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
            body = SostituisciSegnaposto(body, properties);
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
    public List<string?> FindEmailAddress(int idEnteFormatore, ProgrammiFormativi pf)
    {
        var emailAddress = new List<string?>();
        if(!pf.FlagGestioneEsterna)
        {
            _logger.LogInformation("FindEmailAddress - id programma formativo {IdProgramma} - gestione classica",pf.IdProgrammaFormativo.ToString() );
            var racUserEntiFormatoris = _dbContext.RacUserEntiFormatori
                .Include(ruef => ruef.User)
                .Include(ruef => ruef.EntiFormatori)
                .Where(ruef => ruef.IdEntiFormatori == idEnteFormatore);
            
            emailAddress.AddRange(racUserEntiFormatoris.Select(ruef => ruef.User.Email).ToList());
            emailAddress.AddRange(racUserEntiFormatoris.Select(ruef => ruef.EntiFormatori.EmailRefSegr).ToList());
        }
        else
        {
            _logger.LogInformation("FindEmailAddress - id programma formativo {IdProgramma} - gestione da console",pf.IdProgrammaFormativo.ToString() );
            var utenteSingolo = _dbContext.Users.Where(u => u.Id.Equals(pf.UtenteUltimoAggiornamento)).FirstOrDefault();
            if(utenteSingolo != null)
            {
                emailAddress.Add(utenteSingolo.Email);
            }
            if(!emailAddress.IsNullOrEmpty())
            {
                _logger.LogInformation("Destinatari email: {Destinatari}", string.Join(", ", emailAddress.Select(LogHelper.Maschera)));
            }
            else
            {
                _logger.LogError("lista email vuota");
            }
        }
        return emailAddress;
    }
    
    public string AreeLabelConverter (string areeCode, List<dzGenericDTO> aree)
    {
        string label = string.Empty;
        if(!string.IsNullOrEmpty(areeCode))
        {
            var elencoEnti = areeCode.Split(",");
            if(elencoEnti!=null && elencoEnti.Length >= 1)
            {
                if(elencoEnti.Length == GeneralUtils.TOTALE_AREE_COMPETENZA)
                {
                    label = GeneralUtils.LABEL_NAZIONALE;
                }
                else
                {
                    label = string.Join(", ",elencoEnti.Select(ap => aree.FirstOrDefault(d => d.Codice ==  ap)?.Valore));
                }
            }
        } 
        return label;
    }
    
    public List<dzGenericDTO> GetAllDzGenericFilteredVlr0(DzType type, int vlr0, bool defaultValue = false)
    {
        try
        {
            var listValues = _dbContext.DzClassification
                .Where(r => r.Codice == type.ToString() && r.Val0 == vlr0 && r.Attivo == true)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO() {Codice = x.Val1 ??  "", Valore = x.Val2 ??  ""}).ToList();
            
            if (defaultValue)
            {
                listValues.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listValues;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            var listRegioni = new List<dzGenericDTO>();
            if (defaultValue)
            {
                listRegioni.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listRegioni;
        }
    }
    
    public List<dzGenericDTO> GetAllDzGenericFilteredVlr3(DzType type, string vlr3, bool defaultValue = false)
    {
        try
        {
            var listValues = _dbContext.DzClassification
                .Where(r => r.Codice == type.ToString() && r.Val3 == vlr3 && r.Attivo == true)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO() {Codice = x.Val1 ??  "", Valore = x.Val2 ??  ""}).ToList();
            
            if (defaultValue)
            {
                listValues.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listValues;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            var listRegioni = new List<dzGenericDTO>();
            if (defaultValue)
            {
                listRegioni.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listRegioni;
        }
    }
    
    public List<dzGenericDTO> GetAllEntiFormatori(bool defaultValue = false)
    {
        try
        {
            var listValues = _dbContext.DatiEnteFormatore
                .Where(e => e.Attivo)
                .OrderBy(x => x.RagioneSociale)
                .Select(x => new dzGenericDTO() {Codice = x.IdEnteFormatore.ToString() ??  "", Valore = x.RagioneSociale ??  ""}).ToList();
            
            if (defaultValue)
            {
                listValues.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listValues;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Exception in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            var listEntiFor = new List<dzGenericDTO>();
            if (defaultValue)
            {
                listEntiFor.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
            }
            return listEntiFor;
        }
    }
    
    public List<dzGenericDTO> GetNorme()
    {
        var model = _dbContext.NormeRiferimento.Where(nr => nr.Attivo).ToList();
        return model.Select(x => new dzGenericDTO() { Codice = x.IdNormaRiferimento.ToString(), Valore = x.Nome }).ToList();
    }

    public string GetLatestNormaId()
    {
        var latest = _dbContext.NormeRiferimento
            .Where(nr => nr.Attivo)
            .OrderByDescending(nr => nr.IdNormaRiferimento)
            .FirstOrDefault();
        return latest?.IdNormaRiferimento.ToString() ?? string.Empty;
    }
}