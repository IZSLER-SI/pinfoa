using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class UserViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public ApplicationUser User { get; set; } = new ();

    public async Task<bool> LoadUser(string id)
    {
        try
        {
            User = await db.Users.FirstAsync( u => u.Id == id);
            string email = User.Email;
            if (email.Contains(GeneralUtils.DOMINIO_FITTIZIO))
            {
                User.Email = string.Empty;
            }
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading user");
            return false;
        }
    }

    public async Task<bool> SaveUser(string id, string email)
    {
        try
        {
            User.CodiceStatoIscrizione = 9;
            User.Email = email.ToLower().Trim();
            User.DtUltimoAggiornamento = DateTime.Now;
            User.DtAccettazionePrivacy = DateTime.Now;
            db.Users.Update(User);
            await db.SaveChangesAsync();
            // ruolo cercato per nome: l'Id dipende dal database
            var ruoloConsultatore = await db.Roles.FirstAsync(r => r.NormalizedName == RoleUtils.ROLE_CONSULTATORE);
            db.UserRoles.Add(new ApplicationUserRole()
            {
                RoleId = ruoloConsultatore.Id,
                UserId = User.Id
            });
            await db.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading user");
            return false;
        }
    }
}