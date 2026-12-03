using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;

namespace Ivf.Pinfoa.Web.Pages.Shared
{
    public partial class _RegistrationStep4
    {
        /// <summary>
        /// selezione provincia su residenza, adegua comuni
        /// </summary>
        /// <returns></returns>
        public async Task ProvinciaFormatoreSedelegaleSelected()
        {
            model.dzComuniSedeLegale = await dbContext.ComuniProvince.AsNoTracking().Where(x => x.CodiceProvincia == model.step4model.Provincia).Select(x => new dzGenericDTO() { Codice = x.IdComuniProvince.ToString(), Valore = x.Comune }).ToListAsync();
        }
    }
}
