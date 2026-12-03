namespace Ivf.Pinfoa.Web.Models.Client.FastId;

public class ProfileResponse
{
    public Boolean success { get; set;}
    public FastIdDataObject data { get; set;}
    public List<string> errors { get; set;}
}