using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Microsoft.EntityFrameworkCore;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class ViewEnteValidatoreViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : BaseViewModel(db, jS, lf, cfg)
{
    public EntiValidatoriBean EntiValidatori { get; set; } = new();

    public async Task LoadEntiValidatori(string userId, int? id)
    {
        id ??= _dbContext.RacUserEntiValidatori
            .First(ruev => ruev.IdUser == userId).IdEntiValidatori;
        
        var entiValidatori = await _dbContext.DatiEntiValidatori
            .FirstAsync(pf => pf.IdEnteValidatore == id);
        EntiValidatori = new EntiValidatoriBean()
        {
            Denominazione = entiValidatori.RagioneSociale,
            CodiceFiscale = entiValidatori.CodiceFiscale,
            Area = entiValidatori.CodideListRegioniCompetenza?.Split(";").Length == 21 ? "Tutti gli enti territoriali" : entiValidatori.CodideListRegioniCompetenza
        };
    }
}