using Ivf.Pinfoa.Data.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class ValidaEventiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public Edizioni? Edizione { get; set; }

    public async Task LoadEdizione(int id)
    {
        Edizione = await _dbContext.Edizioni
            .FirstAsync(pf => pf.IdEdizione == id);
    }

    public async Task<bool> AggiornamentoStato(int stato, string? noteStato)
    {
        try
        {
            if (Edizione == null)
            {
                return false;
            }
        
            Edizione.IdStato = stato;

            if (noteStato != null)
            {
                Edizione.NoteStato = noteStato;
            }

            await _dbContext.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return false;
        }
    }
}