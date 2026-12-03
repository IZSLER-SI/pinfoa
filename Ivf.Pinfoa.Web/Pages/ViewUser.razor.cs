using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.EntityFrameworkCore;
using SweetAlert.Blazor;
using System.Security.Claims;


namespace Ivf.Pinfoa.Web.Pages
{
    public partial class ViewUser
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
        
        public async Task LoadUserToView(string idUser)
        {
            try
            {
                model = new DtoUser(dbContext, LoggerFactory);
                await model.LoadUserToView(idUser);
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
            mainLayout.ToggleLoading(true);

            navigationManager.LocationChanged += OnNavigate;
            NavigationManager.NavigateTo("/edituser");
        }

        private void OnNavigate(object sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
        {
            navigationManager.LocationChanged -= OnNavigate;
            mainLayout.ToggleLoading(false);
        }


        #endregion Private Methods
    }
}
