using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class EdizioneViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public StepsProgrammaFormativoEvento StepsProgrammaFormativoEvento { get; set; } = new ();
    
    public async Task<bool> CreateEdizione(int idProgrammaFormativo, string userId)
    {
        try
        {
            var edizione = new Edizioni();
            edizione.Titolo = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.TitoloEdizione;
            edizione.NumeroMassimoPartedipanti = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.MaxPartecipanti;
            edizione.DataInizio = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.InizioEvento;
            edizione.DataFine = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.FineEvento;
            // Step 5
            edizione.EndpointFad = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.Url;
            edizione.SedeSvolgimento = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.DenominazioneSede;
            edizione.IndirizzoSvolgimento = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.Indirizzo;
            // Step 6
            edizione.EmailSegretaria = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Email;
            edizione.NumeroTelefonoSegreteria = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Telefono;
            edizione.AllegatoEdizione = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Allegato;
            edizione.IdStato = 2;
            //edizione.
            edizione.NoteStato = "";
            edizione.UtenteUltimoAggiornamento = userId;
            edizione.DtUltimoAggiornamento = DateTime.Now;
            edizione.IdProgrammaFormativo = idProgrammaFormativo;
            db.Edizioni.Add(edizione);
            await db.SaveChangesAsync();
            
            var listEdizioneAreaPeritnenza = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.AreaCompetenza
                .Select(areaCompetenza => new EdizioneAreePertinenze()
                {
                    IdEdizione = edizione.IdEdizione, 
                    IdProgrammaFormativoAreaPertinenza = areaCompetenza.Id, 
                    DtInsertimento = DateTime.Now, 
                    UtenteUltimoAggiornamento = userId
                }).ToList();

            db.EdizioneAreePertinenze.AddRange(listEdizioneAreaPeritnenza);

            await db.SaveChangesAsync();
            
            foreach (var docente in StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Docenti)
            {
                if (docente.Id == null)
                {
                    var pfd = new ProgrammiFormativiDocenti()
                    {
                        Nome = docente.Nome,
                        Cognome = docente.Cognome,
                        CodiceFiscale = docente.CodiceFiscale,
                        CodiceRuolo = docente.Ruolo.Codice,
                        TitoloStudio = docente.TitoloStudio.Codice,
                        AllegatoCV = docente.Cv,
                        DataAggiornamentoCV = DateOnly.FromDateTime(DateTime.Now),
                        DtInsertimento = DateTime.Now,
                        IdProgrammaFormativo = edizione.IdProgrammaFormativo ?? 0,
                        FlgVisibilita = false,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.ProgrammiFormativiDocenti.Add(pfd);
                    await db.SaveChangesAsync();
                    
                    var newDocente = new EdizioniDocenti()
                    {
                        IdProgrammaFormativoDocente = pfd.IdProgrammaFormativoDocente,
                        IdEdizione = edizione.IdEdizione,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.EdizioniDocenti.Add(newDocente);
                
                    await db.SaveChangesAsync();
                    
                }
                else
                {
                    var newDocente = new EdizioniDocenti()
                    {
                        IdProgrammaFormativoDocente = docente.Id ?? 0,
                        IdEdizione = edizione.IdEdizione,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.EdizioniDocenti.Add(newDocente);
                
                    await db.SaveChangesAsync();
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
        
    }
    
    public bool LoadEdizione(int id)
    {
        var model = db.Edizioni
            .Include(e => e.AllegatoEdizione)
            .Include(e => e.IndirizzoSvolgimento)
            .Include(e => e.EdizioniDocenti)
                .ThenInclude(edizioniDocenti => edizioniDocenti.ProgrammaFormativoDocente)
            .Include(e => e.ProgrammaFormativo)
                .ThenInclude(ed => ed.ProgrammaFormativoDocente)
            .Include(e => e.EdizioniStoricos)
            .Include(e => e.EdizioniAreePertinenze)
                .ThenInclude(ea => ea.ProgrammaFormativoAreaPertinenza)
            .Include(edizioni => edizioni.ProgrammaFormativo)
                .ThenInclude(pf => pf.ProgrammaFormativoAreaPertinenza)
            .FirstOrDefault(e => e.IdEdizione == id);

        if (model == null)
        {
            return false;
        }
        
        var stato = GetDzGeneric(DzType.CODSTPRFOR, model.IdStato.ToString());
        
        List<dzGenericDTO> listAreaCompetenza = new();
        
        if (model.EdizioniAreePertinenze.Any())
        {
            listAreaCompetenza = model.EdizioniAreePertinenze.Select(eap => new dzGenericDTO()
            {
                Codice =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Codice,
                Valore =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Valore,
                Id = eap.IdProgrammaFormativoAreaPertinenza
            }).ToList();
        }
        
        StepsProgrammaFormativoEvento.Step4ProgrammaFormativo = new Step4ProgrammaFormativo()
        {
            Stato = stato,
            TitoloEdizione = model.Titolo,
            InizioEvento = model.DataInizio,
            FineEvento = model.DataFine,
            MaxPartecipanti = model.NumeroMassimoPartedipanti ?? 0,
            AreaCompetenza = listAreaCompetenza,
            StoricoAreaCompetenza = listAreaCompetenza,
            ListAreaCompetenza = model.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza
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
            MetodologiaDidattica = model.ProgrammaFormativo.CodiceMetodologiaDidatica,
            DenominazioneSede = model.SedeSvolgimento,
            Url = model.EndpointFad,
            Indirizzo = model.IndirizzoSvolgimento
        };

        StepsProgrammaFormativoEvento.Step6ProgrammaFormativo = new Step6ProgrammaFormativo()
        {
            Allegato = model.AllegatoEdizione,
            Email = model.EmailSegretaria,
            Telefono = model.NumeroTelefonoSegreteria,
            Docenti = model.EdizioniDocenti.Where(ed => ed.Attivo).Select(ed => new Docente()
            {
                Id = ed.ProgrammaFormativoDocente.IdProgrammaFormativoDocente,
                Nome = ed.ProgrammaFormativoDocente.Nome,
                Cognome = ed.ProgrammaFormativoDocente.Cognome,
                CodiceFiscale = ed.ProgrammaFormativoDocente.CodiceFiscale,
                Ruolo = GetDzGeneric(DzType.RUOPROGFOR, ed.ProgrammaFormativoDocente.CodiceRuolo),
                TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD,  ed.ProgrammaFormativoDocente.TitoloStudio),
                Cv = db.Allegati.Find(ed.ProgrammaFormativoDocente.IdAllegatoCV),
                StatoAttivo = ed.ProgrammaFormativoDocente.Attivo
            }).ToList(),
            Storico =  model.EdizioniStoricos.Select(pfs => new Storico()
            {
                Data = pfs.DtStoricoInserimento,
                Stato = GetDzGeneric(DzType.CODSTPRFOR, pfs.IdStato.ToString()),
                Utente = pfs.UtenteUltimoAggiornamento
            }).ToList()
        };
        
        StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Storico.Add(new Storico()
        {
            Data = model.DtInsertimento,
            Stato = GetDzGeneric(DzType.CODSTPRFOR, model.IdStato.ToString()),
            Utente = model.UtenteUltimoAggiornamento
        });
        StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Storico = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Storico.OrderBy(s => s.Data).ToList();
        return true;
    }
    
    public bool LoadProgrammaFormativo(int id)
    {
        var model = db.ProgrammiFormativi
            .AsNoTracking()
            .Include(pf => pf.ProgrammaFormativoDocente)
            .ThenInclude(pfd => pfd.AllegatoCV)
            .Include(pf => pf.ProgrammaFormativoAreaPertinenza)
            .FirstOrDefault(x => x.IdProgrammaFormativo == id);

        if (model == null)
        {
            return false;
        }
        
        var listAreePertinenze = (from aree in model.ProgrammaFormativoAreaPertinenza let area = GetDzGeneric(DzType.REGIONI_2, aree.CodRegione2) select new dzGenericDTO() {Codice = area.Codice, Valore = area.Valore, Id = aree.IdProgrammaFormativoAreaPertinenza}).ToList();
        StepsProgrammaFormativoEvento.Step2ProgrammaFormativo = new Step2ProgrammaFormativo()
        {
            AreaCompetenza = listAreePertinenze
        };
        
        StepsProgrammaFormativoEvento.Step3ProgrammaFormativo = new Step3ProgrammaFormativo()
        {
            Responsabile = model.ProgrammaFormativoDocente.Where(pfd => pfd.CodiceRuolo == GeneralUtils.CODICERESPONSABILE.Codice).Select(pfd => new Docente()
            {
                Id = pfd.IdProgrammaFormativoDocente,
               Nome = pfd.Nome,
               Cognome = pfd.Cognome,
               CodiceFiscale = pfd.CodiceFiscale,
               TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD, pfd.TitoloStudio),
               Cv = pfd.AllegatoCV
            }).First(),
            Docenti = model.ProgrammaFormativoDocente.Where(pfd => pfd.CodiceRuolo == GeneralUtils.CODICEDOCENTE.Codice && pfd.FlgVisibilita).Select(pfd => new Docente()
            {
                Id = pfd.IdProgrammaFormativoDocente,
                Nome = pfd.Nome,
                Cognome = pfd.Cognome,
                CodiceFiscale = pfd.CodiceFiscale,
                TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD, pfd.TitoloStudio),
                Cv = pfd.AllegatoCV
            }).ToList()
        };
        StepsProgrammaFormativoEvento.Step5ProgrammaFormativo = new Step5ProgrammaFormativo()
        {
            MetodologiaDidattica = model.CodiceMetodologiaDidatica
        };
        
        return true;
    }
    
    public async Task<bool> UpdateEdizione(int id, string userId)
    {
        try
        {
            var edizione = db.Edizioni
            .Include(e => e.AllegatoEdizione)
            .Include(e => e.IndirizzoSvolgimento)
            .Include(e => e.EdizioniDocenti)
            .ThenInclude(edizioniDocenti => edizioniDocenti.ProgrammaFormativoDocente)
            .Include(e => e.ProgrammaFormativo)
            .ThenInclude(ed => ed.ProgrammaFormativoDocente)
            .Include(e => e.EdizioniStoricos)
            .Include(e => e.EdizioniAreePertinenze)
            .ThenInclude(ea => ea.ProgrammaFormativoAreaPertinenza)
            .Include(edizioni => edizioni.ProgrammaFormativo)
            .ThenInclude(pf => pf.ProgrammaFormativoAreaPertinenza)
            .FirstOrDefault(e => e.IdEdizione == id);
        
            edizione ??= new Edizioni();

            edizione.Titolo = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.TitoloEdizione;
            edizione.NumeroMassimoPartedipanti = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.MaxPartecipanti;
            edizione.DataInizio = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.InizioEvento;
            edizione.DataFine = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.FineEvento;
            // Step 5
            edizione.EndpointFad = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.Url;
            edizione.SedeSvolgimento = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.DenominazioneSede;
            edizione.IndirizzoSvolgimento = StepsProgrammaFormativoEvento.Step5ProgrammaFormativo.Indirizzo;
            // Step 6
            edizione.EmailSegretaria = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Email;
            edizione.NumeroTelefonoSegreteria = StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Telefono;
            edizione.AllegatoEdizione= StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Allegato;
            edizione.IdStato = 2;
            //edizione.
            edizione.UtenteUltimoAggiornamento = userId;
            edizione.DtUltimoAggiornamento = DateTime.Now;

            if (!StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.StoricoAreaCompetenza.SequenceEqual(StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.AreaCompetenza))
            {
                var different = StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.StoricoAreaCompetenza
                    .Except(StepsProgrammaFormativoEvento.Step4ProgrammaFormativo.AreaCompetenza).ToList();
                
                var listEdizioneAreePertinenza = different.Where(i => i.Id == 0)
                    .Select(areaCompetenza => new EdizioneAreePertinenze()
                    {
                        IdEdizione = edizione.IdEdizione, 
                        IdProgrammaFormativoAreaPertinenza = areaCompetenza.Id, 
                        DtInsertimento = DateTime.Now, 
                        UtenteUltimoAggiornamento = userId
                    }).ToList();
                
                db.EdizioneAreePertinenze.AddRange(listEdizioneAreePertinenza);
                
                await db.SaveChangesAsync();

               
                
                var oldEdizioneAreePertinenze = db.EdizioneAreePertinenze
                    .Where(eap => eap.Attivo 
                                  && eap.IdEdizione == edizione.IdEdizione
                                  && different.Where(i => i.Id != 0).Select(i => i.Id).Contains(eap.IdProgrammaFormativoAreaPertinenza)).ToList();

                foreach (var edizioneAree in oldEdizioneAreePertinenze)
                {
                    edizioneAree.Attivo = false;
                    edizioneAree.UtenteUltimoAggiornamento = userId;
                    edizioneAree.DtUltimoAggiornamento = DateTime.Now;
                    db.EdizioneAreePertinenze.Update(edizioneAree);
                }
                
                await db.SaveChangesAsync();
            }
            
            foreach (var docente in StepsProgrammaFormativoEvento.Step6ProgrammaFormativo.Docenti)
            {
                if (docente.Id == null)
                {
                    var pfd = new ProgrammiFormativiDocenti()
                    {
                        Nome = docente.Nome,
                        Cognome = docente.Cognome,
                        CodiceFiscale = docente.CodiceFiscale,
                        CodiceRuolo = docente.Ruolo.Codice,
                        TitoloStudio = docente.TitoloStudio.Codice,
                        AllegatoCV = docente.Cv,
                        DataAggiornamentoCV = DateOnly.FromDateTime(DateTime.Now),
                        DtInsertimento = DateTime.Now,
                        IdProgrammaFormativo = edizione.IdProgrammaFormativo ?? 0,
                        FlgVisibilita = false,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.ProgrammiFormativiDocenti.Add(pfd);
                    await db.SaveChangesAsync();
                    
                    var newDocente = new EdizioniDocenti()
                    {
                        IdProgrammaFormativoDocente = pfd.IdProgrammaFormativoDocente,
                        IdEdizione = edizione.IdEdizione,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.EdizioniDocenti.Add(newDocente);
                
                    await db.SaveChangesAsync();
                    
                }
                else if (docente.StatoAttivo == false)
                {
                    var oldEdizioniDocenti = db.EdizioniDocenti
                        .First(eap => eap.Attivo 
                                      && eap.IdEdizione == edizione.IdEdizione
                                      && eap.IdProgrammaFormativoDocente == (docente.Id ?? 0));
                
                    oldEdizioniDocenti.Attivo = false;
                    oldEdizioniDocenti.UtenteUltimoAggiornamento = userId;
                    oldEdizioniDocenti.DtUltimoAggiornamento = DateTime.Now;
                    db.EdizioniDocenti.Update(oldEdizioniDocenti);
                    await db.SaveChangesAsync();
                }
                else
                {
                    var oldEdizioniDocenti = db.EdizioniDocenti
                        .First(eap => eap.Attivo && eap.IdEdizioneDocente == docente.Id);
                    var programmiFormativiDocenti =
                        db.ProgrammiFormativiDocenti.Find(oldEdizioniDocenti.IdProgrammaFormativoDocente);

                    programmiFormativiDocenti.Nome = docente.Nome;
                    programmiFormativiDocenti.Cognome = docente.Cognome;
                    programmiFormativiDocenti.CodiceFiscale = docente.CodiceFiscale;
                    programmiFormativiDocenti.TitoloStudio = docente.TitoloStudio.Codice;
                    programmiFormativiDocenti.AllegatoCV = docente.Cv;
                    programmiFormativiDocenti.DataAggiornamentoCV = DateOnly.FromDateTime(DateTime.Now);
                    programmiFormativiDocenti.DtUltimoAggiornamento = DateTime.Now;
                    programmiFormativiDocenti.UtenteUltimoAggiornamento = userId;
                    db.ProgrammiFormativiDocenti.Update(programmiFormativiDocenti);
                    await db.SaveChangesAsync();
                }
            }
            
            db.Edizioni.Update(edizione);
            await db.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
    }
}