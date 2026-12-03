using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Models.DTO;

/// <summary>
/// Un avviso da mostrare all'utente. Titolo può mancare, il testo mai.
/// </summary>
public record AvvisoUtente(string? Titolo, string Testo);

/// <summary>
/// Legge gli avvisi attivi (DZ_CLASSIFICATION con CODICE = 'AVVISOUSER')
/// destinati a un ruolo. Le righe con VLR0 nullo valgono per tutti i ruoli.
/// </summary>
public class DtoAvvisoUtente(PinfoaDbContext dbContext)
{
    public List<AvvisoUtente> GetAvvisi(string? role)
    {
        try
        {
            var codiceRuolo = RoleUtils.GetCodiceRuolo(role);

            return dbContext.DzClassification.AsNoTracking()
                .Where(x => x.Codice == GeneralUtils.DZ_CODE_AVVISO_UTENTE
                            && x.Attivo
                            && (x.Val0 == null || x.Val0 == codiceRuolo)
                            && x.Val3 != null
                            && x.Val3 != "")
                .OrderBy(x => x.Ordine)
                .Select(x => new AvvisoUtente(x.Val2, x.Val3!))
                .ToList();
        }
        catch (Exception ex)
        {
            // Un avviso non deve mai impedire il login: si logga e si prosegue a vuoto
            LogHelper.Error(
                "DtoAvvisoUtente",
                "GetAvvisi",
                "Error",
                ex.Message,
                ex.StackTrace ?? string.Empty);
            return new List<AvvisoUtente>();
        }
    }
}
