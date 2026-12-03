using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using MailKit.Search;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchEventiViewModel : BaseViewModel
{
    public Search<EventiBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }
    public bool ShowElements { get; set; } = true;
    public List<dzGenericDTO> ListAree { get; set; }
    public SearchEventiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
        ListAree = GetAllDzGeneric(DzType.REGIONI_2, true);
    }

    public List<EventiBean> FindEventi(EventiBean fields)
    {
        try
        {
            var listStatiInseriti = new List<int>();
            int statoSelezioneato = 0;
            if (!string.IsNullOrEmpty(fields.StatoEvento))
            {
                statoSelezioneato = int.Parse(fields.StatoEvento ?? "0");
            }
            listStatiInseriti.Add(statoSelezioneato);
            if (statoSelezioneato == 9)
            {
                listStatiInseriti.Add(8);
            }

            var eventiBeans = _dbContext.Edizioni
                .Include(e => e.AllegatoEdizione)
                .Include(e => e.ProgrammaFormativo)
                .ThenInclude(pf => pf.ProgrammaFormativoAreaPertinenza.Where(a => a.Attivo))
                .Include(e => e.ProgrammaFormativo)
                .ThenInclude(pf => pf.ProgrammaFormativoGruppoAnimale.Where(a => a.Attivo))
                .Include(e => e.ProgrammaFormativo)
                .ThenInclude(pf => pf.EnteFormatore)
                .Include(e => e.ProgrammaFormativo)
                .ThenInclude(pf => pf.NormeRiferimento)
                .Where(e =>
                (string.IsNullOrEmpty(fields.Titolo) || e.Titolo.Contains(fields.Titolo)) 
                && (string.IsNullOrEmpty(fields.CodiceFiscaleEnteFormatore) || e.ProgrammaFormativo.EnteFormatore.CodiceFiscale.Contains(fields.CodiceFiscaleEnteFormatore))
                && (string.IsNullOrEmpty(fields.Destinatario) || e.ProgrammaFormativo.CodiceRuoloDestinazione.Contains(fields.Destinatario))
                && (string.IsNullOrEmpty(fields.StatoEvento) || listStatiInseriti.Contains(e.IdStato))
                && (string.IsNullOrEmpty(fields.GruppoAnimale) ||  e.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Any(ga => ga.CodiceGruppoAnimale == fields.GruppoAnimale && ga.Attivo))
                && (string.IsNullOrEmpty(fields.Aree) || e.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Any(ap => ap.CodRegione2 == fields.Aree && ap.Attivo))
                && (string.IsNullOrEmpty(fields.StatoString) || (GeneralUtils.GetStringToBoolConvert(fields.StatoString) == e.Attivo))
                && (fields.Inizio == null || e.DataInizio >= fields.Inizio)
                && (string.IsNullOrEmpty(fields.IdNorma) || e.ProgrammaFormativo.IdNormaRiferimento.Equals(int.Parse(fields.IdNorma)))
                && (fields.Fine == null || e.DataFine <= fields.Fine)
                && e.IdStato != 1
                ).Select(e => new EventiBean()
                {
                    Id = e.IdEdizione,
                    IdPf = e.ProgrammaFormativo.IdProgrammaFormativo,
                    Titolo = e.Titolo,
                    Inizio = e.DataInizio,
                    InizioDesc = e.DataInizio.ToString().Substring(0,16),
                    Fine = e.DataFine,
                    FineDesc = e.DataFine.ToString().Substring(0,16),
                    CodiceFiscaleEnteFormatore = e.ProgrammaFormativo.EnteFormatore.CodiceFiscale,
                    NomeEnteFormatore = e.ProgrammaFormativo.EnteFormatore.RagioneSociale,
                    Destinatario = e.ProgrammaFormativo.CodiceRuoloDestinazione,
                    StatoEvento = e.IdStato.ToString(),
                    GruppoAnimale = string.Join(",", e.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Where(a =>a.Attivo).Select(ga => ga.CodiceGruppoAnimale)),
                    AreeCode = string.Join(",", e.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(a =>a.Attivo).Select(ap => ap.CodRegione2)),
                    Stato = e.Attivo,
                    Norma = e.ProgrammaFormativo.NormeRiferimento.Nome,
                    NormaBreve = e.ProgrammaFormativo.NormeRiferimento.NomeBreve,
                    LocandinaPath = e.AllegatoEdizione.Endpoint.Replace("/", ">")
                }).
                OrderBy(a => a.Inizio).ToList();
            var listDestinatario = GetAllDzGeneric(DzType.RUODESTFOR);
            var listStatoEventoDesc = GetAllDzGeneric(DzType.CODSTPRFOR);
            var listGruppoAnimale = GetAllDzGeneric(DzType.GRPANIMALE);
            foreach (var eventiBean in eventiBeans)
            {
                eventiBean.Destinatario = listDestinatario.FirstOrDefault(l => l.Codice == eventiBean.Destinatario)?.Valore;
                eventiBean.StatoEventoDesc = listStatoEventoDesc.FirstOrDefault(l => l.Codice == eventiBean.StatoEvento)?.Valore;
                eventiBean.GruppoAnimale = string.Join(", ",
                    eventiBean.GruppoAnimale.Split(",").Select(ga =>
                        listGruppoAnimale.FirstOrDefault(l => l.Codice == ga)?.Valore));
                eventiBean.Aree = AreeLabelConverter(eventiBean.AreeCode, ListAree);
            }
            return eventiBeans;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return [];
        }
        
    }
    
    public async Task<bool> AggiornamentoStato(int idProgrammaFormativo, int stato,string userId ,string? noteStato)
    {
        try
        {
            var programmaFormativo = await _dbContext.ProgrammiFormativi.Include(pf => pf.Edizioni)
                .Include(pf => pf.ProgrammaFormativoDocente)
                .FirstOrDefaultAsync(pf => pf.IdProgrammaFormativo == idProgrammaFormativo);
            
            if (programmaFormativo == null)
            {
                return false;
            }
            
            programmaFormativo.Edizioni.ForEach(e => e.IdStato = stato);
            programmaFormativo.Edizioni.ForEach(e => e.DtUltimoAggiornamento =  DateTime.Now);
            programmaFormativo.Edizioni.ForEach(e => e.UtenteUltimoAggiornamento =  userId);
            programmaFormativo.IdStato = stato;
            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            
            if (noteStato != null)
            {
                programmaFormativo.Edizioni.ForEach(e => e.NoteStato = noteStato);
                programmaFormativo.NoteStato = noteStato;
            }

            _dbContext.ProgrammiFormativi.Update(programmaFormativo);
            await _dbContext.SaveChangesAsync();
            
            var emailList = FindEmailAddress(programmaFormativo.IdEnteFormatore ?? 0,programmaFormativo);
            emailList.AddRange(programmaFormativo.Edizioni.Select(e => e.EmailSegretaria));
            
            var codice = stato switch
            {
                9 => "MAIL_ST_09",
                11 => "MAIL_ST_11",
                12 => "MAIL_ST_12",
                _ => ""
            };
            dynamic dynamicObject = new System.Dynamic.ExpandoObject();
            dynamicObject.TITOLO = programmaFormativo.Titolo;
            
            if (noteStato != null)
            {
                dynamicObject.NOTE = noteStato;
                dynamicObject.MAIL = _dbContext.Users.Find(userId).Email;
            }

            await SendEmailConfirm(codice, emailList, dynamicObject);
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
    }
    
}