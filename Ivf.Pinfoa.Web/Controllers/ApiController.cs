using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using Ivf.Pinfoa.Web.Models.Client.FastId;
using Ivf.Pinfoa.Web.Client;
using Ivf.Pinfoa.Web.Utility;
using Ivf.Pinfoa.Data.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Authorization;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models.Response;
using Ivf.Pinfoa.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Controllers;

public class ApiController(
    ILogger<ApiController> logger,
    PinfoaDbContext db,
    UserManager<ApplicationUser> userManager,
    IUserStore<ApplicationUser> userStore,
    IPasswordHasher<ApplicationUser> passwordHasher,
    FastIdClient fastIdClient) : BaseController(logger)
{
    public class LoginDto
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }
    
    public class UserDto
    {
        public string? CodFiscaleEnteFormatore  { get; set; }
        public string? CodFiscaleUser  { get; set; }
        public required string Nome  { get; set; }
        public required string Cognome  { get; set; }
        public required string Email  { get; set; }
        public string? Cittadinanza  { get; set; }
        public string? Nazionalita  { get; set; }
        public string? Pec  { get; set; }
        public string? Telefono  { get; set; }
        public required string CodRuoloSoggetto  { get; set; }
    }
    
    public class DocenteDto
    {
        public required string Nome { get; set; }
        public required string Cognome { get; set; }
        public required string CodiceFiscale { get; set; }
        public required string TitoloStudio { get; set; }
    }
    public class EventoFormativoDto
    {
        public string? CodFiscaleEnteFormatore  { get; set; }
        public string? CodFiscaleUser { get; set; }
        public string? Titolo  { get; set; }
        public int? IdNorma { get; set; }
        public string? TipoProduzione { get; set; }
        public string? CodiceRuolo { get; set; }
        public string? CodiceMetodologiaDidatica { get; set; }
        public bool? FlgRiduzioneOrario20 {get; set; }
        public bool? FlgRiduzioneOrario30 {get; set; }
        public List<string>? CodiciSpece { get; set; }
        public string? CodiceRegione { get; set; }
        public DocenteDto? ResponsabileScientifico { get; set; }
        public string? CodiceTipoVerificaFinale { get; set; }
        /// <summary>
        /// Tipo corso (DZ_CLASSIFICATION CDTPCORSO): "ST" standard, "AG" aggiornamento.
        /// Se inviato deve essere configurato in classification; se assente vale "ST".
        /// </summary>
        public string? CodTipoCorso { get; set; }
        public int NumeroMassimoPartecipanti { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }
        public string? EndpointFad { get; set; }
        public string? SedeSvolgimento { get; set; }
        public string? Indirizzo { get; set; }
        public string? Civico { get; set; }
        public string? Cap { get; set; }
        public string? CodiceProvincia { get; set; }
        public string? Comune { get; set; }
        public string? EmailSegretaria { get; set; }
        public string? NumeroTelefonoSegreteria { get; set; }
        public List<DocenteDto>? Docenti { get; set; }
        public int FlgClonato { get; set; }
        public int? IdEventoFormativoOriginario { get; set; }

    }

    public class FileDto
    {
        public int IdAllegato { get; set; }
        public int IdProgrammaFormativo { get; set; }
        public IFormFile File { get; set; }
    }

    public class AllegatoResponseDto
    {
        public int IdAllegato { get; set; }
        public required string TipoAllegatto { get; set; }
        public string? CodiceFiscale { get; set; }
    }

    public class EventoFormativoResponseDto : GeneralResponseMessage
    {
        public List<AllegatoResponseDto> Allegati { get; set; }
        public int IdEventoFormativo { get; set; }
    }

    public class SoggettoFormatoDto
    {
        public required string CodiceFiscale { get; set; }
        public required string Nome { get; set; }
        public required string Cognome { get; set; }
        public DateOnly DataSuperamentoCorso { get; set; }
        /// <summary>
        /// Ignorata: la scadenza è calcolata dal sistema in base alla tipologia di destinatari
        /// del programma formativo. Mantenuta per compatibilità con i client esistenti.
        /// </summary>
        public DateOnly? DataScadenzaFormazione { get; set; }
        public int IdProgrammaFormativo { get; set; }
    }

    public class GeneralResponseMessage
    {
        public required string ReturnCode { get; set; }
        public required string Message  { get; set; }
    }

    public class StatoDto : GeneralResponseMessage
    {
        public int? IdStato { get; set; }
        public string? DescrizioneStato { get; set; }
        public DateTime? DataUltimoAggiornamentoStato { get; set; }
        public string? NoteCambioStato { get; set; }
        public string? UtenteUltimoAggiornamentoStato { get; set; }
    }

    public class StatoEventoFormativoDto
    {
        public int IdEventoFormativo { get; set; }
        public int? IdStato { get; set; }
        public string? DescrizioneStato { get; set; }
        public DateTime? DataUltimoAggiornamentoStato { get; set; }
        public string? NoteCambioStato { get; set; }
        public string? UtenteUltimoAggiornamentoStato { get; set; }
    }

    public class StatiEventiFormativiResponseDto : GeneralResponseMessage
    {
        public List<StatoEventoFormativoDto> Stati { get; set; } = new();
    }

    public class SoggettoFormatoResponseDto : GeneralResponseMessage
    {
        public int? IdSoggettoFormato { get; set; }

    }

    public class RatificaEventoFormativoDto
    {
        public string? CodFiscaleEnteFormatore { get; set; }
        public string? CodFiscaleUser { get; set; }
    }

    [HttpPost("/Api/Login")]
    [AllowAnonymous]
    [EnableRateLimiting(GeneralUtils.RATE_LIMIT_LOGIN)]
    public async Task<ActionResult> Login([FromBody] LoginDto dto, [FromHeader(Name = "ApiKey")] string apiKey)
    {
        try
        {
            var apikeyPresent = db.DzClassification.FirstOrDefault(dz => dz.Codice == "APIKEY" 
                                                                         && dz.Val1 == dto.Username 
                                                                         && dz.Val2 == dto.Password 
                                                                         && dz.Val3 == apiKey);
            
            if (apikeyPresent == null)
            {
                return Unauthorized();
            }
            
            var enteFormatore = await db.DatiEnteFormatore.FindAsync(apikeyPresent.Val0 ?? 0);
            
            if (enteFormatore == null)
            {
                return Unauthorized();
            }
            
            var user = await userManager.FindByNameAsync(dto.Username);
            
            if (user == null)
            {
                return Unauthorized();
            }
            
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            
            if (result != PasswordVerificationResult.Success)
            {
                return Unauthorized();
            }
            
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Name, user.UserName!)
            };

            var creds = new SigningCredentials(JwtSettings.ChiaveFirma, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                issuer: JwtSettings.Issuer,
                audience: JwtSettings.Audience,
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );
            var tokenHandler = new JwtSecurityTokenHandler();

            return SendResponse(new
            {
                token = tokenHandler.WriteToken(token),
                generalResponseMessage = new GeneralResponseMessage
                {
                    ReturnCode = "0",
                    Message = string.Empty
                }
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }
    
    [HttpPost("/Api/AddUser/{idUser}")]
    [AllowAnonymous]
    public async Task<ActionResult> AddUser(string idUser, [FromBody] UserDto dto)
    {
        logger.LogInformation("AddUser {I}", idUser);
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            return authError;
        }
        try
        {
            logger.LogInformation("AddUser -> inizio controlli");
            if (idUser == "0")
            {
                if (!CodiceFiscaleUtils.ControlloFormaleOk(dto.CodFiscaleUser ?? ""))
                {
                    logger.LogError("Codice fiscale non corretto:"+LogHelper.Maschera(dto.CodFiscaleUser));
                    return SendResponse(new GeneralResponseMessage
                    {
                        ReturnCode = "1",
                        Message = "Il campo codice fiscale utente è obbligatorio"
                    });
                }
                else
                {
                    logger.LogInformation("Codice fiscale in input:"+LogHelper.Maschera(dto.CodFiscaleUser));
                }

                if (string.IsNullOrEmpty(dto.CodFiscaleEnteFormatore))
                {
                    return SendResponse(new GeneralResponseMessage
                    {
                        ReturnCode = "101",
                        Message = "CodFiscaleEnteFormatore non valorizzato"
                    });
                }
                
                var enteFormatore = db.DatiEnteFormatore.FirstOrDefault(ef => ef.CodiceFiscale == dto.CodFiscaleEnteFormatore && ef.Attivo);
                if (enteFormatore == null)
                {
                    logger.LogError("enteFormatore non trovato con cf " + LogHelper.Maschera(dto.CodFiscaleEnteFormatore));
                    return SendResponse(new GeneralResponseMessage
                    {
                        ReturnCode = "400",
                        Message = "Ente formatore non trovato"
                    }, HttpStatusCode.BadRequest);
                }

                ApplicationUser? utenteSistema = null;

                var utentiCf = db.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .Where(u => u.CodiceFiscale == dto.CodFiscaleUser)
                    .ToList();

                // Utenti da ripulire prima del reinserimento (operatori e enti formatori
                // con iscrizione parziale): esclusi dalle verifiche successive
                var utentiDaRipulire = utentiCf.Where(DaRipulirePrimaDiAddUser).ToList();
                var utenti = utentiCf.Except(utentiDaRipulire).ToList();
                if (utentiDaRipulire.Count > 0)
                {
                    logger.LogInformation("AddUser -> {N} utenti da ripulire per cf {CodiceFiscale}", utentiDaRipulire.Count, LogHelper.Maschera(dto.CodFiscaleUser));
                }

                if (utenti.Count > 1)
                {
                    logger.LogInformation("trovati più utenti con cf " + LogHelper.Maschera(dto.CodFiscaleUser));

                    utenteSistema = utenti.FirstOrDefault(u => u.Attivo);
                }
                else if(utenti.Count == 1)
                {
                    utenteSistema = utenti.FirstOrDefault();
                }          
                
                if (utenteSistema != null)
                {
                    logger.LogInformation("utente trovato con cf " + LogHelper.Maschera(dto.CodFiscaleUser));

                    bool enteBelongsUser = db.RacUserEntiFormatori.Include(r => r.EntiFormatori)
                    .Any(r => r.IdUser == utenteSistema.Id
                        && r.EntiFormatori.CodiceFiscale == dto.CodFiscaleEnteFormatore
                        && utenteSistema.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO);

                    if (utenteSistema.Attivo)
                    {                   
                        // Caso 1: utente con ruolo consultatore → conversione a ente formatore
                        bool isConsultatore = utenteSistema.UserRoles
                            .Any(ur => ur.Role?.NormalizedName?.Trim() == RoleUtils.ROLE_CONSULTATORE);

                        if (isConsultatore)
                        {
                            var success = await UpdateIfConsultatore(dto, utenteSistema, enteFormatore);

                            if (!success)
                            {
                                logger.LogError("Errore nella conversione utente con ruolo consultatore a ente formatore");
                                return SendResponse(new GeneralResponseMessage
                                {
                                    ReturnCode = "500",
                                    Message = "Errore nella conversione utente con ruolo consultatore a ente formatore"
                                }, HttpStatusCode.InternalServerError);
                            }

                            logger.LogInformation("Utente con ruolo consultatore convertito a ente formatore - RC 0");
                            return SendResponse(new GeneralResponseMessage
                            {
                                ReturnCode = "0",
                                Message = "Utente con ruolo consultatore convertito a ente formatore"
                            });
                        }

                        // Caso 2: utente già presente con questo ente formatore → RC 15
                        if (enteBelongsUser)
                        {
                            logger.LogInformation("Utente già presente con cf {CodiceFiscale} ed Ente Formatore ID {IdEnteFormatore} - RC 15", LogHelper.Maschera(dto.CodFiscaleUser), enteFormatore.IdEnteFormatore);
                            return SendResponse(new GeneralResponseMessage
                            {
                                ReturnCode = "15",
                                Message = "Utente già presente"
                            });
                        }

                        // Caso 3: utente attivo registrato sotto un altro ente o con altro ruolo → RC 102
                        logger.LogInformation("Utente già iscritto sotto altro ente o ruolo - RC 102");
                        return SendResponse(new GeneralResponseMessage
                        {
                            ReturnCode = "102",
                            Message = "Utente già iscritto sotto altro ente o ruolo"
                        });
                    }
                    else if(!utenteSistema.Attivo && utenteSistema.CodiceStatoIscrizione == 12)
                    {
                        // Update inactive user email adding "x" to string like "test@example.comx
                        utenteSistema.Email = utenteSistema.Email + "x";
                        utenteSistema.UserName = utenteSistema.UserName + "x";
                        utenteSistema.NormalizedUserName = utenteSistema.UserName.ToUpper();
                        utenteSistema.DtUltimoAggiornamento = DateTime.Now;
                        utenteSistema.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;
                        db.Users.Update(utenteSistema);
                        await db.SaveChangesAsync();
                    }
                }        
                
                var user = Activator.CreateInstance<ApplicationUser>();

                user.Id = Guid.NewGuid().ToString();
                user.CodiceFiscale = dto.CodFiscaleUser;
                user.Nome = dto.Nome;
                user.Cognome = dto.Cognome;
                user.UserName = dto.Email;
                user.Email = dto.Email;
                user.Pec = dto.Pec;
                user.Cittadinanza = dto.Cittadinanza ?? "ITA";
                user.Nazionalita = dto.Nazionalita ?? "ITA";
                user.NumeroRecapitoTelefonico = dto.Telefono;
                user.TipoRecapitoTelefonico = "CAS";
                user.DtAccettazionePrivacy = DateTime.Now;
                user.CodiceStatoIscrizione = DatabaseUtils.COD_STATO_ISCRITTO;
                user.DataNascita = UserUtility.GetBirthDate(dto.CodFiscaleUser!);
                user.LuogoNascita = db.ComuniProvince.FirstOrDefault(cp =>
                    cp.CodiceCatastale == dto.CodFiscaleUser!.Substring(11, 4))?.Comune ?? "N/D";
                user.Attivo = true;
                
                await userStore.SetUserNameAsync(user, dto.Email, CancellationToken.None);
                
                var password = PasswordUtils.GeneraPasswordCasuale();

                await using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    if (utentiDaRipulire.Count > 0)
                    {
                        foreach (var utenteDaRipulire in utentiDaRipulire)
                        {
                            RipulisciUtente(utenteDaRipulire);
                        }
                        await db.SaveChangesAsync();
                    }

                    var result = await userManager.CreateAsync(user, password);
                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync();
                        logger.LogError("errore nella creazione utente");
                        return SendResponse(new GeneralResponseMessage
                        {
                            ReturnCode = "500",
                            Message = result.Errors.FirstOrDefault()?.Description
                        }, HttpStatusCode.InternalServerError);
                    }
                    var userId = await userManager.GetUserIdAsync(user);
                    
                    // ruolo cercato per nome: l'Id dipende dal database
                    var ruoloEnteFormatore = await db.Roles.FirstAsync(r => r.NormalizedName == RoleUtils.ROLE_ENTE_FORMATORE);
                    var userRole = new ApplicationUserRole()
                    {
                        UserId = userId,
                        RoleId = ruoloEnteFormatore.Id
                    };
                    db.UserRoles.Add(userRole);
                    await db.SaveChangesAsync();
                    
                    var racUserEntiFormatori = new RacUserEntiFormatori()
                    {
                        IdUser = userId,
                        CodiceRuoloSoggetto = dto.CodRuoloSoggetto,
                        EntiFormatori = enteFormatore,
                    };
                    db.RacUserEntiFormatori.Add(racUserEntiFormatori);
                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    logger.LogError(ex, "Errore nella creazione utente {CodiceFiscale}", LogHelper.Maschera(dto.CodFiscaleUser));
                    return SendResponse(new GeneralResponseMessage
                    {
                        ReturnCode = "500",
                        Message = "Errore nella creazione utente"
                    }, HttpStatusCode.InternalServerError);
                }
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "0",
                    Message = "utente inserito con successo"
                }, HttpStatusCode.Created);
            }
            else
            {
                var user = db.Users.FirstOrDefault(u => u.CodiceFiscale == dto.CodFiscaleUser && u.Attivo);
                if (user == null)
                {
                    logger.LogError("utente non trovato in aggiornamento");
                    return SendResponse(new GeneralResponseMessage
                    {
                        ReturnCode = "400",
                        Message = "Utente non trovato"
                    }, HttpStatusCode.BadRequest);
                }
                user.Nome = dto.Nome;
                user.Cognome = dto.Cognome;
                user.UserName = dto.Email;
                user.Email = dto.Email;
                user.Pec = dto.Pec;
                user.NumeroRecapitoTelefonico = dto.Telefono;
                
                db.Users.Update(user);
                await db.SaveChangesAsync();
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "0",
                    Message = "utente aggiornato con successo"
                });
            }
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }
    
    /// <summary>
    /// Indica se un utente già presente con lo stesso codice fiscale va disattivato e
    /// rinominato prima di reinserirlo da piattaforma esterna:
    /// - operatore IZSLER (attivo o disattivo);
    /// - ente formatore con iscrizione parziale.
    /// Gli utenti già disattivati e rinominati (username terminante con "x") non vengono
    /// ripuliti di nuovo, per non accumulare "x" a ogni chiamata.
    /// </summary>
    private static bool DaRipulirePrimaDiAddUser(ApplicationUser utente)
    {
        bool giaRipulito = !utente.Attivo
                           && (utente.UserName ?? string.Empty).EndsWith("x", StringComparison.OrdinalIgnoreCase);
        if (giaRipulito)
        {
            return false;
        }

        var ruoli = utente.UserRoles
            .Select(ur => ur.Role?.NormalizedName?.Trim())
            .ToList();

        bool isOperatore = ruoli.Contains(RoleUtils.ROLE_OPERATORE_IZSLER);
        bool isEnteFormatoreIscrizioneParziale = ruoli.Contains(RoleUtils.ROLE_ENTE_FORMATORE)
                                                 && utente.CodiceStatoIscrizione < DatabaseUtils.COD_STATO_ISCRITTO;

        return isOperatore || isEnteFormatoreIscrizioneParziale;
    }

    /// <summary>
    /// Disattiva l'utente e aggiunge una "x" a username ed email, liberandoli per il nuovo inserimento.
    /// </summary>
    private void RipulisciUtente(ApplicationUser utente)
    {
        logger.LogInformation("AddUser -> ripulisco utente {IdUtente} (attivo={Attivo}, statoIscrizione={Stato})",
            utente.Id, utente.Attivo, utente.CodiceStatoIscrizione);

        utente.Attivo = false;
        utente.UserName = utente.UserName + "x";
        utente.NormalizedUserName = utente.UserName.ToUpper();
        if (!string.IsNullOrEmpty(utente.Email))
        {
            utente.Email = utente.Email + "x";
            utente.NormalizedEmail = utente.Email.ToUpper();
        }
        utente.DtUltimoAggiornamento = DateTime.Now;
        utente.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;
        db.Users.Update(utente);
    }

    [HttpDelete("/Api/DeleteEventoFormativo/{idEventoFormativo}")]
    [AllowAnonymous]
    public async Task<ActionResult> DeleteEventoFormativo(string idEventoFormativo)
    {
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            return authError;
        }
        try
        {
            if (string.IsNullOrEmpty(idEventoFormativo))
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "idEventoFormativo non valorizzato"
                });
            }
            
            bool checkNum = int.TryParse(idEventoFormativo.Trim(),out int eventoId);
            if (!checkNum)
            {
                logger.LogError("idEventoFormativo non numerico");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "idEventoFormativo non numerico"
                });
            }

            int eventoFormativoId = eventoId;
            if (eventoFormativoId == 0)
            {
                logger.LogError("idEventoFormativo non corretto");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "idEventoFormativo non corretto"
                });
            }
            
            var eventoFormativi = db.ProgrammiFormativi.Include(ef => ef.Edizioni).Where(pf => pf.Attivo && pf.IdProgrammaFormativo == eventoFormativoId).ToList();
            var eventoFormativo = eventoFormativi.FirstOrDefault();
            if (eventoFormativo == null)
            {
                logger.LogError("Evento Formativo attivo non trovato con id {par}",eventoFormativoId);
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "idEventoFormativo non trovato"
                });
            }

            List<int> statiAmmessiCancellazione = new List<int>() {2, 11};
            bool checkStati = statiAmmessiCancellazione.Contains( eventoFormativo.IdStato) &&  statiAmmessiCancellazione.Contains(eventoFormativo.Edizioni.First().IdStato);
            if (!checkStati)
            {
                logger.LogError("stati non conformi per la cancellazione per id evento formativo {par}",eventoFormativoId);
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "stato evento formativo non conforme"
                });
            }

            Edizioni? edizione = db.Edizioni.FirstOrDefault(e => e.IdProgrammaFormativo == eventoFormativoId);
            if (edizione == null)
            {
                logger.LogError("errore recupero dati edizione per id evento formativo {par}",eventoFormativoId);
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "500",
                    Message = "errore recupero dati edizione"
                });
            }

            edizione.IdStato = 12;
            edizione.DtUltimoAggiornamento = DateTime.Now;
            edizione.NoteStato = "evento cancellato da console utente";
            db.Edizioni.Update(edizione);
            await db.SaveChangesAsync();
            logger.LogInformation("cancellata id edizione {par}",edizione.IdEdizione);
            
            ProgrammiFormativi? programmaFormativo = db.ProgrammiFormativi.FirstOrDefault(e => e.IdProgrammaFormativo == eventoFormativoId);
            if (programmaFormativo == null)
            {
                logger.LogError("errore recupero dati programma formativo per id evento formativo {par}",eventoFormativoId);
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "500",
                    Message = "errore recupero dati programma formativo"
                });
            }
            
            programmaFormativo.IdStato = 12;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
            programmaFormativo.NoteStato = "programma formativo cancellato da console utente";
            db.Edizioni.Update(edizione);
            await db.SaveChangesAsync();
            logger.LogInformation("cancellato id programma formativo {par}",programmaFormativo.IdProgrammaFormativo);

            return SendResponse(new GeneralResponseMessage() 
            {
                ReturnCode = "0",
                Message = "Evento formativo cancellato con successo"
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }
    
    
    [HttpPost("/Api/AddEventoFormativo/{idEventoFormativo}")]
    [AllowAnonymous]
    public async Task<ActionResult> AddEventoFormativo(string idEventoFormativo, [FromBody] EventoFormativoDto dto)
    {
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            return authError;
        }
        try
        {
            if (dto.Titolo.Length < 10)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo Titolo deve avere almeno 10 caratteri"
                });
            }

            if (dto.CodiceRuolo == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo Ruolo e mansione è obbligatorio"
                });
            }
            
            if (dto.IdNorma == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo norma è obbligatorio"
                });
            }
            
            if (dto.CodiceMetodologiaDidatica == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo metologia Didatita è obbligatorio"
                });
            }
            
            if (dto.CodiciSpece == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo specie è obbligatorio"
                });
            }
            
            if (dto.CodiceRegione == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo regione è obbligatorio"
                });
            }
            
            if (dto.CodiceTipoVerificaFinale == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo tipo verifica finale è obbligatorio"
                });
            }

            // Tipo corso: se inviato deve essere configurato in classification CDTPCORSO, se assente vale standard
            var codTipoCorso = string.IsNullOrWhiteSpace(dto.CodTipoCorso)
                ? ClassificationUtil.COD_TIPO_CORSO_STANDARD
                : dto.CodTipoCorso.Trim().ToUpperInvariant();
            var tipoCorsoValido = await db.DzClassification.AsNoTracking()
                .AnyAsync(dz => dz.Codice == DzType.CDTPCORSO.ToString() && dz.Val1 == codTipoCorso && dz.Attivo);
            if (!tipoCorsoValido)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo tipo corso non è valido (valori ammessi: ST, AG)"
                });
            }
            
            if (dto.NumeroMassimoPartecipanti == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo numero massimo partecipanti è obbligatorio"
                });
            }
            
            
            if (dto.NumeroMassimoPartecipanti < 1)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo numero massimo partecipanti è obbligatorio"
                });
            }
            
            if (dto.DataInizio == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo data inizio è obbligatorio"
                });
            }
            
            if (dto.DataFine == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo data fine è obbligatorio"
                });
            }
            
            if (dto.EmailSegretaria == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo email segretaria è obbligatorio"
                });
            }
            
            if (dto.NumeroTelefonoSegreteria == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo numero telefono segreteria è obbligatorio"
                });
            }
            

            var norma = db.NormeRiferimento.FirstOrDefault(n => n.IdNormaRiferimento == dto.IdNorma);
            
            if (norma == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Norma non trovata"
                }, HttpStatusCode.BadRequest);
            }
            
            var enteFormatore = db.DatiEnteFormatore.FirstOrDefault(ef => ef.CodiceFiscale == dto.CodFiscaleEnteFormatore);

            if (enteFormatore == null)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Ente formatore non trovato"
                }, HttpStatusCode.BadRequest);
            }

            string idUser = string.Empty;
            
            if (!CodiceFiscaleUtils.ControlloFormaleOk(dto.CodFiscaleUser))
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "1",
                    Message = "Il campo codice fiscale utente è obbligatorio"
                });
            }
            else
            {
                var utente = db.Users.FirstOrDefault(u => u.CodiceFiscale.Equals(dto.CodFiscaleUser));
                if (utente != null)
                {
                    idUser = utente.Id;
                }
                else
                {
                    logger.LogInformation("utente non trovato con CF " + LogHelper.Maschera(dto.CodFiscaleUser));
                }
            }

            // Tutte le scritture in un'unica transazione: se una qualsiasi fallisce non resta un evento
            // parziale (es. responsabile RESP_COORD disattivato senza il nuovo inserito).
            // Uscendo dal blocco senza CommitAsync la transazione viene annullata.
            await using var transaction = await db.Database.BeginTransactionAsync();

            // Allegati da restituire alla console: gli Id vengono letti dopo il SaveChanges finale
            var allegatiDaRicevere = new List<(Allegati Allegato, string Tipo, string? CodiceFiscale)>();
            ProgrammiFormativi programmaFormativo;

            void AggiungiDocente(ProgrammiFormativi pf, Edizioni ed, DocenteDto docente, string codiceRuolo, Allegati cv)
            {
                var programmaFormativoDocente = new ProgrammiFormativiDocenti()
                {
                    ProgrammaFormativo = pf,
                    Nome = docente.Nome,
                    Cognome = docente.Cognome,
                    CodiceFiscale = docente.CodiceFiscale,
                    TitoloStudio = docente.TitoloStudio,
                    CodiceRuolo = codiceRuolo,
                    DtInsertimento = DateTime.Now,
                    UtenteUltimoAggiornamento = idUser,
                    AllegatoCV = cv,
                    Attivo = true
                };
                db.ProgrammiFormativiDocenti.Add(programmaFormativoDocente);
                db.EdizioniDocenti.Add(new EdizioniDocenti()
                {
                    Edizione = ed,
                    ProgrammaFormativoDocente = programmaFormativoDocente,
                    DtInsertimento = DateTime.Now,
                    UtenteUltimoAggiornamento = idUser,
                    Attivo = true
                });
            }

            Allegati NuovoCvDocente() => new Allegati()
            {
                NomeFile = "",
                Formato = "PDF",
                CodiceTipoAllegato = "CVD",
                FlagDaRicevere = true,
                DtInsertimento = DateTime.Now,
                Attivo = true
            };

            Allegati NuovoCvResponsabile() => new Allegati()
            {
                NomeFile = "",
                Formato = "PDF",
                CodiceTipoAllegato = "CVRS",
                FlagDaRicevere = true,
                DtInsertimento = DateTime.Now,
                UtenteUltimoAggiornamento = idUser,
                Attivo = true
            };

            if (idEventoFormativo == "0")
            {
                logger.LogInformation("Inserimento nuovo evento formativo");

                programmaFormativo = new ProgrammiFormativi()
                {
                    Titolo = dto.Titolo,
                    IdNormaRiferimento = dto.IdNorma ?? 0,
                    TipoProduzione = dto.TipoProduzione,
                    CodiceRuoloDestinazione = dto.CodiceRuolo,
                    CodiceMetodologiaDidatica = dto.CodiceMetodologiaDidatica,
                    FlgRiduzioneOrario20 = dto.FlgRiduzioneOrario20,
                    FlgRiduzioneOrario30 = dto.FlgRiduzioneOrario30,
                    CodiceTipoVerificaFinale = dto.CodiceTipoVerificaFinale,
                    CodiceTipoCorso = codTipoCorso,
                    DataPresentazione = DateTime.Now,
                    IdStato = 2,
                    Attivo = false,
                    IdEnteFormatore = enteFormatore.IdEnteFormatore,
                    DtInsertimento = DateTime.Now,
                    UtenteUltimoAggiornamento = idUser,
                    IdUserUtimoAggiornamentoStato = idUser,
                    FlagGestioneEsterna = true
                };
                db.ProgrammiFormativi.Add(programmaFormativo);

                if (dto.CodiciSpece != null)
                {
                    foreach (var specie in dto.CodiciSpece)
                    {
                        db.ProgrammiFormativiGruppiAnimali.Add(new ProgrammiFormativiGruppiAnimali()
                        {
                            ProgrammaFormativo = programmaFormativo,
                            CodiceGruppoAnimale = specie,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser
                        });
                    }
                }

                var allegatoLocandina = new Allegati()
                {
                    NomeFile = "",
                    Formato = "PDF",
                    CodiceTipoAllegato = "LOCANDINA",
                    FlagDaRicevere = true,
                    DtInsertimento = DateTime.Now
                };
                var idEdizioneOriginario = 0;
                if (dto.IdEventoFormativoOriginario != null && dto.IdEventoFormativoOriginario != 0)
                {
                    idEdizioneOriginario = db.ProgrammiFormativi.Include(pf => pf.Edizioni).FirstOrDefault(pf => pf.IdProgrammaFormativo == dto.IdEventoFormativoOriginario).Edizioni.First().IdEdizione;
                }

                var edizione = new Edizioni()
                {
                    ProgrammaFormativo = programmaFormativo,
                    Titolo = dto.Titolo,
                    DataInizio = dto.DataInizio,
                    DataFine = dto.DataFine,
                    NumeroMassimoPartedipanti = dto.NumeroMassimoPartecipanti,
                    EmailSegretaria = dto.EmailSegretaria,
                    NumeroTelefonoSegreteria = dto.NumeroTelefonoSegreteria,
                    DtInsertimento = DateTime.Now,
                    UtenteUltimoAggiornamento = idUser,
                    IdStato = 2,
                    Attivo = false,
                    CodiceFlagClonazione = dto.FlgClonato,
                    IdEdizioneOriginario = idEdizioneOriginario,
                    AllegatoEdizione = allegatoLocandina
                };

                if (dto.CodiceMetodologiaDidatica.Equals("FAD"))
                {
                    edizione.EndpointFad = dto.EndpointFad;
                }
                else
                {
                    edizione.SedeSvolgimento = dto.SedeSvolgimento;
                    edizione.IndirizzoSvolgimento = new Indirizzi()
                    {
                        Cap = dto.Cap,
                        Civico = dto.Civico,
                        CodiceProvincia = dto.CodiceProvincia,
                        Comune = dto.Comune,
                        Indirizzo = dto.Indirizzo,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = idUser
                    };
                }

                db.Edizioni.Add(edizione);
                allegatiDaRicevere.Add((allegatoLocandina, "LOCANDINA", null));

                if (dto.CodiceRegione != null)
                {
                    foreach (var regione in dto.CodiceRegione.Split(';'))
                    {
                        var areePertinenze = new ProgrammiFormativiAreePertinenze()
                        {
                            ProgrammaFormativo = programmaFormativo,
                            CodRegione2 = regione,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser
                        };
                        db.ProgrammiFormativiAreePertinenze.Add(areePertinenze);
                        db.EdizioneAreePertinenze.Add(new EdizioneAreePertinenze()
                        {
                            Edizione = edizione,
                            ProgrammaFormativoAreaPertinenza = areePertinenze,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser
                        });
                    }
                }

                if (dto.Docenti != null)
                {
                    foreach (var docente in dto.Docenti)
                    {
                        var cvDocente = NuovoCvDocente();
                        AggiungiDocente(programmaFormativo, edizione, docente, "DOCENTE", cvDocente);
                        allegatiDaRicevere.Add((cvDocente, "CVD", docente.CodiceFiscale));
                    }
                }

                if (dto.ResponsabileScientifico != null)
                {
                    var cvResponsabileScientifico = NuovoCvResponsabile();
                    AggiungiDocente(programmaFormativo, edizione, dto.ResponsabileScientifico, "RESP_COORD", cvResponsabileScientifico);
                    allegatiDaRicevere.Add((cvResponsabileScientifico, "CVRS", dto.ResponsabileScientifico.CodiceFiscale));
                }
            }
            else
            {
                logger.LogInformation("Aggiornamento nuovo evento formativo {x}",idEventoFormativo);
                var idProgrammaFormativoDaAggiornare = int.Parse(idEventoFormativo);
                programmaFormativo = db.ProgrammiFormativi
                    .Include(pf => pf.ProgrammaFormativoGruppoAnimale)
                    .Include(pf => pf.ProgrammaFormativoDocente)
                    .ThenInclude(pfd => pfd.AllegatoCV)
                    .Include(pf => pf.ProgrammaFormativoAreaPertinenza)
                    .Include(pf => pf.Edizioni)
                    .First(pf => pf.IdProgrammaFormativo == idProgrammaFormativoDaAggiornare);

                // Entità già tracciate: le modifiche vengono rilevate al SaveChanges finale (niente Update espliciti)
                programmaFormativo.Titolo = dto.Titolo;
                programmaFormativo.IdNormaRiferimento = dto.IdNorma ?? 0;
                programmaFormativo.TipoProduzione = dto.TipoProduzione;
                programmaFormativo.CodiceRuoloDestinazione = dto.CodiceRuolo;
                programmaFormativo.CodiceMetodologiaDidatica = dto.CodiceMetodologiaDidatica;
                programmaFormativo.FlgRiduzioneOrario20 = dto.FlgRiduzioneOrario20;
                programmaFormativo.FlgRiduzioneOrario30 = dto.FlgRiduzioneOrario30;
                programmaFormativo.CodiceTipoVerificaFinale = dto.CodiceTipoVerificaFinale;
                programmaFormativo.CodiceTipoCorso = codTipoCorso;
                programmaFormativo.DataPresentazione = DateTime.Now;
                programmaFormativo.UtenteUltimoAggiornamento = idUser;
                programmaFormativo.IdUserUtimoAggiornamentoStato = idUser;
                programmaFormativo.IdEnteFormatore = enteFormatore.IdEnteFormatore;

                var edizione = programmaFormativo.Edizioni.First();
                edizione.Titolo = dto.Titolo;
                edizione.DataInizio = dto.DataInizio;
                edizione.DataFine = dto.DataFine;
                edizione.NumeroMassimoPartedipanti = dto.NumeroMassimoPartecipanti;

                if (dto.CodiceMetodologiaDidatica == "FAD")
                {
                    edizione.EndpointFad = dto.EndpointFad;
                }
                else
                {
                    edizione.SedeSvolgimento = dto.SedeSvolgimento;
                    edizione.IndirizzoSvolgimento = new Indirizzi()
                    {
                        Cap = dto.Cap,
                        Civico = dto.Civico,
                        CodiceProvincia = dto.CodiceProvincia,
                        Comune = dto.Comune,
                        Indirizzo = dto.Indirizzo,
                        DtInsertimento = DateTime.Now,
                        UtenteUltimoAggiornamento = idUser
                    };
                }

                edizione.EmailSegretaria = dto.EmailSegretaria;
                edizione.NumeroTelefonoSegreteria = dto.NumeroTelefonoSegreteria;
                edizione.DtInsertimento = DateTime.Now;
                edizione.UtenteUltimoAggiornamento = idUser;

                var allegatoLocandina = new Allegati()
                {
                    NomeFile = "",
                    Formato = "PDF",
                    CodiceTipoAllegato = "LOCANDINA",
                    FlagDaRicevere = true,
                    DtInsertimento = DateTime.Now
                };
                edizione.AllegatoEdizione = allegatoLocandina;
                if (dto.IdEventoFormativoOriginario != null  && dto.IdEventoFormativoOriginario != 0)
                {
                    edizione.IdEdizioneOriginario = db.ProgrammiFormativi.Include(pf => pf.Edizioni).FirstOrDefault(pf => pf.IdProgrammaFormativo == dto.IdEventoFormativoOriginario).Edizioni.First().IdEdizione;
                    edizione.CodiceFlagClonazione = dto.FlgClonato;
                }
                allegatiDaRicevere.Add((allegatoLocandina, "LOCANDINA", null));

                if (dto.CodiciSpece != null)
                {
                    foreach (var gruppoAnimale in programmaFormativo.ProgrammaFormativoGruppoAnimale.ToList())
                    {
                        gruppoAnimale.DtUltimoAggiornamento = DateTime.Now;
                        gruppoAnimale.Attivo = false;
                        gruppoAnimale.UtenteUltimoAggiornamento = idUser;
                    }

                    foreach (var specie in dto.CodiciSpece)
                    {
                        db.ProgrammiFormativiGruppiAnimali.Add(new ProgrammiFormativiGruppiAnimali()
                        {
                            ProgrammaFormativo = programmaFormativo,
                            CodiceGruppoAnimale = specie,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser,
                            Attivo = true
                        });
                    }
                }

                if (dto.CodiceRegione != null)
                {
                    var areeEsistenti = programmaFormativo.ProgrammaFormativoAreaPertinenza.ToList();
                    foreach (var areaPertinenza in areeEsistenti)
                    {
                        areaPertinenza.DtUltimoAggiornamento = DateTime.Now;
                        areaPertinenza.Attivo = false;
                        areaPertinenza.UtenteUltimoAggiornamento = idUser;
                    }

                    // Una sola query per i collegamenti edizione-area da disattivare
                    var idAreeEsistenti = areeEsistenti.Select(a => a.IdProgrammaFormativoAreaPertinenza).ToList();
                    var edizioniAreePertinenza = db.EdizioneAreePertinenze.Where(eap =>
                        idAreeEsistenti.Contains(eap.IdProgrammaFormativoAreaPertinenza) && eap.Attivo &&
                        eap.IdEdizione == edizione.IdEdizione).ToList();
                    foreach (var edizioneAreePertinenza in edizioniAreePertinenza)
                    {
                        edizioneAreePertinenza.DtUltimoAggiornamento = DateTime.Now;
                        edizioneAreePertinenza.Attivo = false;
                        edizioneAreePertinenza.UtenteUltimoAggiornamento = idUser;
                    }

                    foreach (var regione in dto.CodiceRegione.Split(';'))
                    {
                        var areePertinenze = new ProgrammiFormativiAreePertinenze()
                        {
                            ProgrammaFormativo = programmaFormativo,
                            CodRegione2 = regione,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser,
                            Attivo = true
                        };
                        db.ProgrammiFormativiAreePertinenze.Add(areePertinenze);
                        db.EdizioneAreePertinenze.Add(new EdizioneAreePertinenze()
                        {
                            Edizione = edizione,
                            ProgrammaFormativoAreaPertinenza = areePertinenze,
                            DtInsertimento = DateTime.Now,
                            UtenteUltimoAggiornamento = idUser,
                            Attivo = true
                        });
                    }
                }

                // Aggiornamento differenziale di docenti e responsabile: un docente invariato (stesso CF, nome,
                // cognome, titolo) con CV già ricevuto resta com'è e il suo CV NON viene richiesto di nuovo.
                // Chi è cambiato o ha il CV ancora da ricevere viene disattivato e ricreato con un nuovo CV da ricevere.
                var edizioniDocentiAttivi = db.EdizioniDocenti
                    .Where(ed => ed.IdEdizione == edizione.IdEdizione && ed.Attivo)
                    .ToList();

                static bool Uguale(string? a, string? b) =>
                    string.Equals(a?.Trim(), b?.Trim(), StringComparison.OrdinalIgnoreCase);

                void AllineaDocenti(string codiceRuoloEsistenti, string codiceRuoloNuovi, IEnumerable<DocenteDto> richiesti,
                    Func<Allegati> nuovoCv, string tipoAllegato)
                {
                    var esistenti = programmaFormativo.ProgrammaFormativoDocente
                        .Where(pfd => pfd.Attivo && pfd.CodiceRuolo?.ToUpper() == codiceRuoloEsistenti)
                        .ToList();
                    var daMantenere = new HashSet<ProgrammiFormativiDocenti>();
                    var daCreare = new List<DocenteDto>();

                    foreach (var richiesto in richiesti)
                    {
                        var invariato = esistenti.FirstOrDefault(e => !daMantenere.Contains(e)
                            && Uguale(e.CodiceFiscale, richiesto.CodiceFiscale)
                            && Uguale(e.Nome, richiesto.Nome)
                            && Uguale(e.Cognome, richiesto.Cognome)
                            && Uguale(e.TitoloStudio, richiesto.TitoloStudio)
                            && e.AllegatoCV is { Attivo: true, FlagDaRicevere: false });
                        if (invariato != null)
                        {
                            daMantenere.Add(invariato);
                        }
                        else
                        {
                            daCreare.Add(richiesto);
                        }
                    }

                    foreach (var docenteEsistente in esistenti.Where(e => !daMantenere.Contains(e)))
                    {
                        docenteEsistente.DtUltimoAggiornamento = DateTime.Now;
                        docenteEsistente.Attivo = false;
                        docenteEsistente.UtenteUltimoAggiornamento = idUser;
                        foreach (var docenteEdizione in edizioniDocentiAttivi.Where(ed => ed.IdProgrammaFormativoDocente == docenteEsistente.IdProgrammaFormativoDocente))
                        {
                            docenteEdizione.DtUltimoAggiornamento = DateTime.Now;
                            docenteEdizione.Attivo = false;
                            docenteEdizione.UtenteUltimoAggiornamento = idUser;
                        }
                    }

                    foreach (var docenteMantenuto in daMantenere)
                    {
                        // Garantisce il collegamento all'edizione anche per i docenti mantenuti
                        if (!edizioniDocentiAttivi.Any(ed => ed.IdProgrammaFormativoDocente == docenteMantenuto.IdProgrammaFormativoDocente))
                        {
                            db.EdizioniDocenti.Add(new EdizioniDocenti()
                            {
                                Edizione = edizione,
                                ProgrammaFormativoDocente = docenteMantenuto,
                                DtInsertimento = DateTime.Now,
                                UtenteUltimoAggiornamento = idUser,
                                Attivo = true
                            });
                        }
                    }

                    foreach (var nuovo in daCreare)
                    {
                        var cv = nuovoCv();
                        AggiungiDocente(programmaFormativo, edizione, nuovo, codiceRuoloNuovi, cv);
                        allegatiDaRicevere.Add((cv, tipoAllegato, nuovo.CodiceFiscale));
                    }

                    logger.LogInformation("AddEventoFormativo PF {IdPf} ruolo {Ruolo}: {Mantenuti} invariati, {Nuovi} nuovi/aggiornati, {Disattivati} disattivati",
                        programmaFormativo.IdProgrammaFormativo, codiceRuoloEsistenti, daMantenere.Count, daCreare.Count, esistenti.Count - daMantenere.Count);
                }

                if (dto.Docenti != null)
                {
                    AllineaDocenti("DOCENTE", "Docente", dto.Docenti, NuovoCvDocente, "CVD");
                }

                if (dto.ResponsabileScientifico != null)
                {
                    AllineaDocenti("RESP_COORD", "RESP_COORD", new[] { dto.ResponsabileScientifico }, NuovoCvResponsabile, "CVRS");
                }
            }

            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            var allegati = allegatiDaRicevere.Select(a => new AllegatoResponseDto
            {
                IdAllegato = a.Allegato.IdAllegati,
                TipoAllegatto = a.Tipo,
                CodiceFiscale = a.CodiceFiscale
            }).ToList();

            return SendResponse(new EventoFormativoResponseDto() 
            {
                IdEventoFormativo = programmaFormativo.IdProgrammaFormativo,
                Allegati = allegati,
                ReturnCode = "0",
                Message = "evento formativo inserito/aggiornato con successo"
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }

    [HttpPost("/Api/AddAllegato")]
    public async Task<ActionResult> AddAllegato([FromForm] FileDto dto)
    {
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            return authError;
        }
        // Percorso del file scritto su disco e non ancora confermato dal commit: in caso di errore va rimosso
        string? fileDaRimuovere = null;
        try
        {
            if (dto?.File == null || dto.File.Length <= 0)
            {
                return SendResponse("Nessun file presente", HttpStatusCode.BadRequest);
            }

            var allegato = db.Allegati.FirstOrDefault(a => a.Attivo && a.IdAllegati == dto.IdAllegato);

            if (allegato == null)
            {
                return SendResponse("Allegato non trovato", HttpStatusCode.BadRequest);
            }

            var path = Path.Combine(GeneralUtils.PATHFOLDERALLEGATI, $"{Guid.NewGuid()}");
            // Solo il nome del file: il nome arriva dal client e non deve poter indicare altre cartelle
            path = Path.Combine(path, Path.GetFileName(dto.File.FileName));
            if (!Directory.Exists(Path.GetDirectoryName(path)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));
            }
            fileDaRimuovere = path;
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            // Aggiornamento allegato e attivazione del PF devono andare insieme: senza transazione un errore
            // a metà lasciava l'allegato ricevuto ma il PF non attivato (o validato a metà).
            await using var transaction = await db.Database.BeginTransactionAsync();

            allegato.FlagDaRicevere = false;
            allegato.NomeFile = dto.File.FileName;
            allegato.Endpoint = path.Replace("\\", "/");
            db.Allegati.Update(allegato);
            await db.SaveChangesAsync();

            var programmaFormativo = db.ProgrammiFormativi
                .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(x => x.Attivo))
                .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(x => x.Attivo))
                .Include(pf => pf.Edizioni)
                .ThenInclude(e => e.AllegatoEdizione)
                .Include(pf => pf.Edizioni)
                .ThenInclude(e => e.EdizioniDocenti)
                .Include(pf => pf.ProgrammaFormativoDocente.Where(x => x.Attivo))
                .ThenInclude(pfd => pfd.AllegatoCV)
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == dto.IdProgrammaFormativo);

            if (programmaFormativo == null)
            {
                logger.LogWarning("AddAllegato: programma formativo {IdPf} non trovato, allegato {IdAllegato} salvato senza attivazione",
                    dto.IdProgrammaFormativo, dto.IdAllegato);
                await transaction.CommitAsync();
                fileDaRimuovere = null;
                return SendResponse("OK");
            }

            bool checkContaAllegatiDaRicevere = false;
            checkContaAllegatiDaRicevere = !(programmaFormativo.ProgrammaFormativoDocente.Where(x => x.Attivo).Any(pfd =>
                pfd.AllegatoCV?.FlagDaRicevere ?? false) ||
                programmaFormativo.Edizioni.Where(x => x.Attivo).Any(e => e.AllegatoEdizione?.FlagDaRicevere ?? false));
            logger.LogInformation("checkContaAllegatiDaRicevere:{Par01}",checkContaAllegatiDaRicevere);
            logger.LogInformation("programmaFormativo.IdProgrammaFormativo:{Par01}",programmaFormativo.IdProgrammaFormativo);
            if (programmaFormativo != null && checkContaAllegatiDaRicevere)
            {
                logger.LogInformation("attivo e metto in stato 2 PF ed evento per ID PF:"+programmaFormativo.IdProgrammaFormativo);
                programmaFormativo.Attivo = true;
                programmaFormativo.IdStato = 2;
                programmaFormativo.Edizioni.First().Attivo = true;
                programmaFormativo.Edizioni.First().IdStato = 2;
                db.ProgrammiFormativi.Update(programmaFormativo);
                await db.SaveChangesAsync();
                var edizione = programmaFormativo.Edizioni.First();
                var edizioneOriginario = db.Edizioni.FirstOrDefault(e => e.IdEdizione == edizione.IdEdizioneOriginario);
                if (edizione.CodiceFlagClonazione == 1 && edizioneOriginario != null && GeneralUtils.STATI_VALIDATI.Contains(edizioneOriginario.IdStato))
                {
                    logger.LogInformation("parte cinema di verifica autovalidazione");
                    int daAutovalidare = verificaValidaAutomaticamentePfEvento(programmaFormativo, edizione);
                    if (daAutovalidare == 0)
                    {
                        edizione.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                        edizione.NoteStato = "Validazione automatica";
                        edizione.IdStato = GeneralUtils.VALIDATO;
                        edizione.DtUltimoAggiornamento = DateTime.Now;
                        db.Edizioni.Update(edizione);
                        await db.SaveChangesAsync();
                        programmaFormativo.IdStato = GeneralUtils.VALIDATO;
                        programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                        programmaFormativo.IdUserUtimoAggiornamentoStato = GeneralUtils.SYSTEM_ADMIN;
                        programmaFormativo.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                        programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                        programmaFormativo.NoteStato = "Validazione automatica";
                        db.ProgrammiFormativi.Update(programmaFormativo);
                        await db.SaveChangesAsync();
                    }
                    else
                    {
                        edizione.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                        edizione.DtUltimoAggiornamento = DateTime.Now;
                        db.Edizioni.Update(edizione);
                        await db.SaveChangesAsync();
                        programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                        programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                        programmaFormativo.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                        db.ProgrammiFormativi.Update(programmaFormativo);
                        await db.SaveChangesAsync();
                    }
                }
            }
            await transaction.CommitAsync();
            fileDaRimuovere = null;
            return SendResponse("OK");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", "ApiController", "AddAllegato", ex.Message);
            if (fileDaRimuovere != null)
            {
                try
                {
                    if (System.IO.File.Exists(fileDaRimuovere))
                    {
                        System.IO.File.Delete(fileDaRimuovere);
                    }
                    var cartella = Path.GetDirectoryName(fileDaRimuovere);
                    if (cartella != null && Directory.Exists(cartella) && !Directory.EnumerateFileSystemEntries(cartella).Any())
                    {
                        Directory.Delete(cartella);
                    }
                }
                catch (Exception exFile)
                {
                    logger.LogWarning(exFile, "AddAllegato: impossibile rimuovere il file orfano {Path}", fileDaRimuovere);
                }
            }
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }

    [HttpGet("/Api/GetStatoEventoFormativo/{idEventoFormativo:int}")]
    public async Task<ActionResult> GetStatoEventoFormativo(int idEventoFormativo)
    {
        var authHeader = HttpContext.Request.Headers.Authorization;

        if (string.IsNullOrEmpty(authHeader))
        {
            return Unauthorized(new GeneralResponseMessage()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            });
        }

        var authHeaderSplit = authHeader.ToString().Split(' ');

        if (authHeaderSplit.Length != 2)
        {
            return Unauthorized(new GeneralResponseMessage()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            });
        }

        var token = authHeaderSplit[1];

        var isValid = IsJwtValid(token);

        if (!isValid)
        {
            return Unauthorized(new GeneralResponseMessage()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            });
        }

        try
        {
            if (idEventoFormativo == 0)
            {
                return SendResponse(new GeneralResponseMessage()
                {
                    ReturnCode = "400",
                    Message = "Id evento formativo non valorizzato"
                }, HttpStatusCode.BadRequest);
            }

            var programmaFormativo =await db.ProgrammiFormativi
                .Include(pf => pf.Edizioni)
                .FirstOrDefaultAsync(pf => pf.IdProgrammaFormativo == idEventoFormativo && pf.Attivo);

            if (programmaFormativo == null)
            {
                return SendResponse(new GeneralResponseMessage()
                {
                    ReturnCode = "400",
                    Message = "Id evento formativo non valorizzato"
                }, HttpStatusCode.BadRequest);
            }

            var utenteAggiornamentoStato = db.Users.FirstOrDefault(u => u.Id == programmaFormativo.IdUserUtimoAggiornamentoStato);

            if (utenteAggiornamentoStato == null)
            {
                utenteAggiornamentoStato = new ApplicationUser()
                {
                    Nome = "Batch",
                    Cognome = "User PINFOA"
                };
            }

            var stato = new StatoDto()
            {
                IdStato = programmaFormativo.IdStato,
                DescrizioneStato = db.DzClassification.FirstOrDefault(s => s.Codice == "CODSTPRFOR" && s.Val0 == programmaFormativo.IdStato)?.Val2,
                DataUltimoAggiornamentoStato = programmaFormativo.DataUltimoAggiornamentoStato,
                NoteCambioStato = programmaFormativo.NoteStato,
                UtenteUltimoAggiornamentoStato = utenteAggiornamentoStato?.Nome + " " + utenteAggiornamentoStato?.Cognome,
                ReturnCode = "0",
                Message = "OK"
            };

            return SendResponse(stato);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(new GeneralResponseMessage()
            {
                ReturnCode = "500",
                Message = GeneralUtils.MESSAGGIO_ERRORE_INTERNO
            }, HttpStatusCode.InternalServerError);
        }
    }

    /// <summary>Numero massimo di eventi richiedibili in una singola chiamata a GetStatiEventiFormativi.</summary>
    private const int MAX_ID_STATI_EVENTI = 500;

    /// <summary>
    /// Restituisce in un'unica chiamata lo stato di più eventi formativi (stessa semantica di GetStatoEventoFormativo).
    /// Gli id non trovati o non attivi non compaiono nella lista.
    /// </summary>
    [HttpPost("/Api/GetStatiEventiFormativi")]
    [AllowAnonymous]
    public async Task<ActionResult> GetStatiEventiFormativi([FromBody] List<int>? idEventiFormativi)
    {
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            return authError;
        }

        try
        {
            var ids = (idEventiFormativi ?? new List<int>()).Where(id => id > 0).Distinct().ToList();
            if (ids.Count == 0)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Nessun id evento formativo valorizzato"
                }, HttpStatusCode.BadRequest);
            }

            if (ids.Count > MAX_ID_STATI_EVENTI)
            {
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = $"Richiesti {ids.Count} eventi: massimo {MAX_ID_STATI_EVENTI} per chiamata"
                }, HttpStatusCode.BadRequest);
            }

            // Una query per tabella, niente N+1
            var programmiFormativi = await db.ProgrammiFormativi.AsNoTracking()
                .Where(pf => ids.Contains(pf.IdProgrammaFormativo) && pf.Attivo)
                .Select(pf => new
                {
                    pf.IdProgrammaFormativo,
                    pf.IdStato,
                    pf.DataUltimoAggiornamentoStato,
                    pf.NoteStato,
                    pf.IdUserUtimoAggiornamentoStato
                })
                .ToListAsync();

            var idUtenti = programmiFormativi
                .Select(pf => pf.IdUserUtimoAggiornamentoStato)
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .ToList();

            var utenti = await db.Users.AsNoTracking()
                .Where(u => idUtenti.Contains(u.Id))
                .Select(u => new { u.Id, u.Nome, u.Cognome })
                .ToDictionaryAsync(u => u.Id, u => u.Nome + " " + u.Cognome);

            var descrizioniStato = (await db.DzClassification.AsNoTracking()
                    .Where(s => s.Codice == "CODSTPRFOR" && s.Val0 != null)
                    .Select(s => new { s.Val0, s.Val2 })
                    .ToListAsync())
                .GroupBy(s => s.Val0!.Value)
                .ToDictionary(g => g.Key, g => g.First().Val2);

            var risposta = new StatiEventiFormativiResponseDto
            {
                ReturnCode = "0",
                Message = "OK",
                Stati = programmiFormativi.Select(pf => new StatoEventoFormativoDto
                {
                    IdEventoFormativo = pf.IdProgrammaFormativo,
                    IdStato = pf.IdStato,
                    DescrizioneStato = descrizioniStato.GetValueOrDefault(pf.IdStato),
                    DataUltimoAggiornamentoStato = pf.DataUltimoAggiornamentoStato,
                    NoteCambioStato = pf.NoteStato,
                    UtenteUltimoAggiornamentoStato = pf.IdUserUtimoAggiornamentoStato != null
                                                     && utenti.TryGetValue(pf.IdUserUtimoAggiornamentoStato, out var nome)
                        ? nome
                        : "Batch User PINFOA"
                }).ToList()
            };

            logger.LogInformation("GetStatiEventiFormativi: richiesti {Richiesti}, restituiti {Restituiti}", ids.Count, risposta.Stati.Count);
            return SendResponse(risposta);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(new GeneralResponseMessage()
            {
                ReturnCode = "500",
                Message = GeneralUtils.MESSAGGIO_ERRORE_INTERNO
            }, HttpStatusCode.InternalServerError);
        }
    }

    // metodo che modifica crea un nuovo evento formativo e lo salva nel db
    //Edit discente (soggetto formato)
    // in input idProgrammaformativo, oggetto soggetto formato
    // aggiungere in console pinfoa l'id soggetto formato pinfoa
    // in output ritorno 

    [HttpPost("/Api/AddSoggettoFormato/{idSoggettoFormato:int}/{azione:int}")]
    public async Task<ActionResult> AddSoggettoFormato([FromBody] SoggettoFormatoDto dto, int idSoggettoFormato, int azione)
    {
        var authHeader = HttpContext.Request.Headers.Authorization;

        if (string.IsNullOrEmpty(authHeader))
        {
            logger.LogError("authHeader non valorizzato");
            return SendResponse(new SoggettoFormatoResponseDto()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            }, HttpStatusCode.BadRequest);
        }

        var authHeaderSplit = authHeader.ToString().Split(' ');

        if (authHeaderSplit.Length != 2)
        {
            logger.LogError("authHeader non valorizzato correttamente in 2 valori");
            return SendResponse(new SoggettoFormatoResponseDto()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            }, HttpStatusCode.BadRequest);
        }

        var token = authHeaderSplit[1];

        var isValid = IsJwtValid(token);

        if (!isValid)
        {
            logger.LogError("IsJwtValid = false");
            return SendResponse(new SoggettoFormatoResponseDto()
            {
                ReturnCode = "401",
                Message = "Unauthorized"
            }, HttpStatusCode.BadRequest);
        }

        try
        {
            logger.LogInformation("aggiungo soggetto su id evento formativo:"+dto.IdProgrammaFormativo);
            var edizione = db.Edizioni.Where(E => E.IdProgrammaFormativo == dto.IdProgrammaFormativo && E.Attivo)
                .FirstOrDefault();
            if (edizione == null)
            {
                logger.LogError("edizione non trovata");
                return SendResponse(new SoggettoFormatoResponseDto()
                {
                    ReturnCode = "400",
                    Message = "Edizione non trovata"
                }, HttpStatusCode.BadRequest);
            }

            // La scadenza dipende dalla tipologia di destinatari del programma formativo (RUODESTFOR.VLR0)
            var codRuoloDestinatario = await db.ProgrammiFormativi.AsNoTracking()
                .Where(pf => pf.IdProgrammaFormativo == edizione.IdProgrammaFormativo)
                .Select(pf => pf.CodiceRuoloDestinazione)
                .FirstOrDefaultAsync();
            var anniValidita = ScadenzaFormazioneUtils.AnniValidita(db, codRuoloDestinatario);
            var dataScadenzaFormazione = ScadenzaFormazioneUtils.CalcolaDataScadenza(dto.DataSuperamentoCorso, anniValidita);
            if (dto.DataScadenzaFormazione.HasValue && dto.DataScadenzaFormazione.Value != dataScadenzaFormazione)
            {
                logger.LogInformation("DataScadenzaFormazione ricevuta ({Ricevuta}) sostituita con quella calcolata ({Calcolata}), ruolo={CodRuolo}, anni={Anni}",
                    dto.DataScadenzaFormazione, dataScadenzaFormazione, codRuoloDestinatario, anniValidita);
            }

            if (idSoggettoFormato == 0)
            {
                logger.LogInformation("soggetto nuovo da censire");
                var soggettoFormato = new SoggettiFormati()
                {
                    CodiceFiscale = dto.CodiceFiscale,
                    Nome = dto.Nome,
                    Cognome = dto.Cognome,
                    DataSuperamentoCorso = dto.DataSuperamentoCorso,
                    DataScadenzaFormazione = dataScadenzaFormazione,
                    IdEdizione = edizione.IdEdizione
                };
                db.SoggettiFormati.Add(soggettoFormato);
                await db.SaveChangesAsync();
                logger.LogInformation("soggetto nuovo aggiunto");
                
                return SendResponse(new SoggettoFormatoResponseDto()
                {
                    ReturnCode = "0",
                    Message = "soggetto aggiunto correttamente",
                    IdSoggettoFormato = soggettoFormato.IdSoggettoFormato
                });
            }
            else 
            {
                logger.LogInformation("soggetto da modificare con ID :" + idSoggettoFormato);
                var soggettoFormato = await db.SoggettiFormati.FirstOrDefaultAsync(sf => sf.IdSoggettoFormato == idSoggettoFormato);
                if (soggettoFormato == null)
                {
                    logger.LogError("soggettoFormato non trovato");
                    return SendResponse(new SoggettoFormatoResponseDto()
                    {
                        ReturnCode = "400",
                        Message = "Soggetto formato non trovato"
                    }, HttpStatusCode.BadRequest);
                }

                if (azione == 1)
                {
                    logger.LogInformation("azione da eliminare");
                    soggettoFormato.Attivo = false;
                    db.SoggettiFormati.Update(soggettoFormato);
                    await db.SaveChangesAsync();
                    logger.LogInformation("eliiminazione OK");
                    return SendResponse(new SoggettoFormatoResponseDto()
                    {
                        ReturnCode = "0",
                        Message = "Eliminazione effettuata corretamente",
                        IdSoggettoFormato = soggettoFormato.IdSoggettoFormato
                    });
                }
                else
                {
                    logger.LogInformation("azione da modificare");
                    soggettoFormato.CodiceFiscale = dto.CodiceFiscale;
                    soggettoFormato.Nome = dto.Nome;
                    soggettoFormato.Cognome = dto.Cognome;
                    soggettoFormato.DataSuperamentoCorso = dto.DataSuperamentoCorso;
                    soggettoFormato.DataScadenzaFormazione = dataScadenzaFormazione;
                    soggettoFormato.IdEdizione = edizione.IdEdizione;
                    db.SoggettiFormati.Update(soggettoFormato);
                    await db.SaveChangesAsync();
                    logger.LogInformation("modifica OK");
                    return SendResponse(new SoggettoFormatoResponseDto()
                    {
                        ReturnCode = "0",
                        Message = "Soggettoformato modificato corretamente",
                        IdSoggettoFormato = soggettoFormato.IdSoggettoFormato
                    });
                }
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Errore in AddSoggettoFormato");
            return SendResponse(new SoggettoFormatoResponseDto()
            {
                ReturnCode = "500",
                Message = GeneralUtils.MESSAGGIO_ERRORE_INTERNO
            });
        }
    }

    [HttpPost("/Api/RatificaEventoFormativo/{idEventoFormativo:int}")]
    [AllowAnonymous]
    public async Task<ActionResult> RatificaEventoFormativo(int idEventoFormativo, [FromBody] RatificaEventoFormativoDto dto)
    {
        logger.LogInformation("RatificaEventoFormativo - start servizio per idEventoFormativo:{IdEventoFormativo}", idEventoFormativo);
        var authError = ValidateAuthorizationHeader(out _);
        if (authError != null)
        {
            logger.LogError("Autenticazione fallita");
            return authError;
        }

        logger.LogInformation("RatificaEventoFormativo - Autorizzazione header valida, procedo con validazione dati in input per idEventoFormativo:{IdEventoFormativo}", idEventoFormativo);
        try
        {
            if (string.IsNullOrEmpty(dto.CodFiscaleEnteFormatore))
            {
                logger.LogError("Codice fiscale ente formatore non valorizzato");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "CodFiscaleEnteFormatore non valorizzato"
                }, HttpStatusCode.BadRequest);
            }

            if (string.IsNullOrEmpty(dto.CodFiscaleUser))
            {
                logger.LogError("Codice fiscale utente non valorizzato");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "CodFiscaleUser non valorizzato"
                }, HttpStatusCode.BadRequest);
            }

            if (!CodiceFiscaleUtils.ControlloFormaleOk(dto.CodFiscaleUser ?? ""))
            {
                logger.LogError("Codice fiscale utente formalmente non corretto:" + LogHelper.Maschera(dto.CodFiscaleUser));
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Il campo codice fiscale utente non è formalmente corretto"
                });
            }
            
            if (!CodiceFiscaleUtils.ControlloFormaleOk(dto.CodFiscaleEnteFormatore ?? "") && !CodiceFiscaleUtils.ControlloFormalePIvaOk(dto.CodFiscaleEnteFormatore ?? ""))
            {
                logger.LogError("Codice fiscale ente formatore formalmente non corretto:" + LogHelper.Maschera(dto.CodFiscaleEnteFormatore));
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Il campo codice fiscale ente formatore non è formalmente corretto"
                });
            }

            var enteFormatore = db.DatiEnteFormatore.FirstOrDefault(ef => ef.CodiceFiscale == dto.CodFiscaleEnteFormatore && ef.Attivo);
            if (enteFormatore == null)
            {
                logger.LogError("Ente formatore non trovato");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Ente formatore non trovato"
                }, HttpStatusCode.BadRequest);
            }

            var programmaFormativo = db.ProgrammiFormativi
                .Include(pf => pf.Edizioni.Where(e => e.Attivo))
                .Include(pf => pf.ProgrammaFormativoDocente.Where(d => d.Attivo))
                .FirstOrDefault(pf => pf.IdProgrammaFormativo == idEventoFormativo && pf.Attivo);

            if (programmaFormativo == null)
            {
                logger.LogError("Evento formativo non trovato");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Evento formativo non trovato"
                }, HttpStatusCode.BadRequest);
            }

            // Check: PF legato all'ente formatore indicato
            if (programmaFormativo.IdEnteFormatore != enteFormatore.IdEnteFormatore)
            {
                logger.LogError("Evento formativo non associato all'ente formatore indicato");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Evento formativo non associato all'ente formatore indicato"
                }, HttpStatusCode.BadRequest);
            }

            // Check: stato del PF deve essere 8 o 9
            if (programmaFormativo.IdStato != 8 && programmaFormativo.IdStato != 9)
            {
                logger.LogError("Stato evento formativo non compatibile con la ratifica. Stato attuale: {IdStato}", programmaFormativo.IdStato);
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Stato evento formativo non compatibile con la ratifica"
                }, HttpStatusCode.BadRequest);
            }

            // Check: Edizione.DataInizio > oggi
            var edizione = programmaFormativo.Edizioni.FirstOrDefault();
            if (edizione == null || edizione.DataInizio <= DateTime.Today)
            {
                logger.LogError("Edizione non trovata oppure già iniziata");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Edizione non trovata oppure già iniziata"
                }, HttpStatusCode.BadRequest);
            }

            // Check programma formativo FLG_GEST_EXT = 1
            if (!programmaFormativo.FlagGestioneEsterna)
            {
                logger.LogError("Evento formativo non gestito esternamente, non è possibile procedere con la ratifica");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "Evento formativo non gestito esternamente, non è possibile procedere con la ratifica"
                }, HttpStatusCode.BadRequest);
            }

            // Check: CodFiscaleUser è responsabile formativo (RESP_COORD)
            var hasRespFormativo = programmaFormativo.ProgrammaFormativoDocente
                .Any(d => d.CodiceRuolo != null
                    && d.CodiceRuolo.ToUpper() == "RESP_COORD"
                    && d.CodiceFiscale != null
                    && d.CodiceFiscale.ToUpper() == dto.CodFiscaleUser!.ToUpper());
            if (!hasRespFormativo)
            {
                logger.LogError("L'utente indicato non risulta responsabile formativo dell'evento");
                return SendResponse(new GeneralResponseMessage
                {
                    ReturnCode = "400",
                    Message = "L'utente indicato non risulta responsabile formativo dell'evento"
                }, HttpStatusCode.BadRequest);
            }
            logger.LogInformation("RatificaEventoFormativo - verifiche superate, procedo con aggiornamento stato evento formativo a IN_RATIFICA per idEventoFormativo:{IdEventoFormativo}", idEventoFormativo);

            var utente = db.Users.FirstOrDefault(u => u.CodiceFiscale == dto.CodFiscaleUser && u.Attivo);
            var userId = utente?.Id ?? DatabaseUtils.COD_USER_SYSTEM;

            programmaFormativo.IdStato = GeneralUtils.IN_RATIFICA;
            programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
            programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
            programmaFormativo.UtenteUltimoAggiornamento = userId;
            programmaFormativo.IdUserUtimoAggiornamentoStato = userId;

            edizione.IdStato = GeneralUtils.IN_RATIFICA;
            edizione.DtUltimoAggiornamento = DateTime.Now;
            edizione.UtenteUltimoAggiornamento = userId;

            db.ProgrammiFormativi.Update(programmaFormativo);
            db.Edizioni.Update(edizione);
            await db.SaveChangesAsync();

            logger.LogInformation("RatificaEventoFormativo - PF {IdPf} portato in stato IN_RATIFICA", idEventoFormativo);
            logger.LogInformation("RatificaEventoFormativo - servizio completato per idEventoFormativo:{IdEventoFormativo}", idEventoFormativo);
            
            return SendResponse(new GeneralResponseMessage
            {
                ReturnCode = "0",
                Message = "Ratifica avviata con successo"
            });
            
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return SendResponse(GeneralUtils.MESSAGGIO_ERRORE_INTERNO, HttpStatusCode.InternalServerError);
        }
    }

    [HttpGet("/Api/ForzaAutoValidazione")]
    public async Task<GeneralResponseMessage> ForzaAutoValidazione([FromHeader(Name = "ApiKey")] string apiKey)
    {
        logger.LogInformation("ForzaAutoValidazione - start servizio");
        var response = new GeneralResponseMessage(){ReturnCode = String.Empty, Message = string.Empty};
        try
        {
            if (!ApiKeyUtils.IsChiaveBatchValida(db, apiKey))
            {
                Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                response.ReturnCode = HttpStatusCode.Unauthorized.ToString();
                response.Message = ApiKeyUtils.MESSAGGIO_NON_AUTORIZZATO;
                return response;
            }

            string bufferMessage = string.Empty;

            List<int?> listaProgrammiFormativiDaVerificare = db.DzClassification
                .Where(dzc => dzc.Codice.Equals("IDPRFORDVL") && dzc.Val0 != null && dzc.Attivo).Select(pf => pf.Val0).ToList();
            
            if(listaProgrammiFormativiDaVerificare.Any())
            {
                var pfDaControllareList = db.ProgrammiFormativi
                    .Include(pf => pf.ProgrammaFormativoGruppoAnimale.Where(x => x.Attivo))
                    .Include(pf => pf.ProgrammaFormativoAreaPertinenza.Where(x => x.Attivo))
                    .Include(pf => pf.Edizioni)
                    .ThenInclude(e => e.AllegatoEdizione)
                    .Include(pf => pf.Edizioni)
                    .ThenInclude(e => e.EdizioniDocenti)
                    .Include(pf => pf.ProgrammaFormativoDocente.Where(x => x.Attivo))
                    .ThenInclude(pfd => pfd.AllegatoCV)
                    .Where(pf =>
                    pf.Attivo && pf.IdStato == GeneralUtils.DA_VALIDARE &&
                    listaProgrammiFormativiDaVerificare.Contains(pf.IdProgrammaFormativo)).ToList();
                
                foreach (var programmaFormativo in pfDaControllareList)
                {
                    try
                    {
                        var edizione = programmaFormativo.Edizioni.Where(e => e.Attivo).FirstOrDefault();
                        if(edizione != null)
                        {
                            int daAutovalidare = verificaValidaAutomaticamentePfEvento(programmaFormativo, edizione);
                            if (daAutovalidare == 0)
                            {
                                edizione.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                                edizione.NoteStato = "Validazione automatica";
                                edizione.IdStato = GeneralUtils.VALIDATO;
                                edizione.DtUltimoAggiornamento = DateTime.Now;
                                db.Edizioni.Update(edizione);
                                await db.SaveChangesAsync();
                                programmaFormativo.IdStato = GeneralUtils.VALIDATO;
                                programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                                programmaFormativo.IdUserUtimoAggiornamentoStato = GeneralUtils.SYSTEM_ADMIN;
                                programmaFormativo.UtenteUltimoAggiornamento = GeneralUtils.SYSTEM_ADMIN;
                                programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                                programmaFormativo.NoteStato = "Validazione automatica";
                                db.ProgrammiFormativi.Update(programmaFormativo);
                                await db.SaveChangesAsync();
                                bufferMessage += "Programma formativo " + programmaFormativo.IdProgrammaFormativo + " autovalidato. \n";
                            }
                            else
                            {
                                edizione.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                                edizione.DtUltimoAggiornamento = DateTime.Now;
                                db.Edizioni.Update(edizione);
                                await db.SaveChangesAsync();
                                programmaFormativo.DtUltimoAggiornamento = DateTime.Now;
                                programmaFormativo.DataUltimoAggiornamentoStato = DateTime.Now;
                                programmaFormativo.NoteStato = "NO Validazione automatica - cod " + daAutovalidare;
                                db.ProgrammiFormativi.Update(programmaFormativo);
                                await db.SaveChangesAsync();
                                bufferMessage += "Programma formativo " + programmaFormativo.IdProgrammaFormativo + " non autovalidato, RC = " + daAutovalidare + " \n";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
                        response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                        response.Message = "Eccezione in check auto validazione: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
                        return response;
                    }
                }
            }
            else
            {
                logger.LogInformation("non ci sono pf da forzare");
                bufferMessage += "non ci sono pf da forzare";
            }
            
            response.ReturnCode = GeneralUtils.ESITO_OK_S;
            response.Message = GeneralUtils.ESITO_OK_MESSAGE + bufferMessage;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
            response.Message = "Eccezione in ForzaAutoValidazione: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
        }
        logger.LogInformation("ForzaAutoValidazione - end servizio ");
        return response;
    }
    
    [HttpGet("Api/Auth/FastId/MyToken/{role}/{typeMethod}")]
    [AllowAnonymous]
    public async Task<ActionResult> MyToken([FromRoute] string role, [FromRoute] string typeMethod)
    {
        logger.LogInformation("MyToken - start servizio");
        var response = new MyTokenResponse();
        try
        {
            logger.LogInformation("recupero info da db per chiamare il servizio token");
            var endpointToken = role.Equals(FastIdHelper.ROLE_CONSULATORI)
                ? await db.DzEndpoint.FirstOrDefaultAsync(e =>
                    e.Attivo && e.Codice.Equals(FastIdHelper.ENDPOINT_TOKEN_CONS))
                : await db.DzEndpoint.FirstOrDefaultAsync(e =>
                    e.Attivo && e.Codice.Equals(FastIdHelper.ENDPOINT_TOKEN_ENTI));
            if(endpointToken == null)
            {
                logger.LogError("Endpoint token non trovato");
                response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                response.Message = "Endpoint token non trovato";
                return SendResponse(response, HttpStatusCode.InternalServerError);
            }
            logger.LogInformation("preparo la chiamata al servizio FastId per recuperare il token");
            TokenRequest requestCall = fastIdClient.PrepareTokenCall(endpointToken, typeMethod);
            logger.LogInformation("request pronta - chiamo il servizio token");
            TokenResponse responseCall = await fastIdClient.CallToken(endpointToken.Endpoint,endpointToken.Key, requestCall);
            logger.LogInformation("servizio token invocato");
            if (responseCall != null && responseCall.success)
            {
                logger.LogInformation("servizio token con esito positivo");
                string token = responseCall.data;
                
                var endpointRedirect = await db.DzEndpoint.FirstOrDefaultAsync(e =>
                        e.Attivo && e.Codice.Equals(FastIdHelper.ENDPOINT_REDIRECT));
                if(endpointRedirect == null)
                {
                    logger.LogError("Endpoint redirect non trovato");
                    response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
                    response.Message = "Endpoint redirect non trovato";
                    return SendResponse(response, HttpStatusCode.InternalServerError);
                }
                
                string urlRedirect = endpointRedirect.Endpoint + "?" +
                                             FastIdHelper.SPID_TOKEN_PARAM + "=";
                response.Token = token;
                response.Redirect = urlRedirect;
                response.ReturnCode = HttpStatusCode.Redirect.ToString();
                return SendResponse(response, HttpStatusCode.Redirect);
            }
            else
            {
                logger.LogError("responseCall token:" + responseCall);
                response.ReturnCode = FastIdHelper.HTTP_KO;
                string addDetail = string.Empty;
                if (responseCall == null)
                {
                    logger.LogError("responseCall nullo");
                    addDetail = " response call nullo";
                }
                else 
                {
                    logger.LogInformation("responseCall:" + JsonSerializer.Serialize(responseCall)); response.Token = responseCall.data;
                }
                response.Message = "Errore nel recupero del token" + addDetail;
                return SendResponse(response, HttpStatusCode.InternalServerError);
            } 
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Exception imprevisto in myToken:{ExMessage}", ex.Message);
            response.Message = "Errore Server: " + GeneralUtils.MESSAGGIO_ERRORE_INTERNO;
            response.ReturnCode = HttpStatusCode.InternalServerError.ToString();
            return SendResponse(response, HttpStatusCode.InternalServerError);
        }
    }

    private int verificaValidaAutomaticamentePfEvento(ProgrammiFormativi pf, Edizioni evento)
    {
        logger.LogInformation("verifica autovalidazione evento formativo:" + evento.IdProgrammaFormativo);
        int codNoVal = 999;
        bool result = true;
        Edizioni eventoOld = db.Edizioni.AsSplitQuery().
            Include(pf => pf.ProgrammaFormativo).
            Include(a => a.ProgrammaFormativo).ThenInclude(z => z.ProgrammaFormativoAreaPertinenza).
            Include(b => b.ProgrammaFormativo).ThenInclude(c => c.ProgrammaFormativoGruppoAnimale).
            Include(d => d.ProgrammaFormativo).ThenInclude(f => f.ProgrammaFormativoDocente).
            Include(d => d.EdizioniDocenti).ThenInclude(g => g.ProgrammaFormativoDocente).
            Where(e => e.IdEdizione == evento.IdEdizioneOriginario)
            .FirstOrDefault();
        if (eventoOld != null)
        {
            codNoVal = GeneralUtils.ESITO_OK;
            result = evento.EdizioniDocenti != null && eventoOld.EdizioniDocenti != null &&
                     evento.EdizioniDocenti.Count(ed => ed.Attivo) == eventoOld.EdizioniDocenti.Count(ed => ed.Attivo);
            if (!result)
            {
                logger.LogInformation("SALTA VALIDAZIONE 1");
                if (evento.EdizioniDocenti == null)
                    logger.LogInformation("evento.EdizioniDocenti == null");
                if (eventoOld.EdizioniDocenti == null)
                    logger.LogInformation("eventoOld.EdizioniDocenti == null");
                if (evento.EdizioniDocenti != null)
                    logger.LogInformation("evento.EdizioniDocenti = " + evento.EdizioniDocenti.Count);
                if (eventoOld.EdizioniDocenti != null)
                    logger.LogInformation("eventoOld.EdizioniDocenti = " + eventoOld.EdizioniDocenti.Count);
                codNoVal = 1;
            }
            if (result)
            {
                var elencoDocEventiOld = eventoOld.EdizioniDocenti.Where(eo => eo.Attivo).Select(cf => cf.ProgrammaFormativoDocente.CodiceFiscale.ToUpper())
                    .Order().ToList();
                string stringoneCfOld = string.Join(";", elencoDocEventiOld);
                var elencoDocEventiNew = evento.EdizioniDocenti.Where(en => en.Attivo).Select(cf => cf.ProgrammaFormativoDocente.CodiceFiscale.ToUpper())
                    .Order().ToList();
                string stringoneCfNew = string.Join(";", elencoDocEventiNew);

                result = stringoneCfOld.Equals(stringoneCfNew);
            }

            if (!result && codNoVal == 0)
            {
                logger.LogInformation("SALTA VALIDAZIONE 2");
                codNoVal = 2;
            }
            if (result)
            {
                var elencoAreeOld = eventoOld.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(eo => eo.Attivo).Select(a => a.CodRegione2)
                    .Order().ToList();
                string stringoneAreeOld = string.Join(";", elencoAreeOld);
                var elencoAreeNew = evento.ProgrammaFormativo.ProgrammaFormativoAreaPertinenza.Where(eo => eo.Attivo).Select(a => a.CodRegione2)
                    .Order().ToList();
                string stringoneAreeNew = string.Join(";", elencoAreeNew);

                result = stringoneAreeOld.Equals(stringoneAreeNew);
            }

            if (!result && codNoVal == 0)
            {
                logger.LogInformation("SALTA VALIDAZIONE 3");
                codNoVal = 3;
            }
            if (result)
            {
                result = pf.CodiceMetodologiaDidatica.Equals(evento.ProgrammaFormativo.CodiceMetodologiaDidatica);
            }

            if (!result && codNoVal == 0)
            {
                logger.LogInformation("SALTA VALIDAZIONE 4");
                codNoVal = 4;
            }
            if (result)
            {
                var elencoSpecieOld = pf.ProgrammaFormativoGruppoAnimale.Select(a => a.CodiceGruppoAnimale)
                    .Order().ToList();
                string stringoneSpecieOld = string.Join(";", elencoSpecieOld);
                var elencoSpecieNew = evento.ProgrammaFormativo.ProgrammaFormativoGruppoAnimale.Select(a => a.CodiceGruppoAnimale)
                    .Order().ToList();
                string stringoneSpecieNew = string.Join(";", elencoSpecieNew);

                result = stringoneSpecieOld.Equals(stringoneSpecieNew);
            }
            if (!result && codNoVal == 0)
            {
                logger.LogInformation("SALTA VALIDAZIONE 5");
                codNoVal = 5;
            }
            if (result)
            {
                var respScientificoListNew = pf.ProgrammaFormativoDocente.Where(a => a.CodiceRuolo.Equals("RESP_COORD"))
                    .Order().ToList();
                var respScientificoNew = respScientificoListNew.First();
                var respScientificoListOld = eventoOld.ProgrammaFormativo.ProgrammaFormativoDocente.Where(a => a.CodiceRuolo.Equals("RESP_COORD"))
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
            if (!result && codNoVal == 0)
            {
                logger.LogInformation("SALTA VALIDAZIONE 6");
                codNoVal = 6;
            }
        }
        return codNoVal;
    }

    private async Task<bool> UpdateIfConsultatore(
        UserDto dto,
        ApplicationUser user,
        EntiFormatori enteFormatore)
    {
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            // 1. utente presente con ruolo consultatore:
            // aggiornare stato 9, email, cambiare ruolo in ente formatore, agganciare all'ente formatore corretto
            user.CodiceStatoIscrizione = DatabaseUtils.COD_STATO_ISCRITTO;
            user.Email = dto.Email;
            user.UserName = dto.Email;
            user.NormalizedUserName = userManager.NormalizeName(dto.Email);
            user.NormalizedEmail = userManager.NormalizeEmail(dto.Email);
            user.DtUltimoAggiornamento = DateTime.Now;
            user.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;
            db.Users.Update(user);

            var consultantUserRole = user.UserRoles
                .FirstOrDefault(ur => ur.Role?.NormalizedName?.Trim() == RoleUtils.ROLE_CONSULTATORE);
            if (consultantUserRole == null)
            {
                await transaction.RollbackAsync();
                logger.LogError("Ruolo consultatore non trovato per utente {UserId}", user.Id);
                return false;
            }
            db.UserRoles.Remove(consultantUserRole);

            var enteFormatoreRole = await db.Roles
                .FirstOrDefaultAsync(r => r.NormalizedName == RoleUtils.ROLE_ENTE_FORMATORE);
            if (enteFormatoreRole == null)
            {
                await transaction.RollbackAsync();
                logger.LogError("Ruolo ente formatore non trovato nel DB per utente {UserId}", user.Id);
                return false;
            }
            bool alreadyEnteFormatore = user.UserRoles
                .Any(ur => ur.Role?.NormalizedName?.Trim() == RoleUtils.ROLE_ENTE_FORMATORE);
            if (!alreadyEnteFormatore)
                db.UserRoles.Add(new ApplicationUserRole { UserId = user.Id, RoleId = enteFormatoreRole.Id });

            var racEsistente = await db.RacUserEntiFormatori
                .FirstOrDefaultAsync(r => r.IdUser == user.Id);
            if (racEsistente == null)
            {
                db.RacUserEntiFormatori.Add(new RacUserEntiFormatori
                {
                    IdUser = user.Id,
                    CodiceRuoloSoggetto = dto.CodRuoloSoggetto,
                    EntiFormatori = enteFormatore,
                });
            }
            else
            {
                racEsistente.EntiFormatori = enteFormatore;
                racEsistente.CodiceRuoloSoggetto = dto.CodRuoloSoggetto;
            }
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            logger.LogError(ex, "Errore in UpdateIfConsultatore per utente {UserId}", user.Id);
            return false;
        }
    }
}
