namespace Ivf.Pinfoa.Web.Models;

public class GroupData
{
    public int Id { get; set; }
    public string? Codice { get; set; }
    public string? Padre { get; set; }
    public string? Valore { get; set; }
    public bool HasChildren { get; set; }
    public List<GroupData>? Data { get; set; }
}