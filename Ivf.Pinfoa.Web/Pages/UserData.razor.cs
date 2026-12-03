using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;
using SweetAlert.Blazor;
using System.Security.Claims;

namespace Ivf.Pinfoa.Web.Pages
{
    public partial class UserData
    {
        #region Properties

        public DtoUser model { get; set; }

        #endregion Properties

        #region Public Methods

        public async Task LoadModel(ClaimsPrincipal user)
        {
            try
            {
                model = new DtoUser(dbContext, LoggerFactory);
                await model.LoadModel(user);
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

        #endregion Public Methods

        #region Private Methods
        private async Task EditUser()
        {
            NavigationManager.NavigateTo("/EditUser");
        }

        #endregion Private Methods
    }
}
