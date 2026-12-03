namespace Ivf.Pinfoa.Web.Models.Client.FastId;

public class TokenRequest
{
    public string applicationId { get; set;}
    public string returnURL { get; set;}
    public string returnURLError { get; set;}
    public Boolean autoRedirectOnError { get; set;}
    public string type { get; set;}
    public string serviceName { get; set;}
    public string attrSet { get; set;}
}