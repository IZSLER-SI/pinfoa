using Ivf.Pinfoa.Data.Model;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Models.DTO;

public class DtoClassification(PinfoaDbContext dbContext)
{
    #region Public Methods

    public async Task<dzGenericDTO> Get(DzType type, string id)
    {
        try
        {
            var dto = await dbContext.DzClassification.AsNoTracking()
                .Where(i => i.Codice == type.ToString() && i.Val1 == id && i.Attivo)
                .Select(x => new dzGenericDTO()
                {
                    Codice = x.Val1,
                    Valore = x.Val2,
                })
                .SingleOrDefaultAsync();

            return dto;
        }
        catch (Exception e)
        {
            return null;
        }
    }


    public IEnumerable<dzGenericDTO> GetAll(DzType type)
    {
        try
        {
            return dbContext.DzClassification.AsNoTracking()
                .Where(i => i.Codice == type.ToString() && i.Attivo)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO()
                {
                    Codice = x.Val1,
                    Valore = x.Val2,
                })
                .ToList();
        }
        catch (Exception e)
        {
            return null;
        }
    }

    public async Task<IEnumerable<dzGenericDTO>> GetAllAsync(DzType type)
    {
        try
        {
            return await dbContext.DzClassification.AsNoTracking()
                .Where(i => i.Codice == type.ToString() && i.Attivo)
                .OrderBy(x => x.Ordine)
                .Select(x => new dzGenericDTO()
                {
                    Codice = x.Val1,
                    Valore = x.Val2,
                })
                .ToListAsync();
        }
        catch (Exception e)
        {
            return null;
        }
    }

    #endregion Public Methods
}
