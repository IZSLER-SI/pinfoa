namespace Ivf.Pinfoa.Web.Pages;

public class SpidConsultatoriServiceModel
{
    public string Url { get; set; }
    public string Servizio { get; set; }
}


public partial class LoginSpidConsultatori
{
    public SpidConsultatoriServiceModel ConsModel { get; set; } = new SpidConsultatoriServiceModel();
}
