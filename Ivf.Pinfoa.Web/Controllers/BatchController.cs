using System.Net;
using Microsoft.AspNetCore.Mvc;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Models.Response;
using Ivf.Pinfoa.Web.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.Controllers
{
    public class BatchController : Controller
    {
        private readonly ILogger<BatchController> logger;
        private readonly PinfoaDbContext dbContext;
        private readonly UserUtility UserUtility;
        private readonly SiteConfig siteConfig;
        private readonly BaseViewModel viewModel;

        public BatchController(ILogger<BatchController> _logger,
            PinfoaDbContext _dbContext,
            SignInManager<ApplicationUser> _signInManager,
            SweetAlertService _sweetAlertService,
            UserManager<ApplicationUser> _userManager,
            IUserStore<ApplicationUser> _userStore,
            SiteConfig _siteConfig,
            BaseViewModel _viewModel,
            ILogger<UserUtility> _userlogger)
        {
            logger = _logger;
            dbContext = _dbContext;
            viewModel = _viewModel;
            UserUtility = new UserUtility(dbContext, _userManager, _userStore, _signInManager, _siteConfig, _userlogger);
        }
        
        [HttpGet("batch/SbiancaIscrizioniIncomplete")]
        public async Task<GeneralResponseMessage> SbiancaIscrizioniIncomplete ([FromHeader(Name = "ApiKey")] string apiKey)
        {
            var response = new GeneralResponseMessage();
            string currentMethod = LogHelper.GetCurrentMethod() + "-GET";
            try
            {
                if (!ApiKeyUtils.IsChiaveBatchValida(dbContext, apiKey))
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                    response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                    return response;
                }
                LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "START SERVIZIO");
                var esitoAzioneDb = UserUtility.SbiancaIscrizioniIncomplete();
                if(esitoAzioneDb == GeneralUtils.ESITO_OK)
                {
                    response.Message = GeneralUtils.ESITO_OK_MESSAGE;
                }
                else
                {
                    response.Message = "Errore in sbiancaIscrizioniIncomplete";
                } 
                response.ReturnCode = esitoAzioneDb.ToString();
                LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "END SERVIZIO - Response RC:" + response.ReturnCode + " - message:" + response.Message);
            }
            catch (Exception ex)
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, $" Eccezione:{ex}");
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Eccezione in sbiancaIscrizioniIncomplete: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            }
            return response;
        }
        
        [HttpGet("/batch/Validazione")]
        public async Task<GeneralResponseMessage> Validazione([FromHeader(Name = "ApiKey")] string apiKey)
        {
            var response = new GeneralResponseMessage();
            try
            {
                if (!ApiKeyUtils.IsChiaveBatchValida(dbContext, apiKey))
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                    response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                    return response;
                }
                
                var edizioni = dbContext.Edizioni.Include(pf => pf.ProgrammaFormativo)
                    .Where(pf => pf.IdStato== 2 && pf.ProgrammaFormativo.DataPresentazione < DateTime.Now.AddDays(GeneralUtils.NUM_GIORNI_VALIDAZIONA_AUTOMATICA) && pf.Attivo).Where(e => e.Attivo).ToList();
                
                foreach (var edizione in edizioni)
                {
                    edizione.IdStato = GeneralUtils.VALIDATO_SA;
                    edizione.DtUltimoAggiornamento =  DateTime.Now;
                    edizione.UtenteUltimoAggiornamento =  DatabaseUtils.COD_USER_BATCH;
                    edizione.NoteStato = "Evento formativo validato in automatico dal sistema";

                    if (edizione.ProgrammaFormativo == null) continue;
                    
                    edizione.ProgrammaFormativo.IdStato = GeneralUtils.VALIDATO_SA;
                    edizione.ProgrammaFormativo.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                    edizione.ProgrammaFormativo.IdUserUtimoAggiornamentoStato = DatabaseUtils.COD_USER_BATCH;
                    edizione.ProgrammaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                    edizione.ProgrammaFormativo.DtUltimoAggiornamento = DateTime.Now;
                    edizione.ProgrammaFormativo.NoteStato = "Evento formativo validato in automatico dal sistema";

                    try
                    {
                        await dbContext.SaveChangesAsync();
                        dynamic dynamicObject = new System.Dynamic.ExpandoObject();
                        dynamicObject.TITOLO = edizione.ProgrammaFormativo.Titolo;
                        var emailList = viewModel.FindEmailAddress(edizione.ProgrammaFormativo.IdEnteFormatore ?? 0, edizione.ProgrammaFormativo);
                        emailList.Add(edizione.EmailSegretaria);
                        await viewModel.SendEmailConfirm("MAIL_ST_08", emailList, dynamicObject);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                        response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                        response.Message = "Eccezione in Validazione: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
                        return response;
                    }
                }
                
                response.ReturnCode = GeneralUtils.ESITO_OK_S;
                response.Message = GeneralUtils.ESITO_OK_MESSAGE;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Eccezione in Validazione: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            }
            return response;
        }
        
        [HttpGet("/batch/ArchiviazionePratiche")]
        public async Task<GeneralResponseMessage> ArchiviazionePratiche([FromHeader(Name = "ApiKey")] string apiKey)
        {
            var response = new GeneralResponseMessage();
            try
            {
                if (!ApiKeyUtils.IsChiaveBatchValida(dbContext, apiKey))
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                    response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                    return response;
                }
                
                var rangeGiorni = dbContext.DzClassification.First(dz => dz.Codice == "RANGEGARCH").Val0 ?? 180;
                
                var dataLimite = DateTime.Now.AddDays(-rangeGiorni);
                
                var programmiFormativi = dbContext.ProgrammiFormativi
                    .Include(pf => pf.Edizioni)
                    .Where(pf => pf.Edizioni.Any(e => e.DataFine < dataLimite) && pf.Attivo && GeneralUtils.STATI_VALIDATI_INT.Contains(pf.IdStato))
                    .ToList();
                
                foreach (var programmaFormativo in programmiFormativi)
                {
                    programmaFormativo.IdStato = GeneralUtils.ARCHIVIATO;
                    programmaFormativo.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                    programmaFormativo.IdUserUtimoAggiornamentoStato = DatabaseUtils.COD_USER_BATCH;
                    programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                    programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                    programmaFormativo.NoteStato = "Pratica archiviata in automatico dal sistema";
                    
                    if (programmaFormativo.Edizioni != null)
                    {
                        foreach (var edizione in programmaFormativo.Edizioni.Where(e => e.Attivo))
                        {
                            edizione.IdStato =  GeneralUtils.ARCHIVIATO;
                            edizione.DtUltimoAggiornamento = DateTime.Now;
                            edizione.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                            edizione.NoteStato = "Evento formativo archiviato in automatico dal sistema";
                        }
                    }
                    
                    try
                    {
                        await dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                        response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                        response.Message = "Eccezione in ArchiviazionePratiche: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
                        return response;
                    }
                }
                
                response.ReturnCode = GeneralUtils.ESITO_OK_S;
                response.Message = GeneralUtils.ESITO_OK_MESSAGE;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Eccezione in ArchiviazionePratiche: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            }
            return response;
        }
        
        [HttpGet("/batch/Recap")]
        public async Task<GeneralResponseMessage> Recap([FromHeader(Name = "ApiKey")] string apiKey)
        {
            var response = new GeneralResponseMessage();
            try
            {
                if (!ApiKeyUtils.IsChiaveBatchValida(dbContext, apiKey))
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                    response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                    return response;
                }
                
                var simplifiedQuery = 
                (
                    from user in dbContext.Users.AsEnumerable()
                    join ruev in dbContext.RacUserEntiValidatori on user.Id equals ruev.IdUser
                    join ev in dbContext.DatiEntiValidatori on ruev.IdEntiValidatori equals ev.IdEnteValidatore
                    from pfa in dbContext.ProgrammiFormativiAreePertinenze
                    join eap in dbContext.EdizioneAreePertinenze on pfa.IdProgrammaFormativoAreaPertinenza equals eap.IdProgrammaFormativoAreaPertinenza
                    join edition in dbContext.Edizioni on eap.IdEdizione equals edition.IdEdizione
                    join pf in dbContext.ProgrammiFormativi on edition.IdProgrammaFormativo equals pf.IdProgrammaFormativo
                    join ef in dbContext.DatiEnteFormatore on pf.IdEnteFormatore equals ef.IdEnteFormatore
                    where ev.CodideListRegioniCompetenza.Split(",").Contains(pfa.CodRegione2)
                    where user.Attivo
                    where eap.Attivo
                    where ruev.Attivo
                    where edition.IdStato == 2
                    where edition.Attivo
                    select new SwitchInvioEmailDaValidare
                    {
                        IdUser = user.Id,
                        SIdEdizioni = edition.IdEdizione.ToString(),
                        Email = user.Email,
                        Titolo = edition.Titolo,
                        NomeEnteFormatore = ef.RagioneSociale,
                        DataValidazioneAutomatica = DateOnly.FromDateTime(pf.DataPresentazione.Value.AddDays(GeneralUtils.NUM_GIORNI_VALIDAZIONA_AUTOMATICA))
                    }
                ).ToList();

                var elencoCompatto = simplifiedQuery.GroupBy(siedv => new
                {
                    siedv.IdUser, siedv.Email
                }).Select(r => new SwitchInvioEmailDaValidare
                {
                    IdUser = r.Key.IdUser,
                    Email = r.Key.Email,
                    SIdEdizioni = string.Empty,
                    Titolo = string.Empty,
                    Tabella = string.Empty,
                    NomeEnteFormatore = string.Empty,
                    DataValidazioneAutomatica = null,
                    DataValidazioneAutomaticaString = string.Empty
                });

                var elencoArricchito = new List<SwitchInvioEmailDaValidare>();
                foreach (var record in elencoCompatto)
                {
                    elencoArricchito.Add(moreRichObject(record,simplifiedQuery));
                }
                
                dbContext.SwitchInvioEmailDaValidare.AddRange(elencoArricchito);
                await dbContext.SaveChangesAsync();
                
                foreach (var invioEmailDaValidare in elencoArricchito)
                {
                    try
                    {
                        dynamic dynamicObject = new System.Dynamic.ExpandoObject();
                        dynamicObject.TITOLO = invioEmailDaValidare.Titolo;
                        dynamicObject.TABELLA = invioEmailDaValidare.Tabella;
                        var emailList = new List<string>();
                        emailList.Add(invioEmailDaValidare.Email);
                        await viewModel.SendEmailConfirm("RECAP_VALI", emailList, dynamicObject);
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                        response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                        response.Message = "Eccezione in Recap: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
                        invioEmailDaValidare.CodiceStatoElaborazione = 2;
                        invioEmailDaValidare.DataInvio = DateOnly.Parse(DateTime.Now.ToString());
                        invioEmailDaValidare.NoteElaborazione = ex.Message;
                        invioEmailDaValidare.DtUltimoAggiornamento = DateTime.Now;
                        invioEmailDaValidare.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                        await dbContext.SaveChangesAsync();
                        return response;
                    }

                    try
                    {
                        invioEmailDaValidare.CodiceStatoElaborazione = 1;
                        invioEmailDaValidare.DataInvio = DateOnly.FromDateTime(DateTime.Today);
                        invioEmailDaValidare.NoteElaborazione = "Email inviata";
                        invioEmailDaValidare.DtUltimoAggiornamento = DateTime.Now;
                        invioEmailDaValidare.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                        await dbContext.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        invioEmailDaValidare.CodiceStatoElaborazione = 2;
                        invioEmailDaValidare.DataInvio = DateOnly.FromDateTime(DateTime.Today);
                        invioEmailDaValidare.NoteElaborazione = ex.Message;
                        invioEmailDaValidare.DtUltimoAggiornamento = DateTime.Now;
                        invioEmailDaValidare.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                        await dbContext.SaveChangesAsync();
                    }
                }
                
                response.ReturnCode = GeneralUtils.ESITO_OK_S;
                response.Message = GeneralUtils.ESITO_OK_MESSAGE;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Eccezione in Recap: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            }
            return response;
        }
        
        private SwitchInvioEmailDaValidare moreRichObject(SwitchInvioEmailDaValidare record, List<SwitchInvioEmailDaValidare> preLista)
        {
            var objReturn = record;
            var listaFiltrata = preLista.Where(e => e.IdUser.Equals(record.IdUser))
                .GroupBy(c => new
                {
                    c.IdUser,
                    c.NomeEnteFormatore,
                    c.Titolo,
                    c.SIdEdizioni,
                    c.DataValidazioneAutomatica
                }).
                Select(iecib => new InvioEmailConstrctorInfoBean()
                    {
                        IdUser = iecib.Key.IdUser,
                        NomeEnteFormatore = iecib.Key.NomeEnteFormatore,
                        Titolo = iecib.Key.Titolo,
                        SIdEdizioni = iecib.Key.SIdEdizioni,
                        DataValidazioneAutomaticaString = iecib.Key.DataValidazioneAutomatica.ToString()
                    }
                ).Distinct().ToList();
            var listaValoriId = listaFiltrata.Select(a => a.SIdEdizioni).Distinct().ToList();
            objReturn.Titolo = listaValoriId.Count().ToString();
            objReturn.SIdEdizioni = string.Join(DatabaseUtils.BASE_SEPARATOR, listaValoriId);
            var listaValoriTabella = listaFiltrata.Select(a => 
            new InvioEmailConstrctorInfoBean
            {
                IdUser = a.IdUser,
                NomeEnteFormatore = a.NomeEnteFormatore,
                Titolo = a.Titolo,
                DataValidazioneAutomaticaString = a.DataValidazioneAutomaticaString
            }).Distinct().ToList();
            string tabella =
                "<table><tr><th>TITOLO EVENTO FORMATIVO</th><th>ENTE FORMATORE</th><th>DATA VALIDAZIONE AUTOMATICA</th></tr>";
            foreach (var row in listaValoriTabella)
            {
                // titolo e nome ente sono scritti dagli enti formatori: codificati prima di comporre l'HTML
                tabella += "<tr><td>" + HtmlUtils.Codifica(row.Titolo) + "</td><td>" + HtmlUtils.Codifica(row.NomeEnteFormatore) + "</td><td>" +
                           HtmlUtils.Codifica(row.DataValidazioneAutomaticaString) + "</td></tr>";
            }
            tabella += "</table>";
            objReturn.Tabella = tabella;
            return objReturn;
        }
        
        [HttpGet("/batch/InvioEmailUnaTantum")]
        public async Task<GeneralResponseMessage> InvioEmailUnaTantum([FromHeader(Name = "ApiKey")] string apiKey)
        {
            var response = new GeneralResponseMessage();
            try
            {
                if (!ApiKeyUtils.IsChiaveBatchValida(dbContext, apiKey))
                {
                    Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                    response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                    return response;
                }
        
                var destinatariEntry = await dbContext.DzClassification.Where(dz => dz.Codice == "DESTINVEMA" && dz.Attivo).ToListAsync();
                if (!destinatariEntry.Any())
                {
                    response.ReturnCode = HttpStatusCode.NotFound.ToString();
                    response.Message = "Configurazione destinatari (DESTINVEMA) non trovata o vuota.";
                    return response;
                }
        
                var emailList = new List<string>();

                // populate list taking Val3 in destinatariEntry
                foreach (var entry in destinatariEntry)
                {                    
                    if (!string.IsNullOrEmpty(entry.Val3))
                    {                        
                        emailList.Add(entry.Val3);
                    }
                }
        
                if (!emailList.Any())
                {
                    response.ReturnCode = GeneralUtils.ESITO_OK_S;
                    response.Message = "Nessun destinatario valido trovato. Nessuna email inviata.";
                    return response;
                }
        
                int successCount = 0;
                int errorCount = 0;
                var errorMessages = new List<string>();
        
                foreach (var email in emailList)
                {
                    try
                    {
                        // L'oggetto dinamico è vuoto poiché il template non pare necessitare di segnaposto
                        dynamic dynamicObject = new System.Dynamic.ExpandoObject();
                        await viewModel.SendEmailConfirm("EMAIL_SPOT", new List<string> { email }, dynamicObject);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        errorCount++;
                        logger.LogError(ex, "Errore nell'invio a {Destinatario}", LogHelper.Maschera(email));
                        errorMessages.Add($"Errore nell'invio a {email}: {GeneralUtils.MESSAGGIO_ERRORE_INTERNO}");
                    }
                }
        
                response.ReturnCode = GeneralUtils.ESITO_OK_S;
                response.Message = $"Operazione completata. Email inviate con successo: {successCount}. Errori: {errorCount}.";
                if (errorCount > 0)
                {
                    response.Message += " Dettagli errori: " + string.Join("; ", errorMessages);
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Errore catastrofico in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), "InvioEmailUnaTantum", ex.Message);
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Eccezione in InvioEmailUnaTantum: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            }
            return response;
        }
        
    }
}
