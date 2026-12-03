using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Ivf.Pinfoa.Web.Services;

/// <summary>
/// Servizio per la gestione dei destinatari dei programmi formativi.
/// </summary>
public class DictionaryService : IDictionaryService
{
    private readonly PinfoaDbContext _context;

    public DictionaryService(PinfoaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Recupera l'elenco dei destinatari dei programmi formativi,
    /// unendo i dati dalla tabella DzClassification e NormeRiferimento.
    /// </summary>
    /// <returns></returns>
    public async Task<DzEndpoint?> GetEndpointWithCode(string code)
    {
        return await _context.DzEndpoint.FirstOrDefaultAsync(e =>
            e.Attivo && e.Codice.Equals(code));
    }
}
