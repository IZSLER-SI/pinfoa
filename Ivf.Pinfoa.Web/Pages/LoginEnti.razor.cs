namespace Ivf.Pinfoa.Web.Pages;

public class LoginEntiServiceModel
{
    public string Url { get; set; }
    public string Servizio { get; set; }
}


public partial class LoginEnti
{
    public LoginEntiServiceModel Model { get; set; } = new LoginEntiServiceModel();
}
