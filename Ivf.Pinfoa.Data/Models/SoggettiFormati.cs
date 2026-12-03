namespace Ivf.Pinfoa.Data.Model;

public class SoggettiFormati : BaseTable
{
    public int IdSoggettoFormato { get; set; }
    
    public string CodiceFiscale { get; set; }
    public string Nome { get; set; }
    public string Cognome { get; set; }
    public DateOnly DataSuperamentoCorso { get; set; }
    public DateOnly DataScadenzaFormazione  { get; set; }

    public int IdEdizione { get; set; }
    public Edizioni Edizione { get; set; }
}