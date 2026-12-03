using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Models;

public class Edizione
{
    public dzGenericDTO Stato { get; set; }
    public int Id { get; set; }
    public string Titolo { get; set; }
    public DateTime Inizio { get; set; }
    public DateTime Fine { get; set; }
    public string Denominazione { get; set; }
    public string Fad { get; set; }
}