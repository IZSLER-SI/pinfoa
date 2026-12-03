using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models;
using Ivf.Pinfoa.Web.Models.Bean;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.JSInterop;

namespace Ivf.Pinfoa.Web.ViewModels;

public class SearchUsersViewModel : BaseViewModel
{
    public Search<SearchUserBean> Search { get; set; } = new ();
    public bool ShowResults { get; set; }

    public SearchUsersViewModel(PinfoaDbContext db, IJSRuntime jS, LoggerFactory lf, IConfiguration cfg) : base(db, jS, lf, cfg)
    {
        Search.Fields = new ();
        Search.Values = new();
    }
    
    public List<SearchUserBean>? SearchUsers(SearchUserBean input)
    {
        try
        {
            var results = _dbContext.VRicercaUtenti
                .Where(vru => 
                       (string.IsNullOrEmpty(input.Cognome) || vru.Cognome.Contains(input.Cognome))
                    && (string.IsNullOrEmpty(input.Nome) || vru.Nome.Contains(input.Nome))
                    && (string.IsNullOrEmpty(input.CodFiscale) || vru.Codice_Fiscale.Equals(input.CodFiscale))
                    && (string.IsNullOrEmpty(input.Email) || vru.Email.Equals(input.Email))
                    && (string.IsNullOrEmpty(input.CodRuolo) || vru.Cod_Ruolo.Equals(input.CodRuolo))
                    && (string.IsNullOrEmpty(input.StatoIscrizione) || vru.Stato_Iscrizione.Equals(input.StatoIscrizione))
                    && (string.IsNullOrEmpty(input.FlgAttivo) || (vru.Flg_Attivo && input.FlgAttivo.Equals(GeneralUtils.COD_ATTIVO_S)) || (!vru.Flg_Attivo && input.FlgAttivo.Equals(GeneralUtils.COD_DISATTIVO_S)))
                )
                .Select(v => new SearchUserBean()
                {
                    IdUser = v.Id_User,
                    Nome = v.Nome,
                    Cognome = v.Cognome,
                    CodFiscale = v.Codice_Fiscale,
                    Email = v.Email,
                    CodRuolo = v.Cod_Ruolo,
                    Ruolo = v.Ruolo,
                    IdEnte = v.Id_Ente != null ? v.Id_Ente.ToString() : "0",
                    Ente = v.Ente,
                    StatoIscrizione = v.Stato_Iscrizione,
                    FlgAttivo = GeneralUtils.getValueFromList(GeneralUtils.ELEMENTSSTATOATTIVODROPDOWN, GeneralUtils.getIntFromBool(v.Flg_Attivo).ToString())
                }).ToList();
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in dzGenericDTO.SearchUsers:{message}", ex.Message);
            return null;
        }
    }
}
