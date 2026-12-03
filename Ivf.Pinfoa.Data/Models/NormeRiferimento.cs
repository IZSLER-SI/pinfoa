namespace Ivf.Pinfoa.Data.Model;

public class NormeRiferimento : BaseTable
{
    public int IdNormaRiferimento { get; set; }
    public string Nome { get; set; }
    public string Descrizione { get; set; }
    public string NomeBreve { get; set; }
    public string Note { get; set; }
    public bool FlgSelezionabile { get; set; }

    public virtual List<ProgrammiFormativi> ProgrammaFormativo { get; set; }
}