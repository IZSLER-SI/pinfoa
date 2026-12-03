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
public class DestinatariService : IDestinatariService
{
    private readonly PinfoaDbContext _context;

    public DestinatariService(PinfoaDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Recupera l'elenco dei destinatari dei programmi formativi,
    /// unendo i dati dalla tabella DzClassification e NormeRiferimento.
    /// </summary>
    /// <returns></returns>
    public async Task<IEnumerable<dzDestinatariDTO>> GetDestinatariAsync()
    {
        return await _context.DzClassification.AsNoTrackingWithIdentityResolution()
            .Where(dz => dz.Codice == "RUODESTFOR")
            .Join(
                _context.NormeRiferimento,
                dz => dz.Val3,
                nr => Convert.ToString(nr.IdNormaRiferimento),
            (dz, ri) => new dzDestinatariDTO
                {
                    Codice = $"{dz.Val1}",
                    Valore = $"{dz.Val2} ({ri.NomeBreve})",
                    IdNorma = ri.IdNormaRiferimento.ToString()
                })
            .ToListAsync();
    }
}