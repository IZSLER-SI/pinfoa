using Ivf.Pinfoa.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchPortFolioFormativoViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public int IdSoggetto { get; set; }

    public async Task<bool> FindSoggetto(string codiceFiscale)
    {
        try
        {
            var soggettiFormati = await db.SoggettiFormati.FirstOrDefaultAsync(u => u.CodiceFiscale == codiceFiscale);
            if (soggettiFormati != null)
            {
                IdSoggetto = soggettiFormati.IdSoggettoFormato;
                return true;
            }
            else
            {
                return false;
            }
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error loading user");
            return false;
        }
    }
}