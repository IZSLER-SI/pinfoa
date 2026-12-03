using System.ComponentModel.DataAnnotations;
using System.Text;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Parameters;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Microsoft.EntityFrameworkCore;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.IdentityModel.Tokens;

namespace Ivf.Pinfoa.Web
{
    public class UserUtility
    {
        private readonly PinfoaDbContext dbContext;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IUserStore<ApplicationUser> userStore;
        private readonly ILogger<UserUtility> logger;
        private readonly SiteConfig siteConfig;

        public UserUtility(PinfoaDbContext _dbcontext,
            UserManager<ApplicationUser> _userManager,
            IUserStore<ApplicationUser> _userStore,
            SignInManager<ApplicationUser> _signInManager,
            SiteConfig _siteConfig,
            ILogger<UserUtility> _logger)
        {
            dbContext = _dbcontext;
            userManager = _userManager;
            userStore = _userStore;
            signInManager = _signInManager;
            logger = _logger;
            siteConfig = _siteConfig;
        }

        public static string Decrypt(string encryptedData, string privateKeyJson = "")
        {
            RsaKeyParameters keyPair;
            string pem = Path.Combine(AppContext.BaseDirectory, "Certificates", "public.pem");

            LogHelper.Info(
                LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), "Start");

            using (var reader = System.IO.File.OpenText(pem)) // file containing RSA PKCS1 private key
            {
                keyPair = (RsaKeyParameters)new PemReader(reader).ReadObject();
            }

            Pkcs1Encoding decryptEngine = new Pkcs1Encoding(new RsaEngine());
            decryptEngine.Init(false, keyPair);

            byte[] bytesToDecrypt = Convert.FromBase64String(encryptedData);
            string decrypted = Encoding.UTF8.GetString(decryptEngine.ProcessBlock(bytesToDecrypt, 0, bytesToDecrypt.Length));

            LogHelper.Info(
                LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), "End");
            return decrypted;
        }

        public ApplicationUser GetUserByCFIscritto(string cf)
        {
            return dbContext.Users.SingleOrDefault(x => x.CodiceFiscale == cf && x.Attivo == true && x.CodiceStatoIscrizione == DatabaseUtils.COD_STATO_ISCRITTO);
        }
        
        public ApplicationUser GetUserByCF(string cf)
        {
            return dbContext.Users.SingleOrDefault(x => x.CodiceFiscale == cf && x.Attivo == true);
        }

        public ApplicationUser GetUserByUsername(string username)
        {
            return dbContext.Users.SingleOrDefault(x => x.UserName == username && x.Attivo == true);
        }

        public string getComuneNascita(string codFiscale)
        {
            var comune = string.Empty;
            try
            {
                var comuneProvince = dbContext.ComuniProvince.AsNoTracking().FirstOrDefault(cp => cp.CodiceCatastale == codFiscale.Substring(11, 4));
                if (comuneProvince != null)
                {
                    comune = comuneProvince.Comune;
                }
            }
            catch (Exception e)
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), "getComuneNascita", $"{e}");
            }
            return comune;
        }

        public async Task<bool> CreateUser(NewUserModel Input, bool loginnewuser = true)
        {
            try
            {
                var ExternalLogins = (await signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
                var user = CreateUser();
                var comune = string.Empty;
                comune = getComuneNascita(Input.CodiceFiscale);
                user.LuogoNascita = comune;
                user.CodiceFiscale = Input.CodiceFiscale;
                user.Cognome = Input.Cognome;
                user.Nome = Input.Nome;
                user.CodiceStatoIscrizione = 0;
                user.DtAccettazionePrivacy = DateTime.Now;
                user.DtInsertimento = DateTime.Now;
                var dataNascita = DateTime.Now;
                try
                {
                    dataNascita = GetBirthDate(Input.CodiceFiscale);
                    user.DataNascita = dataNascita;
                }
                catch (Exception e)
                {
                    user.DataNascita = DateTime.Now;
                }

                user.DtUltimoAggiornamento = DateTime.Now;
                user.Attivo = true;
                user.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;
                user.LuogoNascita = comune;
                user.Nazionalita = "ITA";
                user.NumeroRecapitoTelefonico = "";
                user.Pec = "";
                user.TipoRecapitoTelefonico = "CAS";
                user.Cittadinanza = "ITA";
                user.Email = Input.Email;
                if (Input.Consultatore)
                {
                    user.CodiceStatoIscrizione = DatabaseUtils.COD_FLOW_CONSULTATORE;
                }
                await userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);

                string password = PasswordUtils.GeneraPasswordCasuale();

                var result = await userManager.CreateAsync(user, password);

                if (result.Succeeded)
                {
                    logger.LogInformation("User created a new account with password.");

                    var userId = await userManager.GetUserIdAsync(user);
                    var code = await userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    if (loginnewuser)
                        await signInManager.SignInAsync(user, new AuthenticationProperties()
                        {
                            IsPersistent = false,
                            ExpiresUtc = DateTime.UtcNow.AddMinutes(siteConfig.LoginExpireInMinutes)
                        });
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), "Error", ex.Message, ex.StackTrace);
                return false;
            }
        }

        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                    $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        public static DateTime GetBirthDate(string codiceFiscale)
        {
            var year = int.Parse(codiceFiscale.Substring(6, 2));
            var monthD = codiceFiscale.Substring(8, 1);
            var day = int.Parse(codiceFiscale.Substring(9, 2));
            int month;
            if (day > 40)
            {
                day -= 40;
            }
            month = monthD.ToUpper() switch
            {
                "A" => 1,
                "B" => 2,
                "C" => 3,
                "D" => 4,
                "E" => 5,
                "H" => 6,
                "L" => 7,
                "M" => 8,
                "P" => 9,
                "R" => 10,
                "S" => 11,
                "T" => 12,
                _ => 0
            };

            var anno = 2000 + year;
            if (2000 + year > DateTime.Now.Year)
            {
                anno = 1900 + year;
            }
            return new DateTime(anno, month, day);
        }

        /// <summary>
        /// valida model 
        /// </summary>
        /// <param name="u"></param>
        /// <returns></returns>
        public static async Task<List<string>> ValidateModel(object u)
        {
            List<string> validationErrors = new List<string>();
            var context = new ValidationContext(u, serviceProvider: null, items: null);
            var validationResults = new List<ValidationResult>();
            var isValid = Validator.TryValidateObject(u, context, validationResults, true);
            if (!isValid)
            {
                foreach (var validationResult in validationResults)
                {
                    validationErrors.Add($"{validationResult.ErrorMessage}");
                }
            }
            return validationErrors;
        }
        
        public int SbiancaIscrizioniIncomplete()
        {
            var esitoUpdate = GeneralUtils.ESITO_OK;
            try
            {
                var modelList = dbContext.Users.Where(u => u.Attivo && u.CodiceStatoIscrizione != DatabaseUtils.COD_STATO_ISCRITTO).ToList();
                if (!modelList.IsNullOrEmpty())
                {
                    foreach (var utente in modelList) 
                    {
                        utente.UserName = utente.Id + DatabaseUtils.ANONIMO_EMAIL_DOMINIO;
                        var anomEmail = utente.Id + DatabaseUtils.ANONIMO_EMAIL_DOMINIO;
                        var anomEmailLength = anomEmail.Length;
                        if(anomEmailLength > DatabaseUtils.EMAIL_MAX_LENGHT)
                        {
                            var utenteIdLenght = utente.Id.Length;
                            var diff = anomEmailLength - DatabaseUtils.EMAIL_MAX_LENGHT;
                            var utenteIdtruncated = utente.Id.Substring(0, (utenteIdLenght - diff));
                            anomEmail = utenteIdtruncated + DatabaseUtils.ANONIMO_EMAIL_DOMINIO;
                        }
                        utente.Email = anomEmail;
                        utente.NormalizedUserName = (utente.Id + DatabaseUtils.ANONIMO_EMAIL_DOMINIO).ToUpper();
                        utente.Cittadinanza = "XXX";
                        utente.CodiceFiscale = DatabaseUtils.ANONIMO_COD_FISCALE;
                        utente.Cognome = "XXXXXXXXXX";
                        utente.Nome = "YYYYYYYYYY";
                        utente.LuogoNascita = "ZZZZZZZZZZ";
                        utente.DataNascita = DateTime.Parse(DatabaseUtils.ANONIMO_DT_NASCITA);
                        utente.NumeroRecapitoTelefonico = string.Empty;
                        utente.Pec = string.Empty;
                        utente.Attivo = false;
                        utente.DtUltimoAggiornamento = DateTime.Now;
                        utente.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_BATCH;
                    }
                    dbContext.SaveChanges();
                    LogHelper.Warning("Sbiancati " + modelList.Count + " utenti non iscritti");
                }
                else
                {
                    LogHelper.Warning("Non sono presenti utenti da sbiancare");
                }
            }
            catch (Exception ex)
            {
                LogHelper.Error("Eccezione in aggiornamento DB in SbiancaIscrizioniIncomplete - ex:" + ex.Message);
                esitoUpdate = 1;
            }
            return esitoUpdate;
        }
    }
}
