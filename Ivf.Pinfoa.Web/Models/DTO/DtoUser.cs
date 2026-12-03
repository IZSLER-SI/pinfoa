using Ivf.Pinfoa.Data.Model;
using System.Security.Claims;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using SweetAlert.Blazor;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Newtonsoft.Json;

namespace Ivf.Pinfoa.Web.Models.DTO
{
    public class DtoUser
    {
        ILogger<DtoUser> logger;
        #region Public Constructors

        public DtoUser(PinfoaDbContext _dbContext, ILoggerFactory LoggerFactory)
        {
            dbContext = _dbContext;
            logger = LoggerFactory.CreateLogger<DtoUser>();
            // carica classification
            var dzc = new DtoClassification(dbContext);
            dzTipologiaUtente = dbContext.Roles.AsNoTracking().Where(x => x.IsSelezionabile && x.Attivo).Select(x => new dzGenericDTO() { Codice = x.Id, Valore = x.Name }).ToList();
            dzRuoli = dbContext.Roles.AsNoTracking().Where(x => x.Attivo).Select(x => new dzGenericDTO() { Codice = x.NormalizedName, Valore = x.Name }).ToList();
            dzTipologiaRecapitoTelefonico = dzc.GetAll(DzType.TPRECTELE);
            dzRuoloSoggetto = dzc.GetAll(DzType.CDRUOLOSOG);
            dzTipologiaEnteFormatore = dzc.GetAll(DzType.CDTIPENFOR);
            dzNazioni = dbContext.ComuniProvince.AsNoTracking().Where(x => x.FlagEsitinto == false && x.Attivo == true).Select(x => new dzGenericDTO() { Codice = x.Nazione, Valore = x.Nazione }).Distinct().OrderBy(x => x.Codice).ToList();
            dzProvince = dbContext.ComuniProvince.AsNoTracking().Select(x => new dzGenericDTO() { Codice = x.CodiceProvincia, Valore = x.Provincia }).Distinct().OrderBy(x => x.Valore).ToList();
            dzComuniResidenza = dbContext.ComuniProvince.AsNoTracking().Select(x => new dzGenericDTO() { Codice = x.IdComuniProvince.ToString(), Valore = x.Comune }).OrderBy(x => x.Valore).ToList();
            dzComuniSedeLegale = dzComuniResidenza.ToList();
            dzComuniSedeOperativa = dzComuniResidenza.ToList();
        }

        #endregion Public Constructors
        
        #region Properties

        public IEnumerable<dzGenericDTO> dzComuniResidenza { get; set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzComuniSedeLegale { get; set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzComuniSedeOperativa { get; set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzNazioni { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzProvince { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzRuoloSoggetto { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzTipologiaEnteFormatore { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzTipologiaRecapitoTelefonico { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzTipologiaUtente { get; private set; } = new List<dzGenericDTO>();
        public IEnumerable<dzGenericDTO> dzRuoli { get; private set; } = new List<dzGenericDTO>();

        public IEnumerable<dzGenericDTO> dzRegioni { get; private set; } = new List<dzGenericDTO>();

        public Step1DatiUtenteModel step1model { get; set; } = new Step1DatiUtenteModel();
        public Step2ResidenzaModel step2model { get; set; } = new Step2ResidenzaModel();
        public Step3EnteFormatoreModel step3model { get; set; } = new Step3EnteFormatoreModel();
        public Step4SedeLegaleModel step4model { get; set; } = new Step4SedeLegaleModel();
        public Step5DatiOperativiModel step5model { get; set; } = new Step5DatiOperativiModel();
        public Step6PrivacyModel step6model { get; set; } = new Step6PrivacyModel();
        public Step7EnteValidatoreModel step7model { get; set; } = new ();
        public string UserId { get; private set; }
        public int ProgrammaFormativoId { get; set; } = 0;
        public int EdizioneId { get; set; } = 0;
        public int StatoIscrizione { get; set; }
        public int StatoIscrizioneProgrammaFormativo { get; set; }

        private PinfoaDbContext dbContext { get; }

        #endregion Properties

        #region Public Methods

        /// <summary>
        /// torna lo step corrente di iscrizione
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<int> GetCurrentLoadingStep(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model.CodiceStatoIscrizione;
        }
        
        /// <summary>
        /// torna se l'utente e un Ente Validatore
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<bool> GetIsEnteValidatore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_ENTE_VALIDATORE));
        }
        
        public async Task<bool> GetIsEnteFormatore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_ENTE_FORMATORE));
        }
        
        public async Task<bool> GetIsAmministratore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_AMMINISTRATORE));
        }
        
        public async Task<bool> GetIsOperatoreIzsler(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_OPERATORE_IZSLER));
        }
        
        public async Task<bool> GetIsReferente(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_REFERENTE));
        }
        
        public async Task<bool> GetIsConsultatore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            return model != null && model.UserRoles.Any(ur => ur.Role.NormalizedName!.Trim().Equals(RoleUtils.ROLE_CONSULTATORE));
        }
        
        public async Task<string> GetRole(ClaimsPrincipal user)
        {
            string role = string.Empty;
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            if(model!=null && !model.UserRoles.IsNullOrEmpty() && model.UserRoles.Count == 1)
            {
                ApplicationUserRole aur = model.UserRoles.First();
                role = aur!.Role!.NormalizedName!.Trim();
            }
            return role;
        }
        
        public async Task<string> GetId(ClaimsPrincipal user)
        {
            string role = string.Empty;
            var model = dbContext.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            if(model!=null && !model.UserRoles.IsNullOrEmpty() && model.UserRoles.Count == 1)
            {
                role = model.Id;
            }
            return role;
        }
        
        public async Task<string> GetCodiceFiscaleUtente(string idUser)
        {
            string cf = string.Empty;
            var user = dbContext.Users
                .FirstOrDefault(x => x.Id.Equals(idUser));
            if(user!=null)
            {
                cf = user.CodiceFiscale;
            }
            return cf;
        }
        
        public async Task<int> GetIdEnteFormatore(ClaimsPrincipal user)
        {
            try
            {
                var model = dbContext.Users
                    .Include(u => u.RacUserEntiFormatori)
                    .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
                
                return model.RacUserEntiFormatori.IdEntiFormatori;
            }
            catch (Exception)
            {
                return 0;
            }
            
        }

        /// <summary>
        /// Vede se posso modificare l'ente Formatore 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<bool> CanEditEnteFormatore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
            if (model.RacUserEntiFormatori == null)
            {
                return false;
            }

            if (model.RacUserEntiFormatori.EntiFormatori == null)
            {
                return false;
            }
            return model.RacUserEntiFormatori.EntiFormatori.IdUserCreatore == model.Id;
        }
        
        /// <summary>
        /// Vede se posso cancellare l'ente Formatore 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<bool> CanDeleteEnteFormatore(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));

            if (model?.RacUserEntiFormatori?.EntiFormatori == null)
            {
                return false;
            }
            var utentiAssociati = dbContext.RacUserEntiFormatori.Where(ruef => ruef.IdEntiFormatori == model.RacUserEntiFormatori.EntiFormatori.IdEnteFormatore).ToList();
            return utentiAssociati.Count switch
            {
                > 1 => false,
                1 => model.RacUserEntiFormatori.EntiFormatori.IdUserCreatore == model.Id,
                _ => false
            };
        }
        
        public async Task<string> recuperaCodFiscaleEnteFormatore(string userId)
        {
            string returnValue = string.Empty;
            var model = dbContext.Users
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .FirstOrDefault(x => x.Id == userId);

            if (model?.RacUserEntiFormatori?.EntiFormatori == null)
            {
                returnValue = string.Empty;
            }
            else
            {
                returnValue = !string.IsNullOrEmpty(model.RacUserEntiFormatori.EntiFormatori.CodiceFiscale) ? model.RacUserEntiFormatori.EntiFormatori.CodiceFiscale : String.Empty;
            }
            return returnValue;
        }

        /// <summary>
        /// Cancellazione Utente 
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<bool> Delete(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));

            if (model == null)
            {
                return false;
            }

            var can = await CanDeleteEnteFormatore(user);

            if (can)
            {
                model.RacUserEntiFormatori.Attivo = false;
                model.RacUserEntiFormatori.EntiFormatori.Attivo = false;
                model.RacUserEntiFormatori.EntiFormatori.DtUltimoAggiornamento = DateTime.Now;

                //randmizza email
                bool exists = false;
                var maxlen = 50 - model.Email.Length - 1;
                if (maxlen > 8)
                {
                    maxlen = 8;
                }
                var rnd = new Random();
                var lastemail = "";
                do
                {
                    lastemail = ((rnd.Next((int)Math.Pow(10, maxlen - 1), (int)Math.Pow(10, maxlen) - 1)).ToString() + model.Email).ToUpper();

                    exists = dbContext.Users.Any(x => x.Email.ToUpper() == lastemail);
                } while (exists);
                model.Email = model.NormalizedEmail = model.NormalizedUserName = lastemail;
                model.NumeroRecapitoTelefonico = null;
                model.DataNascita = new DateTime(1970, 1, 1);
            }

            model.Attivo = false;
            model.NumeroRecapitoTelefonico = null;
            model.UserName = Guid.NewGuid().ToString();
            model.DtUltimoAggiornamento = DateTime.Now;

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// carica dati completi utente
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task LoadModel(ClaimsPrincipal user)
        {
            var model = dbContext.Users
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .ThenInclude(x => x.IndirizzoSedeLegale)
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .ThenInclude(x => x.IndirizzoSedeOperativa)
                .Include(x => x.DatiResidenza)
                .ThenInclude(x => x.DatiIndirizzo)
                .Include(x => x.RacUserEntiValidatori)
                .ThenInclude(x => x.EntiValidatori)
                .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));

            if (model != null)
            {
                UserId = model.Id;
                StatoIscrizione = model.CodiceStatoIscrizione;
                dzRegioni = dbContext.DzClassification.Where(r => r.Codice == ClassificationUtil.COD_REGIONI_2 && r.Attivo == true).OrderBy(x => x.Ordine).ToList().Select(x => new dzGenericDTO() { Codice = x.Val1, Valore = x.Val2 }).ToList();
                string email = model.Email;
                if(!string.IsNullOrEmpty(email) && email.Contains(GeneralUtils.DOMINIO_FITTIZIO))
                {
                    email = string.Empty;
                }
                step1model = new Step1DatiUtenteModel()
                {
                    Cittadinanza = model.Cittadinanza,
                    CodiceFiscale = model.CodiceFiscale,
                    Cognome = model.Cognome,
                    DataNascita = model.DataNascita,
                    Email = email,
                    LuogoNascita = model.LuogoNascita,
                    Nazionalita = model.Nazionalita,
                    Nome = model.Nome,
                    Pec = model.Pec,
                    RecapitoTelefonico = model.NumeroRecapitoTelefonico,
                    TipologiaEnteFormatore = model?.UserRoles?.FirstOrDefault()?.RoleId,
                    TipologiaRecapitoTelefonico = model.TipoRecapitoTelefonico
                };
                if (!String.IsNullOrEmpty(step1model.TipologiaEnteFormatore))
                    step1model.TipologiaEnteFormatoreDesc = dzTipologiaUtente.FirstOrDefault(dzTipologiaEnteFormatore => dzTipologiaEnteFormatore.Codice == step1model.TipologiaEnteFormatore)?.Valore;
                else
                {
                    var tipologia = dzTipologiaUtente.FirstOrDefault();
                    if (tipologia != null)
                    {
                        step1model.TipologiaEnteFormatoreDesc = tipologia.Valore;
                        step1model.TipologiaEnteFormatore = tipologia.Codice;
                    }
                }

                if (!String.IsNullOrEmpty(step1model.TipologiaRecapitoTelefonico))
                    step1model.TipologiaRecapitoTelefonicoDesc = dzTipologiaRecapitoTelefonico.FirstOrDefault(dzTipologiaRecapitoTelefonico => dzTipologiaRecapitoTelefonico.Codice == step1model.TipologiaRecapitoTelefonico)?.Valore;

                //if (model.DatiResidenza?.DatiIndirizzo != null)
                //{

                //    step2model = new Step2ResidenzaModel()
                //    {
                //        Nazione = model.DatiResidenza.DatiIndirizzo.Nazione,
                //        Indirizzo = model.DatiResidenza.DatiIndirizzo.Indirizzo,
                //        NumeroCivico = model.DatiResidenza.DatiIndirizzo.Civico,
                //        Cap = model.DatiResidenza.DatiIndirizzo.Cap,
                //        Provincia = model.DatiResidenza.DatiIndirizzo.CodiceProvincia,
                //        Comune = model.DatiResidenza.DatiIndirizzo.Comune,
                //    };
                //}
                //else
                //{
                //    step2model = new Step2ResidenzaModel();
                //}

                //if (!String.IsNullOrEmpty(step2model.Nazione))
                //    step2model.NazioneDesc = dzNazioni.FirstOrDefault(dzNazioni => dzNazioni.Codice == step2model.Nazione)?.Valore;

                //if (!String.IsNullOrEmpty(step2model.Provincia))
                //    step2model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step2model.Provincia)?.Valore;

                //if (!String.IsNullOrEmpty(step2model.Comune))
                //    step2model.ComuneDesc = dzComuniResidenza.FirstOrDefault(dzComuniResidenza => dzComuniResidenza.Codice == step2model.Comune)?.Valore;

                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step3model = new Step3EnteFormatoreModel()
                    {
                        TipologiEnteFormatore = model.RacUserEntiFormatori.EntiFormatori.CodiceTipologia,
                        RagioneSociale = model.RacUserEntiFormatori.EntiFormatori.RagioneSociale,
                        PartitaIva = model.RacUserEntiFormatori.EntiFormatori.PartitaIva,
                        CodiceFiscale = model.RacUserEntiFormatori.EntiFormatori.CodiceFiscale,
                        RuoloSoggetto = model.RacUserEntiFormatori.CodiceRuoloSoggetto,
                        DocumentoDelega = model.RacUserEntiFormatori.EntiFormatori.IdAllegatoDocDelega,
                    };
                }
                else
                {
                    step3model = new Step3EnteFormatoreModel();
                }

                if (!String.IsNullOrEmpty(step3model.TipologiEnteFormatore))
                    step3model.TipologiEnteFormatoreDesc = dzTipologiaEnteFormatore.FirstOrDefault(dzTipologiaEnteFormatore => dzTipologiaEnteFormatore.Codice == step3model.TipologiEnteFormatore)?.Valore;

                if (!String.IsNullOrEmpty(step3model.RuoloSoggetto))
                    step3model.RuoloSoggettoDesc = dzRuoloSoggetto.FirstOrDefault(dzRuoloSoggetto => dzRuoloSoggetto.Codice == step3model.RuoloSoggetto)?.Valore;

                if (model.RacUserEntiFormatori?.EntiFormatori?.IndirizzoSedeLegale != null)
                {
                    step4model = new Step4SedeLegaleModel()
                    {
                        Indirizzo = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Indirizzo,
                        NumeroCivico = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Civico,
                        Cap = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Cap,
                        Provincia = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.CodiceProvincia,
                        Comune = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Comune,
                    };
                }
                else
                {
                    step4model = new Step4SedeLegaleModel();
                }

                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step4model.RecapitoTelefonico = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoSl;
                    step4model.Email = model.RacUserEntiFormatori.EntiFormatori.EmailSl;
                    step4model.Pec = model.RacUserEntiFormatori.EntiFormatori.PecSl;
                }

                if (!String.IsNullOrEmpty(step4model.Provincia))
                    step4model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step4model.Provincia)?.Valore;

                if (!String.IsNullOrEmpty(step4model.Comune))
                    step4model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step4model.Comune)?.Valore;


                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step5model = new Step5DatiOperativiModel()
                    {
                        RegioneOperazioni = model.RacUserEntiFormatori.EntiFormatori.CodiceListRegioniOperativo,
                        Indirizzo = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Indirizzo,
                        NumeroCivico = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Civico,
                        Cap = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Cap,
                        Provincia = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.CodiceProvincia,
                        Comune = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Comune,
                        RecapitoTelefonico = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoSop,
                        Email = model.RacUserEntiFormatori.EntiFormatori.EmailSop,
                        Pec = model.RacUserEntiFormatori.EntiFormatori.PecSop,
                        NomeReferente = model.RacUserEntiFormatori.EntiFormatori.NomeRefSegr,
                        CognomeReferente = model.RacUserEntiFormatori.EntiFormatori.CognomeRefSegr,
                        RecapitoTelefonicoReferente = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoRefSegr,
                        EmailReferente = model.RacUserEntiFormatori.EntiFormatori.EmailRefSegr,
                        Users = dbContext.RacUserEntiFormatori.Include(ruef => ruef.User).Where(ruef => ruef.IdEntiFormatori == model.RacUserEntiFormatori.EntiFormatori.IdEnteFormatore && ruef.User.Attivo).OrderBy(ruef => ruef.User.Cognome).Select(ruef => new UserBean()
                        {
                            Nome = ruef.User.Nome,
                            Cognome = ruef.User.Cognome,
                            Ruolo = dbContext.UserRoles.Include(ur => ur.Role).First(ur => ur.UserId == ruef.User.Id).Role.Name,
                        }).ToList()
                    };
                }
                else
                {
                    step5model = new Step5DatiOperativiModel();
                }

                if (!String.IsNullOrEmpty(step5model.RegioneOperazioni))
                    step5model.RegioneOperazioniList = step5model.RegioneOperazioni.Split(',').ToList();

                if (!String.IsNullOrEmpty(step5model.Provincia))
                    step5model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step5model.Provincia)?.Valore;

                if (!String.IsNullOrEmpty(step5model.Comune))
                    step5model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step5model.Comune)?.Valore;

                
                if (model.RacUserEntiValidatori?.EntiValidatori != null)
                {
                    step7model = new Step7EnteValidatoreModel()
                    {
                        RagioneSociale = model.RacUserEntiValidatori.EntiValidatori.RagioneSociale,
                        CodiceFiscale = model.RacUserEntiValidatori.EntiValidatori.CodiceFiscale,
                        RegioneOperazioni = model.RacUserEntiValidatori.EntiValidatori.CodideListRegioniCompetenza
                    };
                }
                else
                {
                    step7model = new Step7EnteValidatoreModel();
                }

                if (!string.IsNullOrEmpty(step7model.RegioneOperazioni))
                {
                    step7model.RegioneOperazioniList = step7model.RegioneOperazioni.Split(',').ToList();
                }

                step6model = new Step6PrivacyModel()
                {
                    Privacy = false,
                    DataPrivacy = model.DtAccettazionePrivacy
                };
            }

        }
        
        public async Task LoadUserToView(string idUser)
        {
            var model = dbContext.Users
                .Include(x => x.UserRoles)
                .ThenInclude(x => x.Role)
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .ThenInclude(x => x.IndirizzoSedeLegale)
                .Include(x => x.RacUserEntiFormatori)
                .ThenInclude(x => x.EntiFormatori)
                .ThenInclude(x => x.IndirizzoSedeOperativa)
                .Include(x => x.DatiResidenza)
                .ThenInclude(x => x.DatiIndirizzo)
                .Include(x => x.RacUserEntiValidatori)
                .ThenInclude(x => x.EntiValidatori)
                .FirstOrDefault(x => x.Id.Equals(idUser));

            if (model != null)
            {
                UserId = model.Id;
                StatoIscrizione = model.CodiceStatoIscrizione;
                dzRegioni = dbContext.DzClassification.Where(r => r.Codice == ClassificationUtil.COD_REGIONI_2 && r.Attivo == true).OrderBy(x => x.Ordine).ToList().Select(x => new dzGenericDTO() { Codice = x.Val1, Valore = x.Val2 }).ToList();
                step1model = new Step1DatiUtenteModel()
                {
                    Cittadinanza = model.Cittadinanza,
                    CodiceFiscale = model.CodiceFiscale,
                    Cognome = model.Cognome,
                    DataNascita = model.DataNascita,
                    Email = model.Email,
                    LuogoNascita = model.LuogoNascita,
                    Nazionalita = model.Nazionalita,
                    Nome = model.Nome,
                    Pec = model.Pec,
                    RecapitoTelefonico = model.NumeroRecapitoTelefonico,
                    TipologiaEnteFormatore = model?.UserRoles?.FirstOrDefault()?.RoleId,
                    TipologiaRecapitoTelefonico = model.TipoRecapitoTelefonico
                };
                if (!String.IsNullOrEmpty(step1model.TipologiaEnteFormatore))
                    step1model.TipologiaEnteFormatoreDesc = dzTipologiaUtente.FirstOrDefault(dzTipologiaEnteFormatore => dzTipologiaEnteFormatore.Codice == step1model.TipologiaEnteFormatore)?.Valore;
                else
                {
                    var tipologia = dzTipologiaUtente.FirstOrDefault();
                    if (tipologia != null)
                    {
                        step1model.TipologiaEnteFormatoreDesc = tipologia.Valore;
                        step1model.TipologiaEnteFormatore = tipologia.Codice;
                    }
                }

                if (!String.IsNullOrEmpty(step1model.TipologiaRecapitoTelefonico))
                    step1model.TipologiaRecapitoTelefonicoDesc = dzTipologiaRecapitoTelefonico.FirstOrDefault(dzTipologiaRecapitoTelefonico => dzTipologiaRecapitoTelefonico.Codice == step1model.TipologiaRecapitoTelefonico)?.Valore;

                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step3model = new Step3EnteFormatoreModel()
                    {
                        TipologiEnteFormatore = model.RacUserEntiFormatori.EntiFormatori.CodiceTipologia,
                        RagioneSociale = model.RacUserEntiFormatori.EntiFormatori.RagioneSociale,
                        PartitaIva = model.RacUserEntiFormatori.EntiFormatori.PartitaIva,
                        CodiceFiscale = model.RacUserEntiFormatori.EntiFormatori.CodiceFiscale,
                        RuoloSoggetto = model.RacUserEntiFormatori.CodiceRuoloSoggetto,
                        DocumentoDelega = model.RacUserEntiFormatori.EntiFormatori.IdAllegatoDocDelega,
                    };
                }
                else
                {
                    step3model = new Step3EnteFormatoreModel();
                }

                if (!String.IsNullOrEmpty(step3model.TipologiEnteFormatore))
                    step3model.TipologiEnteFormatoreDesc = dzTipologiaEnteFormatore.FirstOrDefault(dzTipologiaEnteFormatore => dzTipologiaEnteFormatore.Codice == step3model.TipologiEnteFormatore)?.Valore;

                if (!String.IsNullOrEmpty(step3model.RuoloSoggetto))
                    step3model.RuoloSoggettoDesc = dzRuoloSoggetto.FirstOrDefault(dzRuoloSoggetto => dzRuoloSoggetto.Codice == step3model.RuoloSoggetto)?.Valore;

                if (model.RacUserEntiFormatori?.EntiFormatori?.IndirizzoSedeLegale != null)
                {
                    step4model = new Step4SedeLegaleModel()
                    {
                        Indirizzo = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Indirizzo,
                        NumeroCivico = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Civico,
                        Cap = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Cap,
                        Provincia = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.CodiceProvincia,
                        Comune = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Comune,
                    };
                }
                else
                {
                    step4model = new Step4SedeLegaleModel();
                }

                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step4model.RecapitoTelefonico = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoSl;
                    step4model.Email = model.RacUserEntiFormatori.EntiFormatori.EmailSl;
                    step4model.Pec = model.RacUserEntiFormatori.EntiFormatori.PecSl;
                }

                if (!String.IsNullOrEmpty(step4model.Provincia))
                    step4model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step4model.Provincia)?.Valore;

                if (!String.IsNullOrEmpty(step4model.Comune))
                    step4model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step4model.Comune)?.Valore;

                if (model.RacUserEntiFormatori?.EntiFormatori != null)
                {
                    step5model = new Step5DatiOperativiModel()
                    {
                        RegioneOperazioni = model.RacUserEntiFormatori.EntiFormatori.CodiceListRegioniOperativo,
                        Indirizzo = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Indirizzo,
                        NumeroCivico = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Civico,
                        Cap = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Cap,
                        Provincia = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.CodiceProvincia,
                        Comune = model.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Comune,
                        RecapitoTelefonico = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoSop,
                        Email = model.RacUserEntiFormatori.EntiFormatori.EmailSop,
                        Pec = model.RacUserEntiFormatori.EntiFormatori.PecSop,
                        NomeReferente = model.RacUserEntiFormatori.EntiFormatori.NomeRefSegr,
                        CognomeReferente = model.RacUserEntiFormatori.EntiFormatori.CognomeRefSegr,
                        RecapitoTelefonicoReferente = model.RacUserEntiFormatori.EntiFormatori.NumTelefonoRefSegr,
                        EmailReferente = model.RacUserEntiFormatori.EntiFormatori.EmailRefSegr,
                        Users = dbContext.RacUserEntiFormatori.Include(ruef => ruef.User).Where(ruef => ruef.IdEntiFormatori == model.RacUserEntiFormatori.EntiFormatori.IdEnteFormatore && ruef.User.Attivo).OrderBy(ruef => ruef.User.Cognome).Select(ruef => new UserBean()
                        {
                            Nome = ruef.User.Nome,
                            Cognome = ruef.User.Cognome,
                            Ruolo = dbContext.UserRoles.Include(ur => ur.Role).First(ur => ur.UserId == ruef.User.Id).Role.Name,
                        }).ToList()
                    };
                }
                else
                {
                    step5model = new Step5DatiOperativiModel();
                }

                if (!String.IsNullOrEmpty(step5model.RegioneOperazioni))
                    step5model.RegioneOperazioniList = step5model.RegioneOperazioni.Split(',').ToList();

                if (!String.IsNullOrEmpty(step5model.Provincia))
                    step5model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step5model.Provincia)?.Valore;

                if (!String.IsNullOrEmpty(step5model.Comune))
                    step5model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step5model.Comune)?.Valore;
                
                if (model.RacUserEntiValidatori?.EntiValidatori != null)
                {
                    step7model = new Step7EnteValidatoreModel()
                    {
                        RagioneSociale = model.RacUserEntiValidatori.EntiValidatori.RagioneSociale,
                        CodiceFiscale = model.RacUserEntiValidatori.EntiValidatori.CodiceFiscale,
                        RegioneOperazioni = model.RacUserEntiValidatori.EntiValidatori.CodideListRegioniCompetenza
                    };
                }
                else
                {
                    step7model = new Step7EnteValidatoreModel();
                }

                if (!string.IsNullOrEmpty(step7model.RegioneOperazioni))
                {
                    step7model.RegioneOperazioniList = step7model.RegioneOperazioni.Split(',').ToList();
                }

                step6model = new Step6PrivacyModel()
                {
                    Privacy = false,
                    DataPrivacy = model.DtAccettazionePrivacy
                };
            }
        }
        
        public async Task LoadEnteFormatore(int id)
        {
            var model = dbContext.DatiEnteFormatore
                .AsNoTracking()
                .Include(ef => ef.IndirizzoSedeOperativa)
                .Include(ef => ef.IndirizzoSedeLegale)
                .Include(ef => ef.RacUserEntiFormatori)
                .ThenInclude(r => r.User)
                .FirstOrDefault(x => x.IdEnteFormatore == id);
            
            var ruoliUtentiEnte = new DtoClassification(dbContext).GetAll(DzType.CDRUOLOSOG).ToList();
            
            if (model != null)
            {
                step3model = new Step3EnteFormatoreModel()
                {
                    TipologiEnteFormatore = model.CodiceTipologia,
                    RagioneSociale = model.RagioneSociale,
                    PartitaIva = model.PartitaIva,
                    CodiceFiscale = model.CodiceFiscale,
                    RuoloSoggetto =  model.RacUserEntiFormatori.Any() ?  model.RacUserEntiFormatori.First().CodiceRuoloSoggetto : "",
                    DocumentoDelega = model.IdAllegatoDocDelega,
                };

                if (!string.IsNullOrEmpty(step3model.TipologiEnteFormatore))
                {
                    step3model.TipologiEnteFormatoreDesc = dzTipologiaEnteFormatore.FirstOrDefault(dzTipologiaEnteFormatore => dzTipologiaEnteFormatore.Codice == step3model.TipologiEnteFormatore)?.Valore;
                }

                if (!string.IsNullOrEmpty(step3model.RuoloSoggetto))
                {
                    step3model.RuoloSoggettoDesc = dzRuoloSoggetto.FirstOrDefault(dzRuoloSoggetto => dzRuoloSoggetto.Codice == step3model.RuoloSoggetto)?.Valore;
                }
                
                step4model = new Step4SedeLegaleModel
                {
                    Indirizzo = model.IndirizzoSedeLegale.Indirizzo,
                    NumeroCivico = model.IndirizzoSedeLegale.Civico,
                    Cap = model.IndirizzoSedeLegale.Cap,
                    Provincia = model.IndirizzoSedeLegale.CodiceProvincia,
                    Comune = model.IndirizzoSedeLegale.Comune,
                    RecapitoTelefonico = model.NumTelefonoSl,
                    Email = model.EmailSl,
                    Pec = model.PecSl
                };
                
                if (!string.IsNullOrEmpty(step4model.Provincia))
                {
                    step4model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step4model.Provincia)?.Valore;
                }

                if (!string.IsNullOrEmpty(step4model.Comune))
                {
                    step4model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step4model.Comune)?.Valore;
                }

                step5model = new Step5DatiOperativiModel()
                {
                    RegioneOperazioni = model.CodiceListRegioniOperativo,
                    Indirizzo = model.IndirizzoSedeOperativa.Indirizzo,
                    NumeroCivico = model.IndirizzoSedeOperativa.Civico,
                    Cap = model.IndirizzoSedeOperativa.Cap,
                    Provincia = model.IndirizzoSedeOperativa.CodiceProvincia,
                    Comune = model.IndirizzoSedeOperativa.Comune,
                    RecapitoTelefonico = model.NumTelefonoSop,
                    Email = model.EmailSop,
                    Pec = model.PecSop,
                    NomeReferente = model.NomeRefSegr,
                    CognomeReferente = model.CognomeRefSegr,
                    RecapitoTelefonicoReferente = model.NumTelefonoRefSegr,
                    EmailReferente = model.EmailRefSegr,
                    Users = model.RacUserEntiFormatori.Where(ruef => ruef.User.Attivo).OrderBy(ruef => ruef.User.Cognome).Select(ruef => new UserBean()
                    {
                        Nome = ruef.User.Nome,
                        Cognome = ruef.User.Cognome,
                        CodFiscale = ruef.User.CodiceFiscale.ToUpper(),
                        Ruolo = getRuoloEnteConverter(ruef.CodiceRuoloSoggetto,ruoliUtentiEnte)
                    }).ToList()
                };

                if (!string.IsNullOrEmpty(step5model.RegioneOperazioni))
                {
                    step5model.RegioneOperazioniList = step5model.RegioneOperazioni.Split(',').ToList();
                }

                if (!string.IsNullOrEmpty(step5model.Provincia))
                {
                    step5model.ProvinciaDesc = dzProvince.FirstOrDefault(dzProvince => dzProvince.Codice == step5model.Provincia)?.Valore;
                }

                if (!string.IsNullOrEmpty(step5model.Comune))
                {
                    step5model.ComuneDesc = dzComuniSedeLegale.FirstOrDefault(dzComuniSedeLegale => dzComuniSedeLegale.Codice == step5model.Comune)?.Valore;
                }

            }
            else
            {
                step3model = new Step3EnteFormatoreModel();
                step4model = new Step4SedeLegaleModel();
                step5model = new Step5DatiOperativiModel();
            }
        }
        
        private string getRuoloEnteConverter(string codice, List<dzGenericDTO> listaRuoli)
        {
            string ruolo = string.Empty;
            if(!string.IsNullOrEmpty(codice))
            {
                ruolo = listaRuoli.Where(r => r.Codice.Equals(codice)).FirstOrDefault().Valore;
            }
            return ruolo;
        }
        
        /// <summary>
        /// Salvataggio utente utente
        /// </summary>
        /// <param name="model"></param>
        /// <param name="sweetAlertService"></param>
        /// <param name="saveall">
        /// 0 Utente registato
        /// 1 Salvataggio EditUser
        /// 2 Salvataggio EditEnteFormatore
        /// </param>
        /// <returns></returns>
        public async Task<bool> Save(DtoUser model, SweetAlertService sweetAlertService, int saveall = 0)
        {
            try
            {
                ApplicationUser user2save = new ApplicationUser();

                if (saveall == 0 && (!model.step6model.Privacy || !model.step6model.Statements))
                {
                    await sweetAlertService.ShowAlert(new AlertArgs
                    {
                        Title = "Errore",
                        Text = "E' necessario accettare la privacy e le dichiarazioni per proseguire.",
                        DangerMode = true,
                        Button = new { Text = "Chiudi" },
                    });
                    return false;
                }

                if (!String.IsNullOrEmpty(model.UserId))
                {
                    user2save = dbContext.Users
                        .Include(x => x.UserRoles)
                        .ThenInclude(x => x.Role)
                        .Include(x => x.RacUserEntiFormatori)
                        .ThenInclude(x => x.EntiFormatori)
                        .ThenInclude(x => x.IndirizzoSedeLegale)
                        .Include(x => x.RacUserEntiFormatori)
                        .ThenInclude(x => x.EntiFormatori)
                        .ThenInclude(x => x.IndirizzoSedeOperativa)
                        .Include(x => x.DatiResidenza)
                        .ThenInclude(x => x.DatiIndirizzo)
                        .Include(x => x.RacUserEntiValidatori)
                        .ThenInclude(x => x.EntiValidatori)
                        .FirstOrDefault(x => x.Id == model.UserId);
                }

                if (saveall == 3)
                {
                    if (user2save.RacUserEntiValidatori == null)
                    {
                        user2save.RacUserEntiValidatori = new RacUserEntiValidatori();
                    }

                    if (user2save.RacUserEntiValidatori.EntiValidatori == null)
                    {
                        user2save.RacUserEntiValidatori.EntiValidatori = new EntiValidatori();
                    }
                }
                else
                {
                    if (user2save.RacUserEntiFormatori == null)
                        user2save.RacUserEntiFormatori = new RacUserEntiFormatori();

                    if (user2save.RacUserEntiFormatori.EntiFormatori == null)
                        user2save.RacUserEntiFormatori.EntiFormatori = new EntiFormatori(); 
                }
                
                if (user2save.DatiResidenza == null)
                    user2save.DatiResidenza = new DatiResidenza();

                user2save.UserRoles.Clear();
                user2save.UserRoles.Add(new ApplicationUserRole() { RoleId = model.step1model.TipologiaEnteFormatore, UserId = user2save.Id });
                user2save.Cittadinanza = model.step1model.Cittadinanza;
                user2save.CodiceFiscale = model.step1model.CodiceFiscale;
                user2save.Cognome = model.step1model.Cognome;
                user2save.DataNascita = model.step1model.DataNascita.Value;
                user2save.Email = model.step1model.Email;
                user2save.LuogoNascita = model.step1model.LuogoNascita;
                user2save.Nazionalita = model.step1model.Nazionalita;
                user2save.Nome = model.step1model.Nome;
                user2save.Pec = model.step1model.Pec;
                user2save.NumeroRecapitoTelefonico = model.step1model.RecapitoTelefonico;
                user2save.TipoRecapitoTelefonico = model.step1model.TipologiaRecapitoTelefonico;
                user2save.DtAccettazionePrivacy = DateTime.Now;

                //user2save.DatiResidenza.DatiIndirizzo.Nazione = model.step2model.Nazione;
                //user2save.DatiResidenza.DatiIndirizzo.Indirizzo = model.step2model.Indirizzo;
                //user2save.DatiResidenza.DatiIndirizzo.Civico = model.step2model.NumeroCivico;
                //user2save.DatiResidenza.DatiIndirizzo.Cap = model.step2model.Cap;
                //user2save.DatiResidenza.DatiIndirizzo.CodiceProvincia = model.step2model.Provincia;
                //user2save.DatiResidenza.DatiIndirizzo.Comune = model.step2model.Comune;

                user2save.DatiResidenza.IdUser = user2save.Id;
                user2save.DatiResidenza.UtenteUltimoAggiornamento = user2save.Id;
                user2save.DatiResidenza.DtUltimoAggiornamento = DateTime.Now;
                user2save.DatiResidenza.DatiIndirizzo.UtenteUltimoAggiornamento = user2save.Id;
                user2save.DatiResidenza.DatiIndirizzo.DtUltimoAggiornamento = DateTime.Now;

                if (saveall is 0 or 2)
                {
                    user2save.RacUserEntiFormatori.EntiFormatori.CodiceTipologia = model.step3model.TipologiEnteFormatore;
                    user2save.RacUserEntiFormatori.EntiFormatori.RagioneSociale = model.step3model.RagioneSociale;
                    user2save.RacUserEntiFormatori.EntiFormatori.PartitaIva = model.step3model.PartitaIva;
                    user2save.RacUserEntiFormatori.EntiFormatori.CodiceFiscale = model.step3model.CodiceFiscale;
                    user2save.RacUserEntiFormatori.CodiceRuoloSoggetto = model.step3model.RuoloSoggetto;
                    user2save.RacUserEntiFormatori.EntiFormatori.IdAllegatoDocDelega = model.step3model.DocumentoDelega;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Indirizzo = model.step4model.Indirizzo;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Civico = model.step4model.NumeroCivico;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Cap = model.step4model.Cap;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.CodiceProvincia = model.step4model.Provincia;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.Comune = model.step4model.Comune;
                    user2save.RacUserEntiFormatori.EntiFormatori.NumTelefonoSl = model.step4model.RecapitoTelefonico;
                    user2save.RacUserEntiFormatori.EntiFormatori.EmailSl = model.step4model.Email;
                    user2save.RacUserEntiFormatori.EntiFormatori.PecSl = model.step4model.Pec;
                    user2save.RacUserEntiFormatori.EntiFormatori.CodiceListRegioniOperativo = String.Join(",", model.step5model.RegioneOperazioniList);
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Indirizzo = model.step5model.Indirizzo;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Civico = model.step5model.NumeroCivico;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Cap = model.step5model.Cap;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.CodiceProvincia = model.step5model.Provincia;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.Comune = model.step5model.Comune;
                    user2save.RacUserEntiFormatori.EntiFormatori.NumTelefonoSop = model.step5model.RecapitoTelefonico;
                    user2save.RacUserEntiFormatori.EntiFormatori.EmailSop = model.step5model.Email;
                    user2save.RacUserEntiFormatori.EntiFormatori.PecSop = model.step5model.Pec;
                    user2save.RacUserEntiFormatori.EntiFormatori.NomeRefSegr = model.step5model.NomeReferente;
                    user2save.RacUserEntiFormatori.EntiFormatori.CognomeRefSegr = model.step5model.CognomeReferente;
                    user2save.RacUserEntiFormatori.EntiFormatori.NumTelefonoRefSegr = model.step5model.RecapitoTelefonicoReferente;
                    user2save.RacUserEntiFormatori.EntiFormatori.EmailRefSegr = model.step5model.EmailReferente;
                    user2save.RacUserEntiFormatori.EntiFormatori.IdUserCreatore = user2save.Id;
                    user2save.RacUserEntiFormatori.EntiFormatori.UtenteUltimoAggiornamento = user2save.Id;
                    user2save.RacUserEntiFormatori.EntiFormatori.DtUltimoAggiornamento = DateTime.Now;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.UtenteUltimoAggiornamento = user2save.Id;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeLegale.DtUltimoAggiornamento = DateTime.Now;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.UtenteUltimoAggiornamento = user2save.Id;
                    user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.DtUltimoAggiornamento = DateTime.Now;
                    user2save.CodiceStatoIscrizione = DatabaseUtils.COD_STATO_ISCRITTO;
                }

                if (saveall == 3)
                {
                    user2save.RacUserEntiValidatori.EntiValidatori.RagioneSociale = model.step7model.RagioneSociale;
                    user2save.RacUserEntiValidatori.EntiValidatori.CodiceFiscale = model.step7model.CodiceFiscale;
                    user2save.RacUserEntiValidatori.EntiValidatori.CodideListRegioniCompetenza = string.Join(",", model.step7model.RegioneOperazioniList);
                }
                
                if (string.IsNullOrEmpty(model.UserId))
                {
                    user2save.Id = Guid.NewGuid().ToString();
                    dbContext.Users.Add(user2save);
                }
                else
                {
                    user2save.UtenteUltimoAggiornamento = model.UserId;
                    
                    if (user2save.DatiResidenza.IdResidenza == 0)
                        dbContext.DatiResidenza.Add(user2save.DatiResidenza);

                    if (user2save.DatiResidenza.DatiIndirizzo.IdIndirizzo == 0)
                        dbContext.Indirizzi.Add(user2save.DatiResidenza.DatiIndirizzo);

                    if (saveall == 3)
                    {
                        if (user2save.RacUserEntiValidatori.EntiValidatori.IdEnteValidatore == 0)
                        {
                            dbContext.DatiEntiValidatori.Add(user2save.RacUserEntiValidatori.EntiValidatori);
                            dbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        if (user2save.RacUserEntiFormatori.EntiFormatori.IdEnteFormatore == 0)
                        {
                            dbContext.DatiEnteFormatore.Add(user2save.RacUserEntiFormatori.EntiFormatori);
                            dbContext.SaveChanges();
                            //user2save.RacUserEntiFormatori.IdEntiFormatori = user2save.RacUserEntiFormatori.EntiFormatori.IdEnteFormatore;
                            //dbContext.RacUserEntiFormatori.Add(user2save.RacUserEntiFormatori);
                        }

                        if (user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa.IdIndirizzo == 0)
                            dbContext.Indirizzi.Add(user2save.RacUserEntiFormatori.EntiFormatori.IndirizzoSedeOperativa);
                    }
                    
                    

                    dbContext.Users.Update(user2save);
                }
                dbContext.SaveChanges();

                switch (saveall)
                {
                    case 0:
                    case 3:
                        await SendEmailConfirm();
                        await sweetAlertService.ShowAlert(new AlertArgs
                        {
                            Title = "Registrazione",
                            Text = "Iscrizione completata correttamente.",
                            DangerMode = true,
                            Button = new { Text = "Chiudi" }
                        });
                        break;
                    case 1:
                        await sweetAlertService.ShowAlert(new AlertArgs
                        {
                            Title = "Modifica Utente",
                            Text = "Utente salvato correttamente",
                            DangerMode = true,
                            Button = new { Text = "Chiudi" }
                        });
                        break;
                    case 2:
                        await sweetAlertService.ShowAlert(new AlertArgs
                        {
                            Title = "Modifica Ente Formatore",
                            Text = "Dati ente formatore aggiornati correttamente",
                            DangerMode = true,
                            Button = new { Text = "Chiudi" }
                        });
                        break;
                }

                return true;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error {message}", ex.Message);
                await sweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Registrazione",
                    Text = "Si sono verificati dei problemi, riprovare più tardi.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return false;
            }
        }
        
        


        private async Task SendEmailConfirm()
        {
            try
            {
                // send email using mailkit
                var smtpconfig = dbContext.DzEndpoint.FirstOrDefault(x => x.Codice == "SMTP" && x.Attivo);
                var smtpusessl = dbContext.DzClassification.FirstOrDefault(x => x.Codice == Constants.Dz_SmtpUseSsl && x.Attivo);
                if (smtpconfig != null && smtpusessl != null)
                {
                    var host = smtpconfig.Endpoint;
                    var port = Convert.ToInt32(smtpconfig.Tns);
                    var usessl = smtpusessl.Val0;
                    var username = smtpconfig.Username;
                    var password = smtpconfig.Password;
                    SmtpSender sender = JsonConvert.DeserializeObject<SmtpSender>(smtpconfig.Note);

                    if (String.IsNullOrEmpty(sender?.Address))
                    {
                        logger.LogError("SMTP sender non configurato");
                        return;
                    }
                    var emaildata = dbContext.DzClassification.FirstOrDefault(x => x.Codice == Constants.Dz_EmailData && x.Attivo);
                    var subject = emaildata?.Val2;
                    var body = emaildata?.Val3;

                    var model = dbContext.Users
                        .Include(x => x.RacUserEntiFormatori)
                        .ThenInclude(x => x.EntiFormatori)
                        .FirstOrDefault(x => x.Id == this.UserId);

                    foreach (var p in model.GetType().GetProperties())
                    {
                        if (body.Contains($"{{{p.Name.ToUpper()}}}"))
                            body = body.Replace($"{{{p.Name.ToUpper()}}}", HtmlUtils.Codifica(p.GetValue(model)?.ToString()));
                    }

                    var message = new MimeMessage();
                    message.From.Add(new MailboxAddress(sender.Name, sender.Address));
                    message.To.Add(new MailboxAddress("Recipient Name", model.Email));
                    message.Subject = subject;

                    message.Body = new TextPart("html")
                    {
                        Text = body
                    };

                    using (var client = new SmtpClient())
                    {
                        client.Connect(host, port, (SecureSocketOptions) usessl);
                        // solo se il server SMTP richiede autenticazione
                        if (!string.IsNullOrEmpty(username))
                            client.Authenticate(username, password);
                        client.Send(message);
                        client.Disconnect(true);
                    }
                }
                else
                {
                    logger.LogError("SMTP non configurato per uno dei 2 parametri mancante");
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Errore in SendEmailConfirm : {message}", ex.Message);
            }
        }
        
        public dzGenericDTO Get(DzType type, string id)
        {
            try
            {
                var dto = dbContext.DzClassification.AsNoTracking()
                    .Where(i => i.Codice == type.ToString() && i.Val1 == id && i.Attivo)
                    .Select(x => new dzGenericDTO()
                    {
                        Codice = x.Val1,
                        Valore = x.Val2,
                    })
                    .SingleOrDefault();

                return dto;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in dzGenericDTO.Get:{message}", ex.Message);
                return null;
            }
        }
        
        public DzClassification? GetDzClassification(string codice)
        {
            try
            {
                var row = dbContext.DzClassification.Where(dzc => dzc.Codice.Equals(codice) && dzc.Attivo).FirstOrDefault();
                return row;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            }
            return null;
        }

        public List<string> GetAreePertinenzaUtente(ClaimsPrincipal user)
        {
            try
            {
                var model = dbContext.Users
                    .Include(u => u.RacUserEntiValidatori)
                    .ThenInclude(r => r.EntiValidatori)
                    .FirstOrDefault(x => x.Id == user.FindFirstValue(ClaimTypes.NameIdentifier));
                return model.RacUserEntiValidatori.EntiValidatori.CodideListRegioniCompetenza.Split(",").ToList();
            }
            catch (Exception ex)
            {
                //_logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                return [];
            }
        }
        #endregion Public Methods
    }
}
