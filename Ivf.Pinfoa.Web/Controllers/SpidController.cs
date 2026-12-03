using Microsoft.AspNetCore.Mvc;
using Ivf.Pinfoa.Web.Models;
using System.Web;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Identity;
using SweetAlert.Blazor;
using Microsoft.AspNetCore.Authentication;

namespace Ivf.Pinfoa.Web.Controllers
{
    public class SpidController : Controller
    {
        private readonly ILogger<SpidController> logger;
        private readonly PinfoaDbContext dbContext;
        private readonly UserUtility UserUtility;
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly SweetAlertService sweetAlertService;
        private readonly SiteConfig siteConfig;

        public SpidController(ILogger<SpidController> _logger,
            PinfoaDbContext _dbContext,
            SignInManager<ApplicationUser> _signInManager,
            SweetAlertService _sweetAlertService,
            UserManager<ApplicationUser> _userManager,
            IUserStore<ApplicationUser> _userStore,
            SiteConfig _siteConfig,
            ILogger<UserUtility> _userlogger)
        {
            logger = _logger;
            dbContext = _dbContext;
            UserUtility = new UserUtility(dbContext, _userManager, _userStore, _signInManager, _siteConfig, _userlogger);
            signInManager = _signInManager;
            sweetAlertService = _sweetAlertService;
            siteConfig = _siteConfig;
        }


        [HttpPost("spid/spidcallback")]
        public async Task<ActionResult<string>> SpidCallback()
        {
            string currentMethod = LogHelper.GetCurrentMethod() + "-POST";
            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Info", "Entro in SpidCallback POST");

            // Recupero il body dove sono contenuti i dati della registrazione
            var streambody = await new StreamReader(Request.Body).ReadToEndAsync();

            string _body = streambody.ToString();

            var spidRequest = JsonConvert.DeserializeObject<SpidRequestModel>(_body.Replace("\\\"", "\""));

            if (String.IsNullOrEmpty(spidRequest?.Fiscalnumber))
            {
                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Error", "Invalid Fiscal Code");

                throw new Exception("Invalid Fiscal Code");
            }

            string fiscalCode = UserUtility.Decrypt(spidRequest.Fiscalnumber);
            fiscalCode = fiscalCode.Substring(fiscalCode.Length - 16, 16);

            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Exec", LogHelper.Maschera(fiscalCode));

            var dbuser = UserUtility.GetUserByCFIscritto(fiscalCode);
            if (dbuser == null)
            {
                dbuser = UserUtility.GetUserByCF(fiscalCode);
            }
            
            char created = 'n';
            if (dbuser == null)
            {
                // Create unauth user
                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "User Not Found, Creating", LogHelper.Maschera(fiscalCode));


                string email = UserUtility.Decrypt(spidRequest.Email);
                string nome = UserUtility.Decrypt(spidRequest.Name);
                string cognome = UserUtility.Decrypt(spidRequest.Familyname);
                string telefono = UserUtility.Decrypt(spidRequest.Mobilephone);

                NewUserModel user = new NewUserModel()
                {
                    CodiceFiscale = fiscalCode,
                    Email = email,
                    Nome = nome,
                    Cognome = cognome,
                    Telefono = telefono
                };

                var usercreatedresult = await UserUtility.CreateUser(user, false);
                if (usercreatedresult)
                {
                    created = 'y';
                    LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Created User", $"{JsonConvert.SerializeObject(user)}");
                }
                else
                {
                    LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Error", "Error Creating User", $"{JsonConvert.SerializeObject(user)}");
                    throw new Exception("Error Creating User");
                }

            }
            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Logged already existing User", LogHelper.Maschera(fiscalCode));

            SpidPostReturn spr = new SpidPostReturn()
            {
                FiscalNumber = spidRequest.Fiscalnumber,
                Created = created,
            };
            //LogHelper.Warning("Spidcallback End", $"{JsonConvert.SerializeObject(spr)}");
            return HttpUtility.UrlEncode(JsonConvert.SerializeObject(spr));
        }

        [HttpGet("spid/spidcallback")]
        public async Task SpidCallbackGet([FromQuery] string data, [FromServices] SignInManager<ApplicationUser> signInManager)
        {
            string currentMethod = LogHelper.GetCurrentMethod() + "-GET";
            try
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "data", $"{data}");

                SpidPostReturn spr = JsonConvert.DeserializeObject<SpidPostReturn>(data);

                string myData = spr.FiscalNumber;
                char myCreated = spr.Created;

                string fiscalCode = UserUtility.Decrypt(myData);
                fiscalCode = fiscalCode.Substring(fiscalCode.Length - 16, 16);

                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Exec", LogHelper.Maschera(fiscalCode));

                var dbuser = UserUtility.GetUserByCFIscritto(fiscalCode);
                if (dbuser == null)
                {
                    dbuser = UserUtility.GetUserByCF(fiscalCode);
                }

                if (dbuser == null)
                {
                    // No user, not possible
                    LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Exec Error, User not found", LogHelper.Maschera(fiscalCode));

                    Response.Redirect("/Errori?custom=spidnousr", false);
                }
                else
                {
                    // Try login
                    var remote = this.HttpContext.Connection.RemoteIpAddress;
                    var islockedout = await signInManager.UserManager.IsLockedOutAsync(dbuser);

                    if (islockedout)
                    {
                        LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Exec Error, User locked out", LogHelper.Maschera(fiscalCode));
                        Response.Redirect("/Errori?custom=spiduserblocked", false);
                        return;
                    }
                    else
                    {
                        string landingPage = "/";
                        if (dbuser.CodiceStatoIscrizione < DatabaseUtils.COD_STATO_ISCRITTO)
                        {
                            landingPage = "/editUser";
                        }

                        await signInManager.SignInAsync(dbuser, new AuthenticationProperties()
                        {
                            IsPersistent = false,
                            ExpiresUtc = DateTime.UtcNow.AddMinutes(siteConfig.LoginExpireInMinutes)
                        });
                        if (myCreated.Equals('y'))
                        {
                            LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "User created", LogHelper.Maschera(fiscalCode));

                            Response.Redirect(landingPage, false);
                        }
                        else
                        {
                            LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "Existing User", LogHelper.Maschera(fiscalCode));
                            Response.Redirect(landingPage, false);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, $"{e}");
                //Response.Redirect("/Errori?custom=spidinternalerror", false);
                Response.Redirect("/", false);
            }
        }
        
        
        [HttpPost("spid/spidconscallback")]
        public async Task<ActionResult<string>> SpidConsCallback()
        {
            string currentMethod = LogHelper.GetCurrentMethod() + "-POST";
            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Info", "Entro in SpidCallback POST");
            // Recupero il body dove sono contenuti i dati della registrazione
            var streambody = await new StreamReader(Request.Body).ReadToEndAsync();
            string _body = streambody.ToString();
            var spidRequest = JsonConvert.DeserializeObject<SpidRequestModel>(_body.Replace("\\\"", "\""));
            if (String.IsNullOrEmpty(spidRequest?.Fiscalnumber))
            {
                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Error", "Invalid Fiscal Code");
                throw new Exception("Invalid Fiscal Code");
            }

            string fiscalCode = UserUtility.Decrypt(spidRequest.Fiscalnumber);
            fiscalCode = fiscalCode.Substring(fiscalCode.Length - 16, 16);
            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Exec", LogHelper.Maschera(fiscalCode));
            var dbuser = UserUtility.GetUserByCFIscritto(fiscalCode);
            if (dbuser == null)
            {
                dbuser = UserUtility.GetUserByCF(fiscalCode);
            }
            
            char created = 'n';
            if (dbuser == null)
            {
                // Create unauth user
                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "User Not Found, Creating", LogHelper.Maschera(fiscalCode));
                string email = UserUtility.Decrypt(spidRequest.Email);
                string nome = UserUtility.Decrypt(spidRequest.Name);
                string cognome = UserUtility.Decrypt(spidRequest.Familyname);
                string telefono = UserUtility.Decrypt(spidRequest.Mobilephone);

                NewUserModel user = new NewUserModel()
                {
                    CodiceFiscale = fiscalCode,
                    Email = email,
                    Nome = nome,
                    Cognome = cognome,
                    Telefono = telefono,
                    Consultatore = true
                };

                var usercreatedresult = await UserUtility.CreateUser(user, false);
                if (usercreatedresult)
                {
                    created = 'y';
                    LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Created User", $"{JsonConvert.SerializeObject(user)}");
                }
                else
                {
                    LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Error", "Error Creating User", $"{JsonConvert.SerializeObject(user)}");
                    throw new Exception("Error Creating User");
                }

            }
            LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Logged already existing User", LogHelper.Maschera(fiscalCode));

            SpidPostReturn spr = new SpidPostReturn()
            {
                FiscalNumber = spidRequest.Fiscalnumber,
                Created = created,
            };
            return HttpUtility.UrlEncode(JsonConvert.SerializeObject(spr));
        }

        [HttpGet("spid/spidconscallback")]
        public async Task SpidConsCallbackGet([FromQuery] string data, [FromServices] SignInManager<ApplicationUser> signInManager)
        {
            string currentMethod = LogHelper.GetCurrentMethod() + "-GET";
            try
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "data", $"{data}");
                SpidPostReturn spr = JsonConvert.DeserializeObject<SpidPostReturn>(data);
                string myData = spr.FiscalNumber;
                char myCreated = spr.Created;
                string fiscalCode = UserUtility.Decrypt(myData);
                fiscalCode = fiscalCode.Substring(fiscalCode.Length - 16, 16);
                LogHelper.Info(LogHelper.GetCurrentModule(), currentMethod, "Exec", LogHelper.Maschera(fiscalCode));
                var dbuser = UserUtility.GetUserByCFIscritto(fiscalCode);
                if (dbuser == null)
                {
                    dbuser = UserUtility.GetUserByCF(fiscalCode);
                }
                if (dbuser == null)
                {
                    // No user, not possible
                    LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Exec Error, User not found", LogHelper.Maschera(fiscalCode));
                    Response.Redirect("/Errori?custom=spidnousr", false);
                }
                else
                {
                    // Try login
                    var remote = this.HttpContext.Connection.RemoteIpAddress;
                    var islockedout = await signInManager.UserManager.IsLockedOutAsync(dbuser);

                    if (islockedout)
                    {
                        LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, "Exec Error, User locked out", LogHelper.Maschera(fiscalCode));
                        Response.Redirect("/Errori?custom=spiduserblocked", false);
                        return;
                    }
                    else
                    {
                        string landingPage = "/";

                        if (dbuser.CodiceStatoIscrizione < DatabaseUtils.COD_STATO_ISCRITTO)
                        {
                            landingPage = "/consultatoreregistration";
                        }

                        await signInManager.SignInAsync(dbuser, new AuthenticationProperties()
                        {
                            IsPersistent = false,
                            ExpiresUtc = DateTime.UtcNow.AddMinutes(siteConfig.LoginExpireInMinutes)
                        });
                        if (myCreated.Equals('y'))
                        {
                            LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "User created", LogHelper.Maschera(fiscalCode));
                            Response.Redirect(landingPage, false);
                        }
                        else
                        {
                            LogHelper.Warning(LogHelper.GetCurrentModule(), currentMethod, "Existing User", LogHelper.Maschera(fiscalCode));
                            Response.Redirect(landingPage, false);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                LogHelper.Error(LogHelper.GetCurrentModule(), currentMethod, $"{e}");
                Response.Redirect("/", false);
            }
        }
    }
}
