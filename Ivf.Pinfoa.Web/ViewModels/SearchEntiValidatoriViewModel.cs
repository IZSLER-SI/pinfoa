using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchEntiValidatoriViewModel : BaseViewModel
{
    public Search<EntiValidatoriBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }

    public SearchEntiValidatoriViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
    }
    
    public List<EntiValidatoriBean> SearchEntiValidatori(EntiValidatoriBean fields)
    {
        try
        {
            var ListAree = GetAllDzGeneric(DzType.REGIONI_2, true);
            
            var results = _dbContext.DatiEntiValidatori
                .Where(ev => 
                    (string.IsNullOrEmpty(fields.CodiceFiscale) || ev.CodiceFiscale.Contains(fields.CodiceFiscale))
                    && (string.IsNullOrEmpty(fields.Denominazione) || ev.RagioneSociale.Contains(fields.Denominazione))
                    && (fields.AreeSelected == null ||  fields.AreeSelected.Any(item => ev.CodideListRegioniCompetenza.Contains(item)) )
                )
                .Select(ev => new EntiValidatoriBean()
                {
                    Id = ev.IdEnteValidatore,
                    Area = ev.CodideListRegioniCompetenza,
                    CodiceFiscale = ev.CodiceFiscale,
                    Denominazione = ev.RagioneSociale,
                    Stato = ev.Attivo
                }).ToList();

            foreach (var entiValidatori in results)
            {
                entiValidatori.Area =  AreeLabelConverter(entiValidatori.Area ?? "", ListAree);   
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {CurrentModule}.{CurrentMethod}:{ExMessage}", LogHelper.GetCurrentModule(), LogHelper.GetCurrentMethod(), ex.Message);
            return [];
        }
    }
}