namespace Ivf.Pinfoa.Web.Models.Bean;

public class EventiBean
{
    public int Id { get; set; }
    
    public int IdPf { get; set; }
    public string? Titolo { get; set; }
    public DateTime? Inizio { get; set; }
    public DateTime? Fine { get; set; }
    
    public string? InizioDesc { get; set; }
    public string? FineDesc { get; set; }
    public string? CodiceFiscaleEnteFormatore { get; set; }
    public string? NomeEnteFormatore { get; set; }
    public string? Destinatario { get; set; }
    public string? GruppoAnimale { get; set; }
    public string Aree { get;  set; }
    public string AreeCode { get;  set; }
    public string? StatoEvento { get; set; }
    public string? StatoEventoDesc { get; set; }
    public bool Stato { get; set; }
    public string? StatoString { get; set; }
    public string? LocandinaPath { get; set; }
    public string? Norma { get; set; }
    public string? NormaBreve { get; set; }
    public string? IdNorma { get; set; }

    public string StatoDetail => Stato ? "Attivo" : "Cessato";
}