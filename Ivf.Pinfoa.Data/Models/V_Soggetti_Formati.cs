namespace Ivf.Pinfoa.Data.Model;

public class V_Soggetti_Formati
{
    public int Id_Soggetto_Formato { get; set; }
    public string Codice_Fiscale { get; set; }
    public string Cognome { get; set; }
    public string Nome { get; set; }
    public DateTime? Dt_Superamento_corso { get; set; }
    public DateTime? Dt_Scadenza_Formazione { get; set; }
    public int Id_Programma_Formativo { get; set; }
    
    public virtual ProgrammiFormativi ProgrammaFormativo { get; set; }
}