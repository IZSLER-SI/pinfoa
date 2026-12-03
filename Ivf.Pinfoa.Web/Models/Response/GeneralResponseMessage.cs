namespace Ivf.Pinfoa.Web.Models.Response;

public class GeneralResponseMessage
{
    public string ReturnCode { get; internal set; }
    public string Message { get; internal set; }
    public string? Redirect { get; internal set; }
}
