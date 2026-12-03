using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchEntiFormatoriViewModel : BaseViewModel
{
    public Search<EntiFormatoriBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }

    public SearchEntiFormatoriViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
    }
    
    public List<EntiFormatoriBean> FindEntiFormatori(EntiFormatoriBean fields)
    {
        try
        {
            var ListAree = GetAllDzGeneric(DzType.REGIONI_2, true);
            var dzTipologiaEnteFormatore = GetAllDzGeneric(DzType.CDTIPENFOR);
            var results = _dbContext.DatiEnteFormatore
                .Where(ef => 
                    (string.IsNullOrEmpty(fields.CodiceFiscale) || ef.CodiceFiscale.Contains(fields.CodiceFiscale))
                    && (string.IsNullOrEmpty(fields.Denominazione) || ef.RagioneSociale.Contains(fields.Denominazione))
                    && (fields.AreeSelected == null ||  fields.AreeSelected.Any(item => ef.CodiceListRegioniOperativo.Contains(item)) )
                )
                .Select(ef => new EntiFormatoriBean()
                {
                    Id = ef.IdEnteFormatore,
                    Area = ef.CodiceListRegioniOperativo,
                    TipologiaCoodice = ef.CodiceTipologia,
                    CodiceFiscale = ef.CodiceFiscale,
                    Denominazione = ef.RagioneSociale,
                    NumTelefonoSop = ef.NumTelefonoSop,
                    Stato = ef.Attivo
                }).ToList();
            
            foreach (var entiValidatori in results)
            {
                entiValidatori.Area =  AreeLabelConverter(entiValidatori.Area ?? "", ListAree);
                entiValidatori.Tipologia = dzTipologiaEnteFormatore.First(dz => dz.Codice == entiValidatori.TipologiaCoodice).Valore;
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