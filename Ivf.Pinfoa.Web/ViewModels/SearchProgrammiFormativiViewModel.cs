using System.Dynamic;
using System.Globalization;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchProgrammiFormativiViewModel : BaseViewModel
{
    public Search<ProgrammiFormativiBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }
    public bool ShowElements { get; set; } = true;
    public List<dzGenericDTO> ListAree { get; set; }

    public SearchProgrammiFormativiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
        ListAree = GetAllDzGeneric(DzType.REGIONI_2, true);
    }

    public List<ProgrammiFormativiBean> FindProgrammiFormativi(ProgrammiFormativiBean fields)
    {
        try
        {
            var listStatiInseriti = new List<int>();
            var statoSelezioneato = int.Parse(fields.StatoProgramma ?? "0");
            listStatiInseriti.Add(statoSelezioneato);
            if (statoSelezioneato == 9)
            {
                listStatiInseriti.Add(8);
            }
            var startDate = DateTime.Now;
            var endDate = DateTime.Now;
            
            switch (string.IsNullOrEmpty(fields.AnnoEvento))
            {
                case false when !string.IsNullOrEmpty(fields.MeseEvento):
                    startDate = DateTime.ParseExact(fields.AnnoEvento + "-" + fields.MeseEvento, "yyyy-MM", CultureInfo.InvariantCulture);
                    endDate = DateTime.ParseExact(fields.AnnoEvento + "-" + fields.MeseEvento, "yyyy-MM", CultureInfo.InvariantCulture).AddMonths(1).AddDays(-1);
                    break;
                case false:
                    startDate = DateTime.ParseExact(fields.AnnoEvento, "yyyy", CultureInfo.InvariantCulture);
                    endDate = DateTime.ParseExact(fields.AnnoEvento, "yyyy", CultureInfo.InvariantCulture).AddYears(1).AddDays(-1);
                    break;
            }
            var programmiFormativiBeans = _dbContext.ProgrammiFormativi
                .Include(pf => pf.NormeRiferimento)
                .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(a => a.Attivo))
                .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(a => a.Attivo))
                .Include(pf => pf.EnteFormatore)
                .Include(pf => pf.Edizioni.Where(a => a.Attivo))
                .Where(pf =>
                (string.IsNullOrEmpty(fields.Titolo) || pf.Titolo.Contains(fields.Titolo)) 
                && (string.IsNullOrEmpty(fields.CodiceFiscaleEnteFormatore) || pf.EnteFormatore.CodiceFiscale.Contains(fields.CodiceFiscaleEnteFormatore))
                && (string.IsNullOrEmpty(fields.Destinatario) || pf.CodiceRuoloDestinazione.Contains(fields.Destinatario))
                && (string.IsNullOrEmpty(fields.StatoProgramma) || listStatiInseriti.Contains(pf.IdStato))
                && (string.IsNullOrEmpty(fields.GruppoAnimale) ||  pf.ProgrammaFormativoGruppoAnimale.Any(ga => ga.CodiceGruppoAnimale == fields.GruppoAnimale))
                && (string.IsNullOrEmpty(fields.Aree) || pf.ProgrammaFormativoAreaPertinenza.Any(ap => ap.CodRegione2 == fields.Aree && ap.Attivo))
                && (fields.Stato != null ?(fields.Stato == pf.Attivo) : pf.Attivo)
                && (string.IsNullOrEmpty(fields.AnnoEvento) || pf.Edizioni.Any(e => e.DataInizio <= endDate && e.DataFine >= startDate))
                && (fields.DataInizioPostA == null || pf.Edizioni.Any(e => e.DataInizio >= fields.DataInizioPostA))
                && (fields.DataInizioPrecA == null || pf.Edizioni.Any(e => e.DataInizio <= fields.DataInizioPrecA))
                && (string.IsNullOrEmpty(fields.IdNorma) || pf.IdNormaRiferimento.Equals(int.Parse(fields.IdNorma)))
                && (string.IsNullOrEmpty(fields.CodMetodologiaDidattica) || (pf.CodiceMetodologiaDidatica!=null && pf.CodiceMetodologiaDidatica.Equals(fields.CodMetodologiaDidattica)))
                ).Select(pf => new ProgrammiFormativiBean()
                {
                    Id = pf.IdProgrammaFormativo,
                    Titolo = pf.Titolo,
                    CodiceFiscaleEnteFormatore = pf.EnteFormatore.CodiceFiscale,
                    NomeEnteFormatore = pf.EnteFormatore.RagioneSociale,
                    Destinatario = pf.CodiceRuoloDestinazione,
                    CodStatoProgramma = pf.IdStato,
                    GruppoAnimale = string.Join(",", pf.ProgrammaFormativoGruppoAnimale.Where(a =>a.Attivo).Select(ga => ga.CodiceGruppoAnimale)),
                    AreeCode = string.Join(",", pf.ProgrammaFormativoAreaPertinenza.Where(a =>a.Attivo).Select(ap => ap.CodRegione2)),
                    CodMetodologiaDidattica = pf.CodiceMetodologiaDidatica,
                    Stato = pf.Attivo,
                    NumEventi = pf.Edizioni.Count,
                    DataInizio = pf.Edizioni.FirstOrDefault().DataInizio,
                    DataInizioS = pf.Edizioni.FirstOrDefault().DataInizio!=null ? pf.Edizioni.FirstOrDefault().DataInizio.ToString(GeneralUtils.FORMATO_DATA_ITALICA, CultureInfo.InvariantCulture) : String.Empty,
                    DataFine = pf.Edizioni.FirstOrDefault().DataFine,
                    DataEvento = pf.Edizioni.FirstOrDefault() == null ? string.Empty :  pf.Edizioni.FirstOrDefault().DataInizio.ToString(GeneralUtils.FORMATO_DATA_ORA_ITALICA) + " - " + pf.Edizioni.FirstOrDefault().DataFine.ToString(GeneralUtils.FORMATO_DATA_ORA_ITALICA),
                    Endpoint = pf.Edizioni.FirstOrDefault().AllegatoEdizione.Endpoint.Replace("/", ">"),
                    FlgGestioneEsterna = pf.FlagGestioneEsterna,
                    Norma = pf.NormeRiferimento.Nome,
                    NormaBreve = pf.NormeRiferimento.NomeBreve,
                    EnteFormatore = pf.EnteFormatore.RagioneSociale
                }).
                OrderByDescending(x => x.Id).ToList();
            
            var listDestinatario = GetAllDzGeneric(DzType.RUODESTFOR);
            var listStatoProgramma = GetAllDzGeneric(DzType.CODSTPRFOR);
            var listGruppoAnimale = GetAllDzGeneric(DzType.GRPANIMALE);
            var listAree = GetAllDzGeneric(DzType.REGIONI_2);
            var listDescMetodologiaDidattica = GetAllDzGeneric(DzType.MET_DIDAT2);
            
            foreach (var programmiFormativiBean in programmiFormativiBeans)
            {
                programmiFormativiBean.Destinatario = listDestinatario.FirstOrDefault(d => d.Codice == programmiFormativiBean.Destinatario)?.Valore;
                programmiFormativiBean.StatoProgramma = listStatoProgramma.FirstOrDefault(d => d.Codice == programmiFormativiBean.CodStatoProgramma.ToString())?.Valore;
                programmiFormativiBean.GruppoAnimale = string.Join(", ",
                    programmiFormativiBean.GruppoAnimale.Split(",").Select(ga =>
                        listGruppoAnimale.FirstOrDefault(d => d.Codice ==  ga)?.Valore));
                programmiFormativiBean.Aree = AreeLabelConverter(programmiFormativiBean.AreeCode, listAree);
                programmiFormativiBean.DescMetodologiaDidattica = listDescMetodologiaDidattica.FirstOrDefault(d => d.Codice ==  programmiFormativiBean.CodMetodologiaDidattica)?.Valore;
            }
            return programmiFormativiBeans;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return [];
        }
    }
    
    public bool DeleteProgrammiFormativi(int Id, string userId)
    {
        try
        {
            var programmaFormativo = _dbContext.ProgrammiFormativi
                .Include(pf => pf.Edizioni)
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == Id);
            
            if (programmaFormativo == null)
            {
                return false;
            }

            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;
            programmaFormativo.UtenteUltimoAggiornamento = userId;
            programmaFormativo.Attivo = false;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
            
            foreach (var edizione in programmaFormativo.Edizioni)
            {
                edizione.Attivo = false;
                edizione.DtUltimoAggiornamento = DateTime.Now;
                edizione.UtenteUltimoAggiornamento = userId;
            }
            
            _dbContext.SaveChanges();
            
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
        
    }
    
    public int CloneEventoFormativo(int IdPf, string userId)
    {
        int res = 0;
        int resTemp = 0;
        var docentiPfTemp = new List<int>();
        try
        {
            var programmaFormativoDaClonare = _dbContext.ProgrammiFormativi
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == IdPf);
            
            if (programmaFormativoDaClonare == null)
            {
                return res;
            }
            else
            {
                var programmaFormativoClone = programmaFormativoDaClonare;
                programmaFormativoClone.IdProgrammaFormativo = 0;
                programmaFormativoClone.DtInsertimento = DateTime.Now;
                programmaFormativoClone.DtUltimoAggiornamento = DateTime.Now;
                programmaFormativoClone.UtenteUltimoAggiornamento = userId;
                programmaFormativoClone.DataPresentazione = null;
                programmaFormativoClone.IdUserUtimoAggiornamentoStato = userId;
                programmaFormativoClone.DataUltimoAggiornamentoStato  = DateTime.Now;
                programmaFormativoClone.IdStato = 1;
                // Il clone mantiene il tipo corso dell'originale (standard se non valorizzato)
                programmaFormativoClone.CodiceTipoCorso = string.IsNullOrWhiteSpace(programmaFormativoDaClonare.CodiceTipoCorso)
                    ? ClassificationUtil.COD_TIPO_CORSO_STANDARD
                    : programmaFormativoDaClonare.CodiceTipoCorso;
                programmaFormativoClone.ProgrammaFormativoDocente = new List<ProgrammiFormativiDocenti>();
                programmaFormativoClone.ProgrammaFormativoGruppoAnimale = new List<ProgrammiFormativiGruppiAnimali>();
                _dbContext.ProgrammiFormativi.Add(programmaFormativoClone);
                _dbContext.SaveChanges();
                res = programmaFormativoClone.IdProgrammaFormativo;
                _logger.LogInformation("Inserito PF clone con id="+res.ToString());
                var docentiPfDaClonare = _dbContext.ProgrammiFormativiDocenti.
                    Include(a => a.AllegatoCV).
                    Where(pfd => pfd.IdProgrammaFormativo == IdPf && pfd.Attivo).
                    OrderBy(pfd => pfd.IdProgrammaFormativoDocente).ToList();
                if(!docentiPfDaClonare.IsNullOrEmpty())
                {
                    foreach (var dpdc in docentiPfDaClonare)
                    {
                        var pfdClone = dpdc;
                        pfdClone.ProgrammaFormativo = null;
                        pfdClone.IdProgrammaFormativo = res;
                        pfdClone.IdProgrammaFormativoDocente = 0;
                        var idAllegatoDaClonare = dpdc.IdAllegatoCV;
                        pfdClone.IdAllegatoCV = null;
                        pfdClone.AllegatoCV = null;
                        pfdClone.DtInsertimento = DateTime.Now; 
                        pfdClone.DtUltimoAggiornamento = DateTime.Now;
                        pfdClone.UtenteUltimoAggiornamento = userId;
                        _dbContext.ProgrammiFormativiDocenti.Add(pfdClone);
                        _dbContext.SaveChanges();
                        resTemp = pfdClone.IdProgrammaFormativoDocente;
                        docentiPfTemp.Add(resTemp);
                        _logger.LogInformation("Inserito PF docente clone con id="+resTemp.ToString());
                        
                        var allegatoCvDaClonareList = _dbContext.Allegati.Where(a => a.IdAllegati == idAllegatoDaClonare && a.Attivo).ToList();
                        if(!allegatoCvDaClonareList.IsNullOrEmpty())
                        {
                            var allegatoCvDaClonare = allegatoCvDaClonareList.First();
                            var allegatoCvClone = allegatoCvDaClonare;
                            allegatoCvClone.IdAllegati = 0;
                            allegatoCvClone.DtInsertimento = DateTime.Now; 
                            allegatoCvClone.DtUltimoAggiornamento = DateTime.Now;
                            allegatoCvClone.UtenteUltimoAggiornamento = userId;
                            _dbContext.Allegati.Add(allegatoCvClone);
                            _dbContext.SaveChanges();
                            resTemp = allegatoCvClone.IdAllegati;
                            _logger.LogInformation("Inserito allegato CV clone con id="+resTemp.ToString());
                            pfdClone.IdAllegatoCV = resTemp;
                            _dbContext.ProgrammiFormativiDocenti.Update(pfdClone);
                            _dbContext.SaveChanges();
                            _logger.LogInformation("Aggiornata chiave allegato CV clone con valore="+resTemp.ToString());
                        }
                    }
                }
                
                var specieDaClonare = _dbContext.ProgrammiFormativiGruppiAnimali.Where(pfga => pfga.IdProgrammaFormativo == IdPf && pfga.Attivo).ToList();
                if(!specieDaClonare.IsNullOrEmpty())
                {
                    foreach (var gruppoAnimale in specieDaClonare)
                    {
                        var pfgaClone = gruppoAnimale;
                        pfgaClone.ProgrammaFormativo = null;
                        pfgaClone.IdProgrammaFormativoGruppoAnimale = 0;
                        pfgaClone.IdProgrammaFormativo = res;
                        pfgaClone.DtInsertimento = DateTime.Now; 
                        pfgaClone.DtUltimoAggiornamento = DateTime.Now;
                        pfgaClone.UtenteUltimoAggiornamento = userId;
                        _dbContext.ProgrammiFormativiGruppiAnimali.Add(pfgaClone);
                        _dbContext.SaveChanges();
                        resTemp = pfgaClone.IdProgrammaFormativoGruppoAnimale;
                        _logger.LogInformation("Inserito PF gruppo animale clone con id="+resTemp.ToString());
                    }
                }
                
                var areeDaClonare = _dbContext.ProgrammiFormativiAreePertinenze.Where(pfap => pfap.IdProgrammaFormativo == IdPf && pfap.Attivo).ToList();
                if(!areeDaClonare.IsNullOrEmpty())
                {
                    foreach (var area in areeDaClonare)
                    {
                        var areaClone = area;
                        areaClone.ProgrammaFormativo = null;
                        areaClone.IdProgrammaFormativo = res;
                        areaClone.IdProgrammaFormativoAreaPertinenza = 0;
                        areaClone.DtInsertimento = DateTime.Now;
                        areaClone.DtUltimoAggiornamento = DateTime.Now;
                        areaClone.UtenteUltimoAggiornamento = userId;
                        areaClone.EdizioniAreePertinenze = new List<EdizioneAreePertinenze>();
                        _dbContext.ProgrammiFormativiAreePertinenze.Add(areaClone);
                        _dbContext.SaveChanges();
                        _logger.LogInformation("Inserita area PF clone con id="+areaClone.IdProgrammaFormativoAreaPertinenza.ToString());
                    }
                }
                
                var eventiDaClonare = _dbContext.Edizioni.Where(e => e.IdProgrammaFormativo == IdPf && e.Attivo).ToList();
                if(!eventiDaClonare.IsNullOrEmpty())
                {
                    foreach (var evento in eventiDaClonare)
                    {
                        var eventoClone = evento;
                        var idEventoOriginario = evento.IdEdizione;
                        var idIndirizzoEventoOriginario = evento.IdIndirizzoSvolgimento;
                        eventoClone.IdEdizione = 0;
                        var codTipoDuplicazione = 1;
                        if(evento.IdStato == GeneralUtils.VALIDATO || evento.IdStato == 8)
                        {
                            codTipoDuplicazione = GeneralUtils.COD_EVENTO_GIA_VALIDATO;
                        }
                        eventoClone.ProgrammaFormativo = null;
                        eventoClone.IdProgrammaFormativo = res;
                        eventoClone.EdizioniAreePertinenze = new List<EdizioneAreePertinenze>();
                        eventoClone.EdizioniDocenti = new List<EdizioniDocenti>();
                        eventoClone.SoggettoFormato = null;
                        eventoClone.AllegatoEdizione = null;
                        eventoClone.IdAllegatoEdizione = null;
                        eventoClone.IndirizzoSvolgimento = null;
                        eventoClone.IdIndirizzoSvolgimento = null;
                        eventoClone.DtInsertimento = DateTime.Now;
                        eventoClone.DtUltimoAggiornamento = DateTime.Now;
                        eventoClone.UtenteUltimoAggiornamento = userId;
                        eventoClone.EdizioniAreePertinenze = new List<EdizioneAreePertinenze>();
                        eventoClone.IdStato = 1;
                        eventoClone.CodiceFlagClonazione = codTipoDuplicazione;
                        eventoClone.IdEdizioneOriginario = idEventoOriginario;
                        _dbContext.Edizioni.Add(eventoClone);
                        _dbContext.SaveChanges();
                        resTemp = eventoClone.IdEdizione;
                        _logger.LogInformation("Inserito evento clone con id="+resTemp.ToString());
                        if(idIndirizzoEventoOriginario != null)
                        {
                           var indirizzoDaClonareList = _dbContext.Indirizzi.Where(i => i.IdIndirizzo == idIndirizzoEventoOriginario).FirstOrDefault();
                           if(indirizzoDaClonareList!=null)
                           {
                               var indirizzoDaClonare = indirizzoDaClonareList;
                               var indirizzoClone = indirizzoDaClonare;
                               indirizzoClone.IdIndirizzo = 0;
                               indirizzoClone.DtInsertimento = DateTime.Now;
                               indirizzoClone.DtUltimoAggiornamento = DateTime.Now;
                               indirizzoClone.UtenteUltimoAggiornamento = userId;
                               _dbContext.Indirizzi.Add(indirizzoClone);
                               _dbContext.SaveChanges();
                               _logger.LogInformation("Inserito indirizzo evento clone con id="+indirizzoClone.IdIndirizzo.ToString());
                               eventoClone.IdIndirizzoSvolgimento = indirizzoClone.IdIndirizzo;
                               eventoClone.DtUltimoAggiornamento = DateTime.Now;
                               _dbContext.Edizioni.Update(eventoClone);
                               _dbContext.SaveChanges();
                               _logger.LogInformation("Aggiornata chiave indirizzo clone con valore="+indirizzoClone.IdIndirizzo.ToString());
                           }
                        }
                        var docentiDaClonare = _dbContext.EdizioniDocenti.Where(ed => ed.IdEdizione == idEventoOriginario && ed.Attivo).ToList();
                        int cont = 0;
                        foreach (var docenteDaClonare in docentiDaClonare)
                        {
                            var docenteClone = docenteDaClonare;
                            docenteClone.IdEdizione = resTemp;
                            docenteClone.Edizione = null;
                            docenteClone.DtInsertimento = DateTime.Now;
                            docenteClone.DtUltimoAggiornamento = DateTime.Now;
                            docenteClone.UtenteUltimoAggiornamento = userId;
                            docenteClone.IdEdizioneDocente = 0;
                            int chiave = docentiPfTemp[cont];
                            docenteClone.IdProgrammaFormativoDocente = chiave;
                            _dbContext.EdizioniDocenti.Add(docenteClone);
                            _dbContext.SaveChanges();
                            _logger.LogInformation("Inserito docente edizione clone con id="+docenteClone.IdEdizioneDocente.ToString());
                            cont++;
                        }
                        var areeEdDaClonare = _dbContext.EdizioneAreePertinenze.Where(eap => eap.IdEdizione == idEventoOriginario && eap.Attivo).ToList();
                        var areePfClonate = _dbContext.ProgrammiFormativiAreePertinenze
                            .Where(appf => appf.IdProgrammaFormativo == res && appf.Attivo).ToList();
                        int contAPPF = 0;
                        foreach (var areaEdiz in areeEdDaClonare)
                        {
                            var areaEdizClone = areaEdiz;
                            var idPfRif = areePfClonate[contAPPF].IdProgrammaFormativoAreaPertinenza;
                            areaEdizClone.IdEdizioneAreaPertinenza = 0;
                            areaEdizClone.ProgrammaFormativoAreaPertinenza = null;
                            areaEdizClone.IdProgrammaFormativoAreaPertinenza = idPfRif;
                            areaEdizClone.Edizione = null;
                            areaEdizClone.IdEdizione = resTemp;
                            areaEdizClone.DtInsertimento = DateTime.Now;
                            areaEdizClone.DtUltimoAggiornamento = DateTime.Now;
                            areaEdizClone.UtenteUltimoAggiornamento = userId;
                            _dbContext.EdizioneAreePertinenze.Add(areaEdizClone);
                            _dbContext.SaveChanges();
                            contAPPF++;
                            _logger.LogInformation("Inserita area edizione clone con id="+areaEdizClone.IdEdizioneAreaPertinenza.ToString());
                        }
                    }
                }
                _logger.LogInformation("Clonazione PF conclusa da ID PF="+IdPf);
            }
            return res;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errore in {CurrentModule}.{CurrentMethod}:{ExMessage} - idPF :" + IdPf.ToString(), LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            res = 0;
            return res;
        }
    }
    
    public List<V_cfg_pf_gruppi_animali> GetGruppoSpecieByDestinatario(string codiceDestinatario)
    {
        return _dbContext.v_cfg_pf_gruppi_animali
            .Where(v => v.Cod_Ruolo_Destinatario == codiceDestinatario)
            .OrderBy(v => v.Ordine)
            .ToList();
    }

    public List<dzGenericDTO> GetGruppoSpecieByNorma(string codiceNorma, bool defaultValue = false)
    {
        var destinatariCodici = GetAllDzGenericFilteredVlr3(DzType.RUODESTFOR, codiceNorma)
            .Select(d => d.Codice)
            .Where(c => !string.IsNullOrEmpty(c))
            .ToList();

        var listValues = _dbContext.v_cfg_pf_gruppi_animali
            .Where(v => destinatariCodici.Contains(v.Cod_Ruolo_Destinatario))
            .OrderBy(v => v.Ordine)
            .Select(v => new dzGenericDTO { Codice = v.Codice, Valore = v.Valore })
            .DistinctBy(v => v.Codice)
            .ToList();

        if (defaultValue)
        {
            listValues.Insert(0, GeneralUtils.ELEMENTDEFAULTDROPDOWN);
        }

        return listValues;
    }
    
    public List<dzGenericDTO> GetDestinatariByNorma(string codiceNorma)
    {
        return GetAllDzGenericFilteredVlr3(DzType.RUODESTFOR, codiceNorma, true);
    }

    public void CancellazioneUfficioProgrammaFormativo(int idPf, string userId)
    {
        try
        {
            var programmaFormativo = _dbContext.ProgrammiFormativi
                .Include(pf => pf.Edizioni.Where(e => e.Attivo))
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == idPf);

            if (programmaFormativo == null)
            {
                _logger.LogWarning("CancellazioneUfficioProgrammaFormativo - PF non trovato, id={IdPf}", idPf);
                return;
            }

            programmaFormativo.IdStato = GeneralUtils.CANCELLAZIONE_UFFICIO;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.UtenteUltimoAggiornamento = userId;
            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;

            foreach (var edizione in programmaFormativo.Edizioni)
            {
                edizione.IdStato = GeneralUtils.CANCELLAZIONE_UFFICIO;
                edizione.DtUltimoAggiornamento = DateTime.Now;
                edizione.UtenteUltimoAggiornamento = userId;
            }

            _dbContext.SaveChanges();
            _logger.LogInformation("CancellazioneUfficioProgrammaFormativo - PF {IdPf} portato in stato CANCELLAZIONE_UFFICIO", idPf);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
        }
    }

    /// <summary>
    /// Aggiorna lo stato del PF e delle sue edizioni a IN_RATIFICA (14) e, se l'evento è in presenza,
    /// invia un'email a tutti i validatori competenti per le aree del PF.
    /// La notifica email utilizza il template DzClassification con codice "EMAILRATIF"
    /// (Val2 = subject, Val3 = body con placeholder {enteFormatore}, {nomeEventoFormativo}, {idEventoFormativo}, {dataInizio}).
    /// </summary>
    public async Task RatificaProgrammaFormativo(int idPf, string userId)
    {
        try
        {
            var programmaFormativo = _dbContext.ProgrammiFormativi
                .Include(pf => pf.Edizioni.Where(e => e.Attivo))
                .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(a => a.Attivo))
                .Include(pf => pf.EnteFormatore)
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == idPf);

            if (programmaFormativo == null)
            {
                _logger.LogWarning("RatificaProgrammaFormativo - PF non trovato, id={IdPf}", idPf);
                return;
            }

            programmaFormativo.IdStato = GeneralUtils.IN_RATIFICA;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.UtenteUltimoAggiornamento = userId;
            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;

            foreach (var edizione in programmaFormativo.Edizioni)
            {
                edizione.IdStato = GeneralUtils.IN_RATIFICA;
                edizione.DtUltimoAggiornamento = DateTime.Now;
                edizione.UtenteUltimoAggiornamento = userId;
            }

            _dbContext.SaveChanges();
            _logger.LogInformation("RatificaProgrammaFormativo - PF {IdPf} portato in stato IN_RATIFICA", idPf);

            if (programmaFormativo.CodiceMetodologiaDidatica == GeneralUtils.CODICEPRESENTE)
            {
                var regioni = programmaFormativo.ProgrammaFormativoAreaPertinenza
                    .Select(a => a.CodRegione2)
                    .ToList();

                var validatori = _dbContext.DatiEntiValidatori
                    .Include(ev => ev.RacUserEntiValidatori)
                    .ThenInclude(r => r.User)
                    .Where(ev => ev.Attivo && regioni.Any(r =>
                        ev.CodideListRegioniCompetenza != null &&
                        ev.CodideListRegioniCompetenza.Contains(r)))
                    .ToList();

                var emailList = validatori
                    .SelectMany(ev => ev.RacUserEntiValidatori.Select(r => r.User.Email))
                    .Where(e => !string.IsNullOrEmpty(e))
                    .Distinct()
                    .ToList();
                
                if (emailList.Any())
                {
                    var dataInizio = programmaFormativo.Edizioni.FirstOrDefault()?.DataInizio
                        .ToString(GeneralUtils.FORMATO_DATA_ITALICA) ?? string.Empty;

                    dynamic dynamicObject = new ExpandoObject();
                    dynamicObject.enteFormatore = programmaFormativo.EnteFormatore?.RagioneSociale ?? string.Empty;
                    dynamicObject.nomeEventoFormativo = programmaFormativo.Titolo ?? string.Empty;
                    dynamicObject.idEventoFormativo = programmaFormativo.IdProgrammaFormativo.ToString();
                    dynamicObject.dataInizio = dataInizio;

                    await SendEmailConfirm("EMAILRATIF", emailList!, dynamicObject);
                    _logger.LogInformation("RatificaProgrammaFormativo - email ratifica inviata per PF {IdPf} a {Count} destinatari", idPf, emailList.Count);
                }
                else
                {
                    _logger.LogWarning("RatificaProgrammaFormativo - nessun validatore trovato per le aree del PF {IdPf}", idPf);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
        }
    }
}
