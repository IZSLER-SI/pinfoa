using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Services.Interfaces;

public interface IDictionaryService
{
    Task<DzEndpoint?> GetEndpointWithCode(string code);
}
