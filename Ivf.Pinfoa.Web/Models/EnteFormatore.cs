using Ivf.Pinfoa.Data.Model;

namespace Ivf.Pinfoa.Web.Models;

public class EnteFormatore
{
    public string? CodiceTipologia { get; set; }
    public string? RagioneSociale { get; set; }
    public string? CodiceFiscale { get; set; }
    public string? PartitaIva { get; set; }
    public string? EmailSop { get; set; }
    public string? NomeRefSegr { get; set; }
    public string? CognomeRefSegr { get; set; }
    public string? NumTelefonoSop { get; set; }

    public string Referente => $"{CognomeRefSegr} {NomeRefSegr}";
    public string Fiscale => string.IsNullOrEmpty(PartitaIva) ? CodiceFiscale : PartitaIva;
}