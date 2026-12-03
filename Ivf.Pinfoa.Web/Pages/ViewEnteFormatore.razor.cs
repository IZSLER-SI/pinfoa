using Ivf.Pinfoa.Web.Models.DTO;
using SweetAlert.Blazor;
using System.Security.Claims;

namespace Ivf.Pinfoa.Web.Pages
{
    public partial class ViewEnteFormatore
    {
        #region Properties

        public DtoUser model { get; set; }
        public bool canEditEnteFormatore { get; set; }
        public bool isAmministratore { get; set; }

        #endregion Properties

        #region Public Methods

        public async Task LoadModel(ClaimsPrincipal user)
        {
            try
            {
                model = new DtoUser(dbContext, LoggerFactory);
                if (string.IsNullOrEmpty(Id))
                {
                    await model.LoadModel(user);

                }
                else
                {
                    await model.LoadEnteFormatore(int.Parse(Id));

                }
                    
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
        
        public async Task CanEditEnteFormatore(ClaimsPrincipal user)
        {
            try
            {
                canEditEnteFormatore = await model.CanEditEnteFormatore(user);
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
        private async Task EditEnteFormatore()
        {
            mainLayout.ToggleLoading(true);

            navigationManager.LocationChanged += OnNavigate;
            NavigationManager.NavigateTo("/EditEnteFormatore");
        }

        private void AddDelegato()
        {
            if (!string.IsNullOrEmpty(Id))
                NavigationManager.NavigateTo($"/aggiungiDelegato/{Id}");
        }

        private void OnNavigate(object sender, Microsoft.AspNetCore.Components.Routing.LocationChangedEventArgs e)
        {
            navigationManager.LocationChanged -= OnNavigate;
            mainLayout.ToggleLoading(false);
        }

        #endregion Private Methods
    }
}
