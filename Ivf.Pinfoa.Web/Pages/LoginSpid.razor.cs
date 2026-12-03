namespace Ivf.Pinfoa.Web.Pages;

public class SpidServiceModel
{
    public string Url { get; set; }
    public string Servizio { get; set; }
}


public partial class LoginSpid
{
    public SpidServiceModel Model { get; set; } = new SpidServiceModel();
}
