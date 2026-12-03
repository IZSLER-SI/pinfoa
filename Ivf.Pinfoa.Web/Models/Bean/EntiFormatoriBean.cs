namespace Ivf.Pinfoa.Web.Models.Bean;

public class EntiFormatoriBean
{
    public int Id { get; set; }
    public string? Denominazione { get; set; }
    public string? CodiceFiscale { get; set; }
    public string? Tipologia { get; set; }
    public string? TipologiaCoodice { get; set; }
    public string? Area { get; set; }
    public List<string>? AreeSelected { get; set; }
    public string? NumTelefonoSop { get; set; }
    public bool Stato { get; set; }

    public string StatoDetail => Stato ? "Attivo" : "Cessato";
}