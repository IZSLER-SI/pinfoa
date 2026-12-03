namespace Ivf.Pinfoa.Web.Pages;

public class LoginConsultatoriServiceModel
{
    public string Url { get; set; }
    public string Servizio { get; set; }
}


public partial class LoginConsultatori
{
    public LoginConsultatoriServiceModel ConsModel { get; set; } = new LoginConsultatoriServiceModel();
}
