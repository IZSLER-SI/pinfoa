using Ivf.Pinfoa.Web.Models.DTO;
using SweetAlert.Blazor;
using System.Security.Claims;

namespace Ivf.Pinfoa.Web.Pages
{

    public partial class EditEnteFormatore
    {
        public DtoUser model { get; set; }

        public async Task LoadModel(ClaimsPrincipal user)
        {
            try
            {
                model = new DtoUser(dbContext, LoggerFactory);
                model.LoadModel(user);

            }
            catch (Exception ex)
            {
                Logger.LogError($"{ex}");
                await SweetAlertService.ShowAlert(new AlertArgs
                {
                    Title = "Error",
                    Text = "Si è verificato un errore imprevisto, riprovare più tardi.",
                    DangerMode = true,
                    Button = new { Text = "Chiudi" }
                });
            }
        }
    }
}
