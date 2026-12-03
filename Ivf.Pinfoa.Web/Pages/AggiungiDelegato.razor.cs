using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Data.Utility;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using SweetAlert.Blazor;

namespace Ivf.Pinfoa.Web.Pages
{
    public class DelegatoInputModel
    {
        [Required(ErrorMessage = "Il campo Nome è obbligatorio")]
        [MinLength(2, ErrorMessage = "Il campo Nome deve contenere almeno 2 caratteri")]
        [MaxLength(50)]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il campo Cognome è obbligatorio")]
        [MinLength(2, ErrorMessage = "Il campo Cognome deve contenere almeno 2 caratteri")]
        [MaxLength(50)]
        public string Cognome { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il campo Codice Fiscale è obbligatorio")]
        [StringLength(16, ErrorMessage = "Il Codice Fiscale non può superare 16 caratteri")]
        public string CodiceFiscale { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il campo Indirizzo Email è obbligatorio")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo Email formalmente non corretto")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo PEC formalmente non corretto")]
        [MaxLength(100)]
        public string? Pec { get; set; }

        [Required(ErrorMessage = "Il campo Recapito Telefonico è obbligatorio")]
        [MinLength(8, ErrorMessage = "Il Recapito Telefonico deve contenere almeno 8 caratteri")]
        [MaxLength(20)]
        public string RecapitoTelefonico { get; set; } = string.Empty;

        [Required(ErrorMessage = "Il campo Ruolo è obbligatorio")]
        [MinLength(1, ErrorMessage = "Il campo Ruolo è obbligatorio")]
        public string? RuoloSoggetto { get; set; } = "";
    }

    public partial class AggiungiDelegato
    {
        private List<dzGenericDTO> dzRuoloSoggetto { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            var ruoli = new DtoClassification(dbContext).GetAll(DzType.CDRUOLOSOG).ToList();
            ruoli.Insert(0, new dzGenericDTO { Codice = "", Valore = "--" });
            dzRuoloSoggetto = ruoli;
        }

        private async Task HandleValidSubmit()
        {
            if (!CodiceFiscaleUtils.ControlloFormaleOk(formModel.CodiceFiscale))
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Errore",
                    Text = "Il Codice Fiscale inserito non è formalmente corretto.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var enteFormatore = await dbContext.DatiEnteFormatore.FindAsync(IdEnteFormatore);
            if (enteFormatore == null)
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Errore",
                    Text = "Ente formatore non trovato.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var existingUser = dbContext.Users.FirstOrDefault(u =>
                u.CodiceFiscale == formModel.CodiceFiscale.ToUpper() && u.Attivo == true);
            if (existingUser != null)
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Errore",
                    Text = "Esiste già un utente attivo con questo Codice Fiscale.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var existingEmail = dbContext.Users.FirstOrDefault(u =>
                u.Email == formModel.Email && u.Attivo == true);
            if (existingEmail != null)
            {
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Errore",
                    Text = "Esiste già un utente attivo con questo indirizzo email.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
                return;
            }

            var inactiveUsersWithSameEmail = dbContext.Users
                .Where(u => u.Email == formModel.Email && u.Attivo == false)
                .ToList();
            foreach (var inactiveUser in inactiveUsersWithSameEmail)
            {
                inactiveUser.Email = inactiveUser.Email + "x";
                inactiveUser.UserName = inactiveUser.UserName + "x";
                inactiveUser.NormalizedUserName = inactiveUser.UserName!.ToUpper();
                inactiveUser.DtUltimoAggiornamento = DateTime.Now;
                inactiveUser.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;
            }
            if (inactiveUsersWithSameEmail.Any())
            {
                await dbContext.SaveChangesAsync();
            }

            isSaving = true;
            try
            {
                var cf = formModel.CodiceFiscale.ToUpper();

                DateTime dataNascita;
                try { dataNascita = UserUtility.GetBirthDate(cf); }
                catch { dataNascita = DateTime.Now; }

                var luogoNascita = dbContext.ComuniProvince
                    .FirstOrDefault(cp => cp.CodiceCatastale == cf.Substring(11, 4))?.Comune ?? "N/D";

                var newUser = Activator.CreateInstance<ApplicationUser>();
                newUser.Id = Guid.NewGuid().ToString();
                newUser.CodiceFiscale = cf.ToUpper();
                newUser.Nome = formModel.Nome.ToUpper();
                newUser.Cognome = formModel.Cognome.ToUpper();
                newUser.Email = formModel.Email;
                newUser.Pec = formModel.Pec ?? string.Empty;
                newUser.NumeroRecapitoTelefonico = formModel.RecapitoTelefonico;
                newUser.TipoRecapitoTelefonico = "CAS";
                newUser.DataNascita = dataNascita;
                newUser.LuogoNascita = luogoNascita;
                newUser.Cittadinanza = "ITA";
                newUser.Nazionalita = "ITA";
                newUser.Attivo = true;
                newUser.CodiceStatoIscrizione = DatabaseUtils.COD_STATO_ISCRITTO;
                newUser.DtAccettazionePrivacy = DateTime.Now;
                newUser.DtInsertimento = DateTime.Now;
                newUser.DtUltimoAggiornamento = DateTime.Now;
                newUser.UtenteUltimoAggiornamento = DatabaseUtils.COD_USER_SYSTEM;

                await UserStore.SetUserNameAsync(newUser, formModel.Email, CancellationToken.None);

                var password = PasswordUtils.GeneraPasswordCasuale();
                var result = await UserManager.CreateAsync(newUser, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    Logger.LogError("Errore nella creazione utente delegato: {Errors}", errors);
                    await SweetAlertService.ShowAlert(new AlertArgs
                    {
                        Title = "Errore",
                        Text = "Si è verificato un errore durante la creazione dell'utente. Riprovare più tardi.",
                        DangerMode = true,
                        Button = new { Text = "Chiudi" }
                    });
                    return;
                }

                var role = dbContext.Roles.FirstOrDefault(r => r.Name == RoleUtils.ROLE_ENTE_FORMATORE);
                if (role != null)
                {
                    dbContext.UserRoles.Add(new ApplicationUserRole { RoleId = role.Id, UserId = newUser.Id });
                }

                var rac = new RacUserEntiFormatori
                {
                    IdUser = newUser.Id,
                    IdEntiFormatori = IdEnteFormatore,
                    CodiceRuoloSoggetto = formModel.RuoloSoggetto,
                    Attivo = true,
                    EntiFormatori = null
                };
                dbContext.RacUserEntiFormatori.Add(rac);
                await dbContext.SaveChangesAsync();

                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Aggiunta delegato",
                    Text = "Operazione effettuata con successo.",
                    DangerMode = false,
                    Button = new { Text = "Chiudi" }
                });

                NavigationManager.NavigateTo($"/viewEnteFormatore/{IdEnteFormatore}");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Errore in AggiungiDelegato.HandleValidSubmit: {Message}", ex.Message);
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Errore",
                    Text = "Si è verificato un errore imprevisto, riprovare più tardi.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
            }
            finally
            {
                isSaving = false;
            }
        }
    }
}
