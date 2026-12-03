using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class ValidaProgrammiFormativiViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public ProgrammiFormativi? ProgrammaFormativo { get; set; }

    public async Task LoadProgrammaFormativo(int id)
    {
        ProgrammaFormativo = await _dbContext.ProgrammiFormativi.Include(pf => pf.Edizioni)
            .FirstAsync(pf => pf.IdProgrammaFormativo == id);
    }

    public async Task<bool> AggiornamentoStato(int stato, string? noteStato)
    {
        try
        {
            if (ProgrammaFormativo == null)
            {
                return false;
            }
        
            ProgrammaFormativo.IdStato = stato;

            if (noteStato != null)
            {
                ProgrammaFormativo.NoteStato = noteStato;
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