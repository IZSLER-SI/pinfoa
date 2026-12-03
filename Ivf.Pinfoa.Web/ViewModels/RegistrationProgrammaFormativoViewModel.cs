using System.Linq.Dynamic.Core;
using System.Runtime.Intrinsics.Arm;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.ViewModels;

public class RegistrationProgrammaFormativoViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public StepsProgrammaFormativoEvento StepsProgrammaFormativoEvento { get; set; } = new ();
    
    
    public int SaveProgrammaFormativoSimple(Step1ProgrammaFormativo model, SweetAlertService sweetAlertService, string userId, int idEnteFormatore, int id = 0)
    {
        try
        {
            ProgrammiFormativi programma;
            if (id == 0)
            {
                programma = CreateProgrammaFormativo(model);
            }
            else
            {
                programma = Find(id);
                programma = UpdateProgrammaFormativo(model, programma);
            }
            
            programma = AddDefaultValue(programma, userId, idEnteFormatore);
            
            if (id == 0)
            {
                db.ProgrammiFormativi.Add(programma);
            }
            else
            {
                db.ProgrammiFormativi.Update(programma);
            }
            
            db.SaveChanges();

            return programma.IdProgrammaFormativo;
        }
        catch (Exception ex)
        {
            HandleException(ex, sweetAlertService);
            return 0;
        }
    }

    public void SaveProgrammaFormativoSimple2(StepsProgrammaFormativoEvento model, SweetAlertService sweetAlertService, int id, string userId, int idEnteFormatore)
    {
        try
        {
            var programma = Find(id);
            // step 2
            programma.FlgRiduzioneOrario20 = model.Step2ProgrammaFormativo.FlgRiduzioneOrario20;
            programma.FlgRiduzioneOrario30 = model.Step2ProgrammaFormativo.FlgRiduzioneOrario30;
            programma.CodiceMetodologiaDidatica = model.Step2ProgrammaFormativo.MetodologiaDidattica?.Codice;
            //aggiuntivi
            programma = AddDefaultValue(programma, userId, idEnteFormatore);
            
            db.ProgrammiFormativi.Update(programma);
            db.SaveChanges();

            var areaCompetenzaInsert = AreaCompetenzaProgrammaFormativi(model.Step2ProgrammaFormativo, programma.IdProgrammaFormativo, userId);
            
            if (!areaCompetenzaInsert)
            {
                HandleException(new Exception(), sweetAlertService);
            }
            
            var listAreaCompetenza = new List<dzGenericDTO>();

            var areeCompetenzePresenti = db.ProgrammiFormativi
                .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(i => i.Attivo))
                .First(pf => pf.IdProgrammaFormativo == id);
            
            foreach (var area in areeCompetenzePresenti.ProgrammaFormativoAreaPertinenza)
            {
                if (area.Attivo)
                {
                    var areaCompetenzaDz =  GetDzGeneric(DzType.REGIONI_2, area.CodRegione2);
                    var areaCompetenza = new dzGenericDTO()
                    {
                        Codice = areaCompetenzaDz.Codice,
                        Valore = areaCompetenzaDz.Valore,
                        Id = area.IdProgrammaFormativoAreaPertinenza
                    };
                    listAreaCompetenza.Add(areaCompetenza);
                }
                
            }

            model.Step2ProgrammaFormativo.AreaCompetenza = listAreaCompetenza;
            model.Step2ProgrammaFormativo.AreaCompetenzaStorico = listAreaCompetenza;
            
            var gruppiSelezionati = GruppiSelezionatiProgrammaFormativi(model.Step2ProgrammaFormativo, programma.IdProgrammaFormativo, userId);
            
            if (!gruppiSelezionati)
            {
                HandleException(new Exception(), sweetAlertService);
            }
            
            var vCfgPfGruppiAnimalis = db.v_cfg_pf_gruppi_animali.OrderBy(v => v.Ordine);
            var groupedData = vCfgPfGruppiAnimalis.Select(gs => new GroupData()
            {
                Codice = gs.Codice,
                Valore = gs.Valore,
                Padre = gs.Codice_Padre,
                HasChildren = vCfgPfGruppiAnimalis.Any(g => g.Codice_Padre == gs.Codice)
            }).ToList();
            
            var gruppiPresenti = db.ProgrammiFormativi
                .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(i => i.Attivo))
                .First(pf => pf.IdProgrammaFormativo == id);
            
            var listGruppi = gruppiPresenti.ProgrammaFormativoGruppoAnimale.Where(i => i.Attivo).Select(pfga => new GroupData()
            {
                Id = pfga.IdProgrammaFormativoGruppoAnimale,
                Codice = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Codice,
                HasChildren = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).HasChildren,
                Padre = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Padre,
                Valore = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Valore,
                Data = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Data
            }).ToList();

            model.Step2ProgrammaFormativo.GruppiSelezionati = listGruppi;
            model.Step2ProgrammaFormativo.GruppiSelezionatiStorico = listGruppi;

        }
        catch (Exception ex)
        {
            HandleException(ex, sweetAlertService);
        }
    }
    
    public void SaveProgrammaFormativoSimple3(StepsProgrammaFormativoEvento model, SweetAlertService sweetAlertService, string userId, int idEnteFormatore, int id)
    {
        try
        {
            var programma = Find(id);
            // step 3
            programma.CodiceTipoVerificaFinale = model.Step3ProgrammaFormativo.TipologiaVerificaFinale?.Codice;
            programma.DataPresentazione = DateTime.Now;
            programma.AllegatoProgrammaFormativo = model.Step3ProgrammaFormativo.Allegato;
            //aggiuntivi
            programma = AddDefaultValue(programma, userId, idEnteFormatore);
            
            db.ProgrammiFormativi.Update(programma);
            db.SaveChanges();

            if (model.Step3ProgrammaFormativo.Responsabile.Id is 0 or null)
            {
                var programmiFormativiDocente = CreateResponsabileProgrammaFormativo(model.Step3ProgrammaFormativo, programma.IdProgrammaFormativo, userId);
                db.ProgrammiFormativiDocenti.Add(programmiFormativiDocente);
                db.SaveChanges();
                model.Step3ProgrammaFormativo.Responsabile.Id = programmiFormativiDocente.IdProgrammaFormativoDocente;
            }
            else
            {
                var programmiFormativiDocente = db.ProgrammiFormativiDocenti.Find(model.Step3ProgrammaFormativo.Responsabile.Id);
                
                if (programmiFormativiDocente == null) return;
                
                programmiFormativiDocente.Nome = model.Step3ProgrammaFormativo.Responsabile.Nome;
                programmiFormativiDocente.Cognome = model.Step3ProgrammaFormativo.Responsabile.Cognome;
                programmiFormativiDocente.CodiceFiscale = model.Step3ProgrammaFormativo.Responsabile.CodiceFiscale;
                programmiFormativiDocente.CodiceRuolo = model.Step3ProgrammaFormativo.Responsabile.Ruolo.Codice;
                programmiFormativiDocente.TitoloStudio = model.Step3ProgrammaFormativo.Responsabile.TitoloStudio.Codice;
                
                programmiFormativiDocente.DataAggiornamentoCV = DateOnly.FromDateTime(DateTime.Now);
                programmiFormativiDocente.DtUltimoAggiornamento = DateTime.Now;
                programmiFormativiDocente.IdProgrammaFormativo = programma.IdProgrammaFormativo;
                programmiFormativiDocente.FlgVisibilita = true;
                programmiFormativiDocente.UtenteUltimoAggiornamento = userId;

                if (model.Step3ProgrammaFormativo.Responsabile.Cv.IdAllegati == 0)
                {
                    programmiFormativiDocente.AllegatoCV = model.Step3ProgrammaFormativo.Responsabile.Cv;
                }
                
                db.ProgrammiFormativiDocenti.Update(programmiFormativiDocente);
                db.SaveChanges();
            }
        }
        catch (Exception ex)
        {
            HandleException(ex, sweetAlertService);
        }
    }
    
    public int SaveProgrammaFormativoSimple4(StepsProgrammaFormativoEvento model, SweetAlertService sweetAlertService, string userId, int idProgrammaFormativo)
    {
        try
        {
            Edizioni edizione = (model.Step4ProgrammaFormativo.Id == 0 ? new() : db.Edizioni.Find(model.Step4ProgrammaFormativo.Id)) ??  new();
            
            // step 4
            edizione.Titolo = model.Step1ProgrammaFormativo.Titolo;
            edizione.NumeroMassimoPartedipanti = model.Step4ProgrammaFormativo.MaxPartecipanti;
            edizione.DataInizio = model.Step4ProgrammaFormativo.InizioEvento;
            edizione.DataFine = model.Step4ProgrammaFormativo.FineEvento;

            if (model.Step4ProgrammaFormativo.Id == 0)
            {
                edizione.IdProgrammaFormativo = idProgrammaFormativo;
                edizione.IdStato = 1;
                edizione.UtenteUltimoAggiornamento = userId;
                edizione.DtUltimoAggiornamento = DateTime.Now;
                edizione.DtInsertimento = DateTime.Now;
                db.Edizioni.Add(edizione);
                db.SaveChanges();
            }
            else
            {
                if(edizione.IdStato != 2 && edizione.IdStato != 11)
                { 
                    edizione.IdStato = 1;
                }
                edizione.UtenteUltimoAggiornamento = userId;
                edizione.DtUltimoAggiornamento = DateTime.Now;
                edizione.DtInsertimento = DateTime.Now;
                db.Edizioni.Update(edizione);
                db.SaveChanges();
            }

            model.Step4ProgrammaFormativo.Id = edizione.IdEdizione;
            
            if (!model.Step4ProgrammaFormativo.StoricoAreaCompetenza.SequenceEqual(model.Step4ProgrammaFormativo.AreaCompetenza))
            {
                var removed = model.Step4ProgrammaFormativo.StoricoAreaCompetenza
                    .Except(model.Step4ProgrammaFormativo.AreaCompetenza).ToList();
               
                var added = model.Step4ProgrammaFormativo.AreaCompetenza
                    .Except(model.Step4ProgrammaFormativo.StoricoAreaCompetenza).ToList();

                foreach (var areeselected in removed)
                {
                    var oldEdizioneAreePertinenze = db.EdizioneAreePertinenze
                        .FirstOrDefault(eap => eap.Attivo 
                                      && eap.IdEdizione == edizione.IdEdizione
                                      && areeselected.Id == eap.IdProgrammaFormativoAreaPertinenza);
                    // SI SPACCA QUA
                    if (oldEdizioneAreePertinenze == null)
                    {
                        continue;
                    }
                    
                    oldEdizioneAreePertinenze.Attivo = false;
                    oldEdizioneAreePertinenze.UtenteUltimoAggiornamento = userId;
                    oldEdizioneAreePertinenze.DtUltimoAggiornamento = DateTime.Now;
                    db.EdizioneAreePertinenze.Update(oldEdizioneAreePertinenze);
                    db.SaveChanges();
                }
                
                foreach (var areeselected in added)
                {
                    var newEdizioneAreePertinenze = new EdizioneAreePertinenze()
                    {
                        IdEdizione = edizione.IdEdizione,
                        IdProgrammaFormativoAreaPertinenza = areeselected.Id,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.EdizioneAreePertinenze.Add(newEdizioneAreePertinenze);
                    db.SaveChanges();
                }
                
                List<dzGenericDTO> listAreaCompetenzaEdizione = new();

                var modelEdizioni = db.Edizioni
                    .Include(e => e.EdizioniAreePertinenze.Where(eap => eap.Attivo))
                    .First(e => e.IdEdizione == model.Step4ProgrammaFormativo.Id);
                
                if (modelEdizioni.EdizioniAreePertinenze.Any())
                {
                    listAreaCompetenzaEdizione = modelEdizioni.EdizioniAreePertinenze.Select(eap => new dzGenericDTO()
                    {
                        Codice =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Codice,
                        Valore =  GetDzGeneric(DzType.REGIONI_2, eap.ProgrammaFormativoAreaPertinenza.CodRegione2).Valore,
                        Id = eap.IdProgrammaFormativoAreaPertinenza
                    }).ToList();
                }

                model.Step4ProgrammaFormativo.AreaCompetenza = listAreaCompetenzaEdizione;
                model.Step4ProgrammaFormativo.StoricoAreaCompetenza = listAreaCompetenzaEdizione;
            }
            
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            sweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Registrazione",
                Text = "Si sono verificati dei problemi, riprovare più tardi.",
                DangerMode = true,
                Button = new { Text = "Chiudi" }
            });
            return 0;
        }
    }
    
    public int SaveProgrammaFormativoSimple5(StepsProgrammaFormativoEvento model, SweetAlertService sweetAlertService, string userId)
    {
        try
        {
            var edizione = db.Edizioni.Find(model.Step4ProgrammaFormativo.Id);
            // step 4
            edizione.EndpointFad = model.Step5ProgrammaFormativo.Url;
            edizione.SedeSvolgimento = model.Step5ProgrammaFormativo.DenominazioneSede;
            model.Step5ProgrammaFormativo.Indirizzo.UtenteUltimoAggiornamento = userId;
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.Cap))
            {
                model.Step5ProgrammaFormativo.Indirizzo.Cap = "00000";
            }
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.CodiceProvincia))
            {
                model.Step5ProgrammaFormativo.Indirizzo.CodiceProvincia = "  ";
            }
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.Civico))
            {
                model.Step5ProgrammaFormativo.Indirizzo.Civico = string.Empty;
            }
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.Nazione))
            {
                model.Step5ProgrammaFormativo.Indirizzo.Nazione = "ITALIA";
            }
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.Indirizzo))
            {
                model.Step5ProgrammaFormativo.Indirizzo.Indirizzo = string.Empty;
            }
            if(string.IsNullOrEmpty(model.Step5ProgrammaFormativo.Indirizzo.Comune))
            {
                model.Step5ProgrammaFormativo.Indirizzo.Comune = string.Empty;
            }
            edizione.IndirizzoSvolgimento = model.Step5ProgrammaFormativo.Indirizzo;
            if(edizione.IdStato != 2 && edizione.IdStato != 11)
            { 
                edizione.IdStato = 1;
            }
            edizione.UtenteUltimoAggiornamento = userId;
            edizione.DtUltimoAggiornamento = DateTime.Now;
            edizione.DtInsertimento = DateTime.Now;
            db.Edizioni.Update(edizione);
            db.SaveChanges();
            
            return 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            sweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Registrazione",
                Text = "Si sono verificati dei problemi, riprovare più tardi.",
                DangerMode = true,
                Button = new { Text = "Chiudi" }
            });
            return 0;
        }
    }
    
    public int SaveProgrammaFormativoSimple6(StepsProgrammaFormativoEvento model, SweetAlertService sweetAlertService, string userId)
    {
        try
        {
            var result = 99;
            var edizione = db.Edizioni.Find(model.Step4ProgrammaFormativo.Id);
            // step 6
            edizione.EmailSegretaria = model.Step6ProgrammaFormativo.Email;
            edizione.NumeroTelefonoSegreteria = model.Step6ProgrammaFormativo.Telefono;
            edizione.AllegatoEdizione = model.Step6ProgrammaFormativo.Allegato;
            edizione.IdStato = 2;
            edizione.UtenteUltimoAggiornamento = userId;
            edizione.DtUltimoAggiornamento = DateTime.Now;
            edizione.DtInsertimento = DateTime.Now;
            edizione.DtAssunzioneResponsabilita = model.Step6ProgrammaFormativo.DtAssunzioneResponsabilita;
            db.Edizioni.Update(edizione);
            db.SaveChanges();
            
            _logger.LogInformation("Inizio gestione docenti per edizione {IdEdizione}", edizione.IdEdizione);
            _logger.LogInformation("Docenti selezionati totali: {Count}", model.Step6ProgrammaFormativo.DocentiSelezionati.Count);
            _logger.LogInformation("Docenti attivi: {Count}", model.Step6ProgrammaFormativo.DocentiSelezionati.Count(d => d.StatoAttivo));
            
            foreach (var docente in model.Step6ProgrammaFormativo.DocentiSelezionati)
            {
                _logger.LogDebug("Docente: CF {CF} - Id: {Id}, StatoAttivo: {StatoAttivo}", 
                    LogHelper.Maschera(docente.CodiceFiscale), docente.Id, docente.StatoAttivo);
            }
            
            _logger.LogInformation("Carico docenti pre-esistenti dal DB per programma formativo {IdProgramma}", model.Step1ProgrammaFormativo.Id);
            var docentiPersistenti = db.ProgrammiFormativiDocenti.Include(pdf => pdf.EdizioneDocente.Where(ed  => ed.Attivo))
                .Where(pfd => pfd.IdProgrammaFormativo == model.Step1ProgrammaFormativo.Id && pfd.Attivo).ToList();

            // Crea lista di ID dei docenti ATTIVI selezionati
            List<int> listaIdDocentiAttivi = model.Step6ProgrammaFormativo.DocentiSelezionati
                .Where(d => d.StatoAttivo && d.Id.HasValue && d.Id.Value > 0)
                .Select(d => d.Id.Value)
                .ToList();
            
            _logger.LogInformation("ID Docenti attivi selezionati: {Ids}", string.Join(", ", listaIdDocentiAttivi));

            // Gestione docenti da disattivare (presenti nel DB ma non più selezionati o marcati come inattivi)
            foreach (var docTemp in docentiPersistenti)
            {
                int idDpf = docTemp.IdProgrammaFormativoDocente;
                _logger.LogInformation("Controllo docente persistente con ID: {IdDocente}", idDpf);
                
                if(!listaIdDocentiAttivi.Contains(idDpf))
                {
                    _logger.LogInformation("Docente {IdDocente} da disattivare - non presente nella lista attivi", idDpf);
                    docTemp.Attivo = false;
                    docTemp.DtUltimoAggiornamento = DateTime.Now;
                    docTemp.UtenteUltimoAggiornamento = userId;
                    db.ProgrammiFormativiDocenti.Update(docTemp);
                    db.SaveChanges();
                    foreach (var docenteEdizione in docTemp.EdizioneDocente)
                    {
                        docenteEdizione.Attivo = false;
                        docenteEdizione.DtUltimoAggiornamento = DateTime.Now;
                        docenteEdizione.UtenteUltimoAggiornamento = userId;
                        db.EdizioniDocenti.Update(docenteEdizione);
                        db.SaveChanges();
                    }
                    _logger.LogInformation("Docente {IdDocente} disattivato con successo", idDpf);
                }
            }
            
            // Gestione docenti attivi (nuovi o aggiornamenti)
            foreach (var docente in model.Step6ProgrammaFormativo.DocentiSelezionati.Where(dc => dc.StatoAttivo))
            {
                _logger.LogInformation("Processo docente attivo: {Nome} {Cognome} - ID: {Id}", 
                    docente.Nome, docente.Cognome, docente.Id);
                    
                if (docente.Id == null || docente.Id == 0)
                {
                    _logger.LogInformation("Inserimento nuovo docente: {Nome} {Cognome}", docente.Nome, docente.Cognome);
                    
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
                    db.SaveChanges();
                    
                    _logger.LogInformation("Nuovo docente salvato con ID: {IdDocente}", pfd.IdProgrammaFormativoDocente);
                    
                    var newDocente = new EdizioniDocenti()
                    {
                        IdProgrammaFormativoDocente = pfd.IdProgrammaFormativoDocente,
                        IdEdizione = edizione.IdEdizione,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = userId
                    };
                    
                    db.EdizioniDocenti.Add(newDocente);
                    db.SaveChanges();
                    
                    _logger.LogInformation("Collegamento EdizioneDocente creato per docente {IdDocente} ed edizione {IdEdizione}", 
                        pfd.IdProgrammaFormativoDocente, edizione.IdEdizione);
                }
                else // Docente già esistente, aggiornamento
                {
                    _logger.LogInformation("Aggiornamento docente esistente con ID: {IdDocente}", docente.Id);
                    
                    if (edizione.EdizioniDocenti != null)
                    {
                        if (edizione.EdizioniDocenti.Any(ed => ed.IdProgrammaFormativoDocente == docente.Id && ed.IdEdizione == edizione.IdEdizione && ed.Attivo))
                        {
                            _logger.LogInformation("Docente {IdDocente} già collegato all'edizione {IdEdizione}, aggiorno dati", 
                                docente.Id, edizione.IdEdizione);
                            
                            var docenteToUpdate = db.ProgrammiFormativiDocenti.Find(docente.Id);
                            if (docenteToUpdate == null)
                            {
                                _logger.LogWarning("Docente {IdDocente} non trovato nel DB, skip", docente.Id);
                                continue;
                            }
                            docenteToUpdate.Nome = docente.Nome;
                            docenteToUpdate.Cognome = docente.Cognome;
                            docenteToUpdate.CodiceFiscale = docente.CodiceFiscale;
                            docenteToUpdate.CodiceRuolo = docente.Ruolo.Codice;
                            docenteToUpdate.TitoloStudio = docente.TitoloStudio.Codice;
                            docenteToUpdate.AllegatoCV = docente.Cv;
                            docenteToUpdate.DtUltimoAggiornamento = DateTime.Now;
                            docenteToUpdate.UtenteUltimoAggiornamento = userId;
                            db.ProgrammiFormativiDocenti.Update(docenteToUpdate);
                            db.SaveChanges();
                            
                            _logger.LogInformation("Docente {IdDocente} aggiornato con successo", docente.Id);
                            continue;
                        }
                        else
                        {
                            _logger.LogInformation("Docente {IdDocente} non collegato all'edizione {IdEdizione}, creo nuovo collegamento", 
                                docente.Id, edizione.IdEdizione);
                        }
                    }
                    
                    // Docente esiste ma non è collegato a questa edizione, creo il collegamento
                    {
                        var newDocente = new EdizioniDocenti()
                        {
                            IdProgrammaFormativoDocente = docente.Id ?? 0,
                            IdEdizione = edizione.IdEdizione,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = userId
                        };
                    
                        db.EdizioniDocenti.Add(newDocente);
                        db.SaveChanges();
                        
                        _logger.LogInformation("Creato collegamento EdizioneDocente per docente esistente {IdDocente} con edizione {IdEdizione}", 
                            docente.Id, edizione.IdEdizione);
                    }
                }
            }
            
            _logger.LogInformation("Completata gestione docenti per edizione {IdEdizione}", edizione.IdEdizione);
            var programmaFormativo = db.ProgrammiFormativi.Find(edizione.IdProgrammaFormativo);
            programmaFormativo.IdStato = 2;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;
            programmaFormativo.UtenteUltimoAggiornamento = userId;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
            programmaFormativo.DataPresentazione = DateTime.Now;
            db.ProgrammiFormativi.Update(programmaFormativo);
            db.SaveChanges();
            _logger.LogInformation("Concluso salvataggio PF ed evento " + edizione.IdEdizione + "/" + programmaFormativo.IdProgrammaFormativo);
            result = 0;
            // to do programma validazione automatica
            if(edizione.CodiceFlagClonazione == GeneralUtils.COD_EVENTO_GIA_VALIDATO)
            {
                int daAutovalidare = verificaValidaAutomaticamentePfEvento(programmaFormativo, edizione);
                if(daAutovalidare == 0)
                {
                    edizione.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                    edizione.NoteStato = "Validazione automatica";
                    edizione.IdStato = GeneralUtils.VALIDATO;
                    edizione.DtUltimoAggiornamento = DateTime.Now;
                    db.Edizioni.Update(edizione);
                    db.SaveChanges();
                    programmaFormativo.IdStato = GeneralUtils.VALIDATO;
                    programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                    programmaFormativo.IdUserUtimoAggiornamentoStato = GeneralUtils.SYSTEM_ADMIN;
                    programmaFormativo.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                    programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                    programmaFormativo.NoteStato = "Validazione automatica";
                    db.ProgrammiFormativi.Update(programmaFormativo);
                    db.SaveChanges();
                    _logger.LogInformation("Validazione in stato 9 automatica PF ed evento " + edizione.IdEdizione + "/" + programmaFormativo.IdProgrammaFormativo);
                }
                else
                {
                    edizione.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                    edizione.DtUltimoAggiornamento = DateTime.Now;
                    db.Edizioni.Update(edizione);
                    db.SaveChanges();
                    programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                    programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                    programmaFormativo.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                    db.ProgrammiFormativi.Update(programmaFormativo);
                    db.SaveChanges();
                    _logger.LogInformation("NO Validazione automatica PF ed evento " + edizione.IdEdizione + "/" + programmaFormativo.IdProgrammaFormativo + 
                                           " - codMotivo="+daAutovalidare);
                }

                result = daAutovalidare;
            }
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            sweetAlertService.ShowAlert(new AlertArgs
            {
                Title = "Registrazione",
                Text = "Si sono verificati dei problemi, riprovare più tardi.",
                DangerMode = true,
                Button = new { Text = "Chiudi" }
            });
            return 99;
        }
    }
    
    public bool LoadProgrammaFormativoSimple(int Id)
    {
        var model = db.ProgrammiFormativi.AsSplitQuery()
            .AsNoTracking()
            .Include(pf => pf.ProgrammaFormativoDocente.Where(i => i.Attivo))
            .ThenInclude(pfd => pfd.AllegatoCV)
            .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(i => i.Attivo))
            .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(i => i.Attivo))
            .Include(pf => pf.AllegatoProgrammaFormativo)
            .Include(pf => pf.NormeRiferimento)
            .Include(pf => pf.Edizioni.Where(i => i.Attivo))
            .Include(pf => pf.ProgrammiFormativiStoricos)
            .FirstOrDefault(x => x.IdProgrammaFormativo == Id);
        
        if (model != null)
        {
            var vCfgPfGruppiAnimalis = db.v_cfg_pf_gruppi_animali.OrderBy(v => v.Ordine);
            var groupedData = vCfgPfGruppiAnimalis.Select(gs => new GroupData()
            {
                Codice = gs.Codice,
                Valore = gs.Valore,
                Padre = gs.Codice_Padre,
                HasChildren = vCfgPfGruppiAnimalis.Any(g => g.Codice_Padre == gs.Codice)
            }).ToList();
            var ruoloDestinazione = GetDzGeneric(DzType.RUODESTFOR, model.CodiceRuoloDestinazione);
            var stato = GetDzGeneric(DzType.CODSTPRFOR, model.IdStato.ToString());
            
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
                Id = model.IdProgrammaFormativo,
                FlagEstero = model.FlagGestioneEsterna
            };
            
            var metodologiaDidattica =  GetDzGeneric(DzType.MET_DIDATT, model.CodiceMetodologiaDidatica);
            var tipologiaVerificaFinale = GetDzGeneric(DzType.TP_VER_FIN,model.CodiceTipoVerificaFinale);
            var listAreaCompetenza = new List<dzGenericDTO>();
            foreach (var area in model.ProgrammaFormativoAreaPertinenza)
            {
                var areaCompetenzaDz =  GetDzGeneric(DzType.REGIONI_2, area.CodRegione2);
                var areaCompetenza = new dzGenericDTO()
                {
                    Codice = areaCompetenzaDz.Codice,
                    Valore = areaCompetenzaDz.Valore,
                    Id = area.IdProgrammaFormativoAreaPertinenza
                };
                listAreaCompetenza.Add(areaCompetenza);
            }
            
            var listGruppi = model.ProgrammaFormativoGruppoAnimale.Select(pfga => new GroupData()
            {
                Id = pfga.IdProgrammaFormativoGruppoAnimale,
                Codice = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Codice,
                HasChildren = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).HasChildren,
                Padre = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Padre,
                Valore = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Valore,
                Data = groupedData.First(gd => gd.Codice == pfga.CodiceGruppoAnimale).Data
            }).ToList();
            
            StepsProgrammaFormativoEvento.Step2ProgrammaFormativo = new Step2ProgrammaFormativo()
            {
                AreaCompetenza = listAreaCompetenza,
                AreaCompetenzaStorico = listAreaCompetenza,
                FlgRiduzioneOrario20 = model.FlgRiduzioneOrario20 ?? false,
                FlgRiduzioneOrario30 = model.FlgRiduzioneOrario30 ?? false,
                MetodologiaDidattica = metodologiaDidattica,
                GruppiSelezionati = listGruppi,
                GruppiSelezionatiStorico = listGruppi,
            };
            
            StepsProgrammaFormativoEvento.Step5ProgrammaFormativo = new Step5ProgrammaFormativo()
            {
                MetodologiaDidattica = metodologiaDidattica.Codice
            };
            
            var responsabile = model.ProgrammaFormativoDocente.Where(pfd => pfd.CodiceRuolo == GeneralUtils.CODICERESPONSABILE.Codice).Select(pfd => new Docente()
            {
                Id = pfd.IdProgrammaFormativoDocente,
                Nome = pfd.Nome,
                Cognome = pfd.Cognome,
                CodiceFiscale = pfd.CodiceFiscale,
                TitoloStudio = GetDzGeneric(DzType.TITOLOSTUD, pfd.TitoloStudio),
                Cv = pfd.AllegatoCV,
                Ruolo = GetDzGeneric(DzType.RUOPROGFOR, pfd.CodiceRuolo),
            }).FirstOrDefault();
            
            StepsProgrammaFormativoEvento.Step3ProgrammaFormativo = new Step3ProgrammaFormativo()
            {
                TipologiaVerificaFinale = tipologiaVerificaFinale,
                DataPresentazioneProgramma = model.DataPresentazione ?? DateTime.Now,
                Allegato = model.AllegatoProgrammaFormativo,
                Responsabile = responsabile ?? new Docente(),
            };

            if (model.Edizioni.FirstOrDefault() != null)
            {
                var modelEdizioni = db.Edizioni.AsSplitQuery()
                .Include(e => e.AllegatoEdizione)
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
                        CodiceFlagValidazione = modelEdizioni.CodiceFlagClonazione,
                        Stato = statoEdizione,
                        TitoloEdizione = modelEdizioni.Titolo,
                        InizioEvento = modelEdizioni.DataInizio,
                        FineEvento = modelEdizioni.DataFine,
                        MaxPartecipanti = modelEdizioni.NumeroMassimoPartedipanti ?? 0,
                        AreaCompetenza = listAreaCompetenzaEdizione,
                        StoricoAreaCompetenza = listAreaCompetenzaEdizione,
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
                            StatoAttivo = true, // Sempre true perché filtriamo già con .Where(ed => ed.Attivo)
                            Show = false,
                            isNew = false
                        }).ToList()
                    };
                }
            }
        }
        
        

        return true;
    }
    
    public string getRuoloConveter(string codRuolo)
    {
        string ruoloDesc = String.Empty;
        var ruoloItem = GetDzGeneric(DzType.RUODESTFOR, codRuolo);
        if(ruoloItem != null)
        {
            ruoloDesc = ruoloItem.Valore;
        }
        return ruoloDesc;
    }
    
    private ProgrammiFormativi CreateProgrammaFormativo(Step1ProgrammaFormativo model)
    {
        return new ProgrammiFormativi
        {
            Titolo = model.Titolo,
            IdNormaRiferimento = int.Parse(model.Norma.Codice),
            CodiceRuoloDestinazione = model.RuoloDestinazione?.Codice,
            TipoProduzione = model.TipologiaProduzione,
            // Per ora i programmi inseriti da interfaccia sono sempre di tipo standard
            CodiceTipoCorso = ClassificationUtil.COD_TIPO_CORSO_STANDARD
        };
    }

    private ProgrammiFormativi Find(int id)
    {
        return db.ProgrammiFormativi.Find(id)!;
    }
    
    private ProgrammiFormativi UpdateProgrammaFormativo(Step1ProgrammaFormativo model, ProgrammiFormativi programma)
    {
        programma.Titolo = model.Titolo;
        programma.IdNormaRiferimento = int.Parse(model.Norma.Codice);
        programma.CodiceRuoloDestinazione = model.RuoloDestinazione?.Codice;
        programma.TipoProduzione = model.TipologiaProduzione;
        
        return programma;
    }

    private ProgrammiFormativi AddDefaultValue(ProgrammiFormativi programma, string userId, int idEnteFormatore)
    {
        if (programma.IdStato == 1 || programma.IdStato == 0 || programma.IdStato == null)
        {
            programma.IdStato = 1;
        }
        programma.IdEnteFormatore = idEnteFormatore;
        programma.DtInsertimento = DateTime.Now;
        programma.IdUserUtimoAggiornamentoStato = userId;
        programma.UtenteUltimoAggiornamento = userId;
        
        return programma;
    }

    private bool AreaCompetenzaProgrammaFormativi(Step2ProgrammaFormativo model, int idProgrammaFormativo, string userId)
    {
        if (model.AreaCompetenzaStorico.SequenceEqual(model.AreaCompetenza)) return true;
        try
        {
            var different = model.AreaCompetenzaStorico
                .Except(model.AreaCompetenza).ToList();
            
            different.AddRange(model.AreaCompetenza
                .Except(model.AreaCompetenzaStorico).ToList());
            
            different = RemoveDuplicates(different);

            if (different.Any(i => i.Id != 0))
            {
                var listId = different.Where(i => i.Id != 0).ToList();
                var oldEdizioneAreePertinenze = db.ProgrammiFormativiAreePertinenze
                    .Where(eap => eap.Attivo 
                                  && eap.IdProgrammaFormativo == idProgrammaFormativo
                                  && listId.Select(i => i.Id).Contains(eap.IdProgrammaFormativoAreaPertinenza)).ToList();

                foreach (var edizioneAree in oldEdizioneAreePertinenze)
                {
                    edizioneAree.Attivo = false;
                    edizioneAree.UtenteUltimoAggiornamento = userId;
                    edizioneAree.DtUltimoAggiornamento = DateTime.Now;
                    db.ProgrammiFormativiAreePertinenze.Update(edizioneAree);
                }
            
                db.SaveChanges();
            }
            
            if (different.Any(i => i.Id == 0))
            {
                var listId = different.Where(i => i.Id == 0).ToList();
                var listEdizioneAreePertinenza = listId
                    .Select(areaCompetenza => new ProgrammiFormativiAreePertinenze()
                    {
                        CodRegione2 = areaCompetenza.Codice,
                        DtInsertimento = DateTime.Now,
                        IdProgrammaFormativo = idProgrammaFormativo,
                        UtenteUltimoAggiornamento = userId,
                        DtUltimoAggiornamento = DateTime.Now
                    }).ToList();
            
                db.ProgrammiFormativiAreePertinenze.AddRange(listEdizioneAreePertinenza);
            
                db.SaveChanges();
            }

            

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
    }
    
    private bool GruppiSelezionatiProgrammaFormativi(Step2ProgrammaFormativo model, int idProgrammaFormativo, string userId)
    {
        if (model.GruppiSelezionatiStorico.SequenceEqual(model.GruppiSelezionati)) return true;
        try
        {
            var different = model.GruppiSelezionatiStorico
                .Except(model.GruppiSelezionati).ToList();
            
            different.AddRange(model.GruppiSelezionati
                .Except(model.GruppiSelezionatiStorico).ToList());

            different = RemoveDuplicates(different);

            if (different.Any(i => i.Id != 0))
            {
                var listId = different.Where(i => i.Id != 0).ToList();
                var oldEdizioneAreePertinenze = db.ProgrammiFormativiGruppiAnimali
                    .Where(eap => eap.Attivo 
                                  && eap.IdProgrammaFormativo == idProgrammaFormativo
                                  && listId.Select(i => i.Id).Contains(eap.IdProgrammaFormativoGruppoAnimale)).ToList();

                foreach (var edizioneAree in oldEdizioneAreePertinenze)
                {
                    edizioneAree.Attivo = false;
                    edizioneAree.UtenteUltimoAggiornamento = userId;
                    edizioneAree.DtUltimoAggiornamento = DateTime.Now;
                    db.ProgrammiFormativiGruppiAnimali.Update(edizioneAree);
                }
            
                db.SaveChanges();
            }
            
            if (different.Any(i => i.Id == 0))
            {
                var listId = different.Where(i => i.Id == 0).ToList();
                var listEdizioneAreePertinenza = listId
                    .Select(areaCompetenza => new ProgrammiFormativiGruppiAnimali()
                    {
                        CodiceGruppoAnimale = areaCompetenza.Codice, 
                        DtInsertimento = DateTime.Now,
                        IdProgrammaFormativo = idProgrammaFormativo,
                        UtenteUltimoAggiornamento = userId,
                        DtUltimoAggiornamento = DateTime.Now
                    }).ToList();
            
                db.ProgrammiFormativiGruppiAnimali.AddRange(listEdizioneAreePertinenza);
            
                db.SaveChanges();
            }
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
    }

    private ProgrammiFormativiDocenti CreateResponsabileProgrammaFormativo(Step3ProgrammaFormativo model, int idProgrammaFormativo, string userId)
    {
        return new ProgrammiFormativiDocenti()
        {
            Nome = model.Responsabile.Nome,
            Cognome = model.Responsabile.Cognome,
            CodiceFiscale = model.Responsabile.CodiceFiscale,
            CodiceRuolo = model.Responsabile.Ruolo.Codice,
            TitoloStudio = model.Responsabile.TitoloStudio.Codice,
            AllegatoCV = model.Responsabile.Cv,
            DataAggiornamentoCV = DateOnly.FromDateTime(DateTime.Now),
            DtInsertimento = DateTime.Now,
            IdProgrammaFormativo = idProgrammaFormativo,
            FlgVisibilita = true,
            UtenteUltimoAggiornamento = userId
        };
    }
    
    
    private void HandleException(Exception ex, SweetAlertService sweetAlertService)
    {
        _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
        sweetAlertService.ShowAlert(new AlertArgs
        {
            Title = "Registrazione - Errore",
            Text = "Si sono verificati dei problemi, riprovare più tardi.",
            DangerMode = true,
            Button = new { Text = "Chiudi" }
        });
    }
    
    private int verificaValidaAutomaticamentePfEvento(ProgrammiFormativi pf, Edizioni evento)
    {
        int codNoVal = 999;
        bool result = true;
        Edizioni eventoOld = _dbContext.Edizioni.AsSplitQuery().
            Include(pf => pf.ProgrammaFormativo).
            Include(a => a.ProgrammaFormativo).ThenInclude(z=>z.ProgrammaFormativoAreaPertinenza).
            Include(b=>b.ProgrammaFormativo).ThenInclude(c=>c.ProgrammaFormativoGruppoAnimale).
            Include(d=>d.ProgrammaFormativo).ThenInclude(f=>f.ProgrammaFormativoDocente).
            Include(d => d.EdizioniDocenti).ThenInclude(g=>g.ProgrammaFormativoDocente).
            Where(e => e.IdEdizione == evento.IdEdizioneOriginario)
            .FirstOrDefault();
        if(eventoOld != null)
        {
            codNoVal = GeneralUtils.ESITO_OK;
            result = evento.EdizioniDocenti != null && eventoOld.EdizioniDocenti != null &&
                     evento.EdizioniDocenti.Count == eventoOld.EdizioniDocenti.Count;
            if(!result)
            {
                codNoVal = 1;
            }
            if(result)
            {
                var elencoDocEventiOld = eventoOld.EdizioniDocenti.Where(eo => eo.Attivo).Select(cf => cf.ProgrammaFormativoDocente.CodiceFiscale.ToUpper())
                    .Order().ToList();
                string stringoneCfOld = string.Join(";", elencoDocEventiOld);
                var elencoDocEventiNew = evento.EdizioniDocenti.Where(en => en.Attivo).Select(cf => cf.ProgrammaFormativoDocente.CodiceFiscale.ToUpper())
                    .Order().ToList();
                string stringoneCfNew= string.Join(";", elencoDocEventiNew);
                _logger.LogInformation(stringoneCfOld+"/"+stringoneCfNew);
                result = stringoneCfOld.Equals(stringoneCfNew);
            }
            
            if(!result && codNoVal == 0)
            {
                codNoVal = 2;
            }
            if(result)
            {
                var elencoAreeOld = eventoOld.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(eo => eo.Attivo).Select(a => a.CodRegione2)
                    .Order().ToList();
                string stringoneAreeOld = string.Join(";", elencoAreeOld);
                var elencoAreeNew = evento.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(eo => eo.Attivo).Select(a => a.CodRegione2)
                    .Order().ToList();
                string stringoneAreeNew= string.Join(";", elencoAreeNew);
                _logger.LogInformation(stringoneAreeOld+"/"+stringoneAreeNew);
                result = stringoneAreeOld.Equals(stringoneAreeNew);
            }
            
            if(!result && codNoVal == 0)
            {
                codNoVal = 3;
            }
            if(result)
            {
                result = pf.CodiceMetodologiaDidatica.Equals(evento.ProgrammaFormativo.CodiceMetodologiaDidatica);
            }
            
            if(!result && codNoVal == 0)
            {
                codNoVal = 4;
            }
            if(result)
            {
                var elencoSpecieOld = pf.ProgrammaFormativoGruppoAnimale.Select(a => a.CodiceGruppoAnimale)
                    .Order().ToList();
                string stringoneSpecieOld = string.Join(";", elencoSpecieOld);
                var elencoSpecieNew = evento.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Select(a => a.CodiceGruppoAnimale)
                    .Order().ToList();
                string stringoneSpecieNew = string.Join(";", elencoSpecieNew);
                _logger.LogInformation(stringoneSpecieOld+"/"+stringoneSpecieNew);
                result = stringoneSpecieOld.Equals(stringoneSpecieNew);
            }
            if(!result && codNoVal == 0)
            {
                codNoVal = 5;
            }
            if(result)
            {
                var respScientificoListNew = pf.ProgrammaFormativoDocente.Where(a=> a.CodiceRuolo.Equals("RESP_COORD"))
                    .Order().ToList();
                var respScientificoNew = respScientificoListNew.First();
                var respScientificoListOld = eventoOld.ProgrammaFormativo.ProgrammaFormativoDocente.Where(a=> a.CodiceRuolo.Equals("RESP_COORD"))
                    .Order().ToList();
                var respScientificoOld = respScientificoListOld.First();
                result = respScientificoOld.CodiceFiscale.Trim().ToUpper()
                             .Equals(respScientificoNew.CodiceFiscale.Trim().ToUpper())
                         && respScientificoOld.Cognome.Trim().ToUpper()
                             .Equals(respScientificoNew.Cognome.Trim().ToUpper())
                         && respScientificoOld.Nome.Trim().ToUpper()
                             .Equals(respScientificoNew.Nome.Trim().ToUpper())
                         && respScientificoOld.CodiceRuolo.Trim().ToUpper()
                             .Equals(respScientificoNew.CodiceRuolo.Trim().ToUpper());
            }
            if(!result && codNoVal == 0)
            {
                codNoVal = 6;
            }
        }
        return codNoVal;
    }
}