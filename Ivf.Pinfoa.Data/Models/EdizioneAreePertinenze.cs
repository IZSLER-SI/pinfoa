namespace Ivf.Pinfoa.Data.Model;

public class EdizioneAreePertinenze : BaseTable
{
    public int IdEdizioneAreaPertinenza { get; set; }
    public int IdEdizione  { get; set; }
    public int IdProgrammaFormativoAreaPertinenza { get; set; }
    
    public virtual Edizioni Edizione { get; set; }
    public virtual ProgrammiFormativiAreePertinenze ProgrammaFormativoAreaPertinenza { get; set; }
}