using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Services.Interfaces;

public interface IDestinatariService
{
    Task<IEnumerable<dzDestinatariDTO>> GetDestinatariAsync();
}