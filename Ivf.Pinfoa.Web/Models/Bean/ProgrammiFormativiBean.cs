namespace Ivf.Pinfoa.Web.Models.Bean;

public class ProgrammiFormativiBean
{
    public int Id { get; set; }
    public string? Titolo { get; set; }
    public string? CodiceFiscaleEnteFormatore { get; set; }
    public string? NomeEnteFormatore { get; set; }
    public string? Destinatario  { get; set; }
    public int? CodStatoProgramma { get; set; }
    public string? StatoProgramma { get; set; }
    public string? GruppoAnimale { get; set; }
    public string Aree { get;  set; }
    
    public string? CodMetodologiaDidattica { get;  set; }
    
    public string? DescMetodologiaDidattica { get;  set; }
    public string AreeCode { get;  set; }
    public bool Stato { get; set; }
    public string? StatoString { get; set; }

    public string StatoDetail => Stato ? "Attivo" : "Cessato";
    
    public int? NumEventi { get; set; }
    
    public string DataEvento { get; set; }
    
    public string AnnoEvento { get; set; }
    public string MeseEvento { get; set; }
    public DateTime? DataInizio { get; set; }
    public DateTime? DataFine { get; set; }
    public string Endpoint { get; set; }
    
    public DateTime? DataInizioPrecA { get; set; }
    public DateTime? DataInizioPostA { get; set; }
    
    public string? DataInizioS { get; set; }
    public bool FlgGestioneEsterna { get; set; } = false;
    public string? EnteFormatore { get; set; }
    public string? Norma { get; set; }
    public string? NormaBreve { get; set; }
    public string? IdNorma { get; set; }
}