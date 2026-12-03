using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class ProgrammaFormativoViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public StepsProgrammaFormativoEvento StepsProgrammaFormativoEvento { get; set; } = new ();
    
    public async Task LoadProgrammaFormativo(int id)
    {
        var model = db.ProgrammiFormativi
            .AsNoTracking().AsSplitQuery()
            .Include(pf => pf.ProgrammaFormativoDocente.Where(pfd => pfd.Attivo))
            .ThenInclude(pfd => pfd.AllegatoCV)
            .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(pfa => pfa.Attivo))
            .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(pfga => pfga.Attivo))
            .Include(pf => pf.AllegatoProgrammaFormativo)
            .Include(pf => pf.NormeRiferimento)
            .Include(pf => pf.Edizioni.Where(e => e.Attivo))
            .Include(pf => pf.ProgrammiFormativiStoricos)
            .Include(pf => pf.EnteFormatore)
            .FirstOrDefault(x => x.IdProgrammaFormativo == id);
        
        if (model != null)
        {
            var b = db.v_cfg_pf_gruppi_animali.OrderBy(v => v.Ordine);
            
            var ruoloDestinazione = GetDzGeneric(DzType.RUODESTFOR, model.CodiceRuoloDestinazione);
            var stato = GetDzGeneric(DzType.CODSTPRFOR, model.IdStato.ToString());
            var dzc = new DtoClassification(db);
            StepsProgrammaFormativoEvento.Step1ProgrammaFormativo = new Step1ProgrammaFormativo()
            {
                Norma = new dzGenericDTO()
                {
                    Codice = model.NormeRiferimento.IdNormaRiferimento.ToString(), 
                    Valore = model.NormeRiferimento.Nome
                },
                Titolo = model.Titolo,
                RuoloDestinazione = ruoloDestinazione,
                TipologiaProduzione = model.TipoProduzione,
                Stato = stato,
                IdEnteFormatore = model.IdEnteFormatore,
                EnteFormatore = new EnteFormatore()
                {
                    CodiceTipologia = model.EnteFormatore.CodiceTipologia,
                    RagioneSociale = model.EnteFormatore.RagioneSociale,
                    CodiceFiscale = model.EnteFormatore.CodiceFiscale,
                    PartitaIva = model.EnteFormatore.PartitaIva,
                    EmailSop = model.EnteFormatore.EmailSop,
                    NomeRefSegr = model.EnteFormatore.NomeRefSegr,
                    CognomeRefSegr = model.EnteFormatore.CognomeRefSegr,
                    NumTelefonoSop = model.EnteFormatore.NumTelefonoSop
                },
                FlagEstero = model.FlagGestioneEsterna,
                TipologiaEnteFormatore = dzc.GetAll(DzType.CDTIPENFOR)
            };
            
            var metodologiaDidattica =  GetDzGeneric(DzType.MET_DIDATT, model.CodiceMetodologiaDidatica);
            var tipologiaVerificaFinale = GetDzGeneric(DzType.TP_VER_FIN,model.CodiceTipoVerificaFinale);
            var listAreaCompetenza = new List<dzGenericDTO>();
            foreach (var area in model.ProgrammaFormativoAreaPertinenza.Where(x => x.Attivo))
            {
                var areaCompetenza =  GetDzGeneric(DzType.REGIONI_2, area.CodRegione2);
                listAreaCompetenza.Add(areaCompetenza);
            }
            
            StepsProgrammaFormativoEvento.Step2ProgrammaFormativo = new Step2ProgrammaFormativo()
            {
                AreaCompetenza = listAreaCompetenza,
                FlgRiduzioneOrario20 = model.FlgRiduzioneOrario20 ?? false,
                FlgRiduzioneOrario30 = model.FlgRiduzioneOrario30 ?? false,
                MetodologiaDidattica = metodologiaDidattica,
                GruppiSelezionati = model.ProgrammaFormativoGruppoAnimale.Where(x => x.Attivo).Select(pfga => new GroupData()
                {
                    Codice = pfga.CodiceGruppoAnimale,
                    Valore = b.FirstOrDefault(e => e.Codice == pfga.CodiceGruppoAnimale)?.Valore
                }).ToList(),
            };
            
            StepsProgrammaFormativoEvento.Step3ProgrammaFormativo = new Step3ProgrammaFormativo()
            {
                TipologiaVerificaFinale = tipologiaVerificaFinale,
                DataPresentazioneProgramma = model.DataPresentazione ?? DateTime.Now,
                Allegato = model.AllegatoProgrammaFormativo,
                Responsabile = !model.ProgrammaFormativoDocente.IsNullOrEmpty() ? model.ProgrammaFormativoDocente.Where(pfd => pfd.CodiceRuolo == GeneralUtils.CODICERESPONSABILE.Codice).Select(pfd => new Docente()
                {
                   Nome = pfd.Nome,
                   Cognome = pfd.Cognome,
                   CodiceFiscale = pfd.CodiceFiscale,
                   TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD, pfd.TitoloStudio),
                   Cv = pfd.AllegatoCV
                }).First() : new Docente(),
                Docenti = model.ProgrammaFormativoDocente.Where(pfd => pfd.CodiceRuolo == GeneralUtils.CODICEDOCENTE.Codice && pfd.FlgVisibilita).Select(pfd => new Docente()
                {
                    Nome = pfd.Nome,
                    Cognome = pfd.Cognome,
                    CodiceFiscale = pfd.CodiceFiscale,
                    TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD, pfd.TitoloStudio),
                    Cv = pfd.AllegatoCV
                }).ToList(),
                Storico = model.ProgrammiFormativiStoricos.Select(pfs => new Storico()
                {
                     Data = pfs.DtStoricoInserimento,
                     Stato = GetDzGeneric(DzType.CODSTPRFOR, pfs.IdStato.ToString()),
                     Utente = pfs.IdUserUtimoAggiornamentoStato,
                     NoteStato = pfs.NoteStato
                }).ToList(),
                Edizioni = model.Edizioni.Select(e => new Edizione()
                {
                    Id = e.IdEdizione,
                    Titolo = e.Titolo,
                    Denominazione = e.SedeSvolgimento,
                    Fad = e.EndpointFad,
                    Inizio = e.DataInizio,
                    Fine = e.DataFine,
                    Stato = GetDzGeneric(DzType.CODSTPRFOR, e.IdStato.ToString())
                }).ToList()
            };
            StepsProgrammaFormativoEvento.Step3ProgrammaFormativo.Storico.Add(new Storico()
            {
                Data = model.DataUltimoAggiornamentoStato,
                NoteStato = model.NoteStato,
                Stato = GetDzGeneric(DzType.CODSTPRFOR, model.IdStato.ToString()),
                Utente = model.IdUserUtimoAggiornamentoStato
            });

            StepsProgrammaFormativoEvento.Step3ProgrammaFormativo.Storico = StepsProgrammaFormativoEvento.Step3ProgrammaFormativo.Storico.OrderBy(s => s.Data).ToList();
            foreach (var storico in StepsProgrammaFormativoEvento.Step3ProgrammaFormativo.Storico)
            {
                var utente = _dbContext.Users.Find(storico.Utente);
                if (utente != null)
                {
                    storico.Utente = utente.Nome + " " + utente.Cognome;
                }
            }
        }
        
        if (model.Edizioni.FirstOrDefault() != null)
        {
            var modelEdizioni = db.Edizioni.AsSplitQuery().AsNoTracking()
            .Include(e => e.AllegatoEdizione)
            .Include(e => e.SoggettoFormato)
            .Include(e => e.IndirizzoSvolgimento)
            .Include(e => e.EdizioniDocenti.Where(i => i.Attivo))
                .ThenInclude(edizioniDocenti => edizioniDocenti.ProgrammaFormativoDocente)
            .Include(e => e.ProgrammaFormativo)
                .ThenInclude(ed => ed.ProgrammaFormativoDocente.Where(i => i.Attivo))
            .Include(e => e.EdizioniStoricos)
            .Include(e => e.EdizioniAreePertinenze.Where(i => i.Attivo))
                .ThenInclude(ea => ea.ProgrammaFormativoAreaPertinenza)
            .Include(edizioni => edizioni.ProgrammaFormativo)
                .ThenInclude(pf => pf.ProgrammaFormativoAreaPertinenza.Where(i => i.Attivo))
            .FirstOrDefault(e => e.IdEdizione == model.Edizioni.FirstOrDefault().IdEdizione);

            if (modelEdizioni != null)
            {
                var statoEdizione = GetDzGeneric(DzType.CODSTPRFOR, modelEdizioni.IdStato.ToString());
            
                List<dzGenericDTO> listAreaCompetenzaEdizione = new();
                
                if (modelEdizioni.EdizioniAreePertinenze.Any())
                {
                    listAreaCompetenzaEdizione = modelEdizioni.EdizioniAreePertinenze.Select(eap => new dzGenericDTO()
                    {
                        Codice =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Codice,
                        Valore =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Valore,
                        Id = eap.IdProgrammaFormativoAreaPertinenza
                    }).ToList();
                }
                
                StepsProgrammaFormativoEvento.Step4ProgrammaFormativo = new Step4ProgrammaFormativo()
                {
                    Id = modelEdizioni.IdEdizione,
                    Stato = statoEdizione,
                    TitoloEdizione = modelEdizioni.Titolo,
                    InizioEvento = modelEdizioni.DataInizio,
                    FineEvento = modelEdizioni.DataFine,
                    MaxPartecipanti = modelEdizioni.NumeroMassimoPartedipanti ?? 0,
                    AreaCompetenza = listAreaCompetenzaEdizione,
                    StoricoAreaCompetenza = listAreaCompetenzaEdizione,
                    ListSoggettiFormati = modelEdizioni.SoggettoFormato.Where(sf => sf.Attivo).ToList(),
                    ListAreaCompetenza = modelEdizioni.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza
                        .Select(pfap => new dzGenericDTO()
                        {
                            Codice =  GetDzGeneric(DzType.REGIONI_2, pfap.CodRegione2).Codice,
                            Valore =  GetDzGeneric(DzType.REGIONI_2, pfap.CodRegione2).Valore,
                            Id = pfap.IdProgrammaFormativoAreaPertinenza
                        }
                            ).ToList()
                };

                StepsProgrammaFormativoEvento.Step5ProgrammaFormativo = new Step5ProgrammaFormativo()
                {
                    MetodologiaDidattica = modelEdizioni.ProgrammaFormativo.CodiceMetodologiaDidatica,
                    DenominazioneSede = modelEdizioni.SedeSvolgimento,
                    Url = modelEdizioni.EndpointFad ?? "",
                    Indirizzo = modelEdizioni.IndirizzoSvolgimento ?? new Indirizzi()
                };

                StepsProgrammaFormativoEvento.Step6ProgrammaFormativo = new Step6ProgrammaFormativo()
                {
                    Allegato = modelEdizioni.AllegatoEdizione,
                    Email = modelEdizioni.EmailSegretaria,
                    Telefono = modelEdizioni.NumeroTelefonoSegreteria,
                    Docenti = modelEdizioni.EdizioniDocenti.Where(ed => ed.Attivo).Select(ed => new Docente()
                    {
                        Id = ed.ProgrammaFormativoDocente.IdProgrammaFormativoDocente,
                        Nome = ed.ProgrammaFormativoDocente.Nome,
                        Cognome = ed.ProgrammaFormativoDocente.Cognome,
                        CodiceFiscale = ed.ProgrammaFormativoDocente.CodiceFiscale,
                        Ruolo = GetDzGeneric(DzType.RUOPROGFOR, ed.ProgrammaFormativoDocente.CodiceRuolo),
                        TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD,  ed.ProgrammaFormativoDocente.TitoloStudio),
                        Cv = db.Allegati.Find(ed.ProgrammaFormativoDocente.IdAllegatoCV),
                        StatoAttivo = ed.ProgrammaFormativoDocente.Attivo
                    }).ToList()
                };
            }
        }
        
    }
    
    public bool RemoveEdizione(int id)
    {
        var edizione = db.Edizioni.Find(id);
        edizione.Attivo = false;
        edizione.IdStato = 99;
        edizione.UtenteUltimoAggiornamento = "b";
        try
        {
            db.SaveChanges();
            return true;
        }
        catch (Exception e)
        {
            return false;
        }
            
    }
    
    public DzClassification GetInfoRiduzione(string codice)
    {
        return db.DzClassification.FirstOrDefault(dzc => dzc.Attivo == true && dzc.Val1.Equals(codice) && dzc.Codice == "INFO_RIDUZ");
    }
    
    public string InfoMessage()
    {
        return db.DzClassification.FirstOrDefault(dzc => dzc.Attivo == true && dzc.Codice == "INFOTOLTIP" && dzc.Val1 == "S1RUOLOMAN")?.Val3 ?? string.Empty;
    }
    
    public string InfoMessageTipologiaProduzione()
    {
        return db.DzClassification.FirstOrDefault(dzc => dzc.Attivo == true && dzc.Codice == "INFOTOLTIP" && dzc.Val1 == "S1TIPOPROD")?.Val3 ?? string.Empty;
    }
    
    public string InfoMessageGruppoAnimali()
    {
        return db.DzClassification.FirstOrDefault(dzc => dzc.Attivo == true && dzc.Codice == "INFOTOLTIP" && dzc.Val1 == "S2GRPANIMA")?.Val3 ?? string.Empty;
    }
    
    public string InfoMessage30Giorni()
    {
        return db.DzClassification.FirstOrDefault(dzc => dzc.Attivo == true && dzc.Codice == "INFOTOLTIP" && dzc.Val1 == "S4DTINI30G")?.Val3 ?? string.Empty;
    }
    
    public List<V_cfg_pf_gruppi_animali> GetGruppoSpecie(string codice)
    {
        return db.v_cfg_pf_gruppi_animali.Where(v => v.Cod_Ruolo_Destinatario == codice).OrderBy(v => v.Ordine).ToList();
    }
    
    public string infoValidazione()
    {
        return "INFO VALIDAZIONE";
    }
    
    public void LoadSoggettiFormati(int idEdizione)
    {
        var model = db.SoggettiFormati.Where(sf => sf.Attivo && sf.IdEdizione == idEdizione).ToList();
        StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.ListSoggettiFormati = model;
    }
    
    public void RemoveSoggettiFormati(int idEdizione)
    {
        var model = db.SoggettiFormati.Where(sf => sf.Attivo && sf.IdEdizione == idEdizione).ToList();
        foreach (var soggettiFormati in model)
        {
            soggettiFormati.Attivo = false;
        }
        db.SaveChanges();
        StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.ListSoggettiFormati = new List<SoggettiFormati>();
    }
}