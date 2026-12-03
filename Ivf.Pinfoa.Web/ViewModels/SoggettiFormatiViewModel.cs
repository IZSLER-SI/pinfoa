using Ivf.Pinfoa.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SoggettiFormatiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public async Task<bool> CheckSoggettiFormati(int idEdizione, string codiceFiscale)
    {
        try
        {
            var soggetto = await _dbContext.SoggettiFormati
                .FirstOrDefaultAsync(pf => pf.IdEdizione == idEdizione && pf.CodiceFiscale == codiceFiscale);
            return soggetto != null;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), e.Message);
            return false;
        }
    }
    
    public async Task<bool> InsertSoggettiFormati(SoggettiFormati soggettiFormati)
    {
        try
        {
            _dbContext.SoggettiFormati.Add(soggettiFormati);
            //await _dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), e.Message);
            return false;
        }
    }
}