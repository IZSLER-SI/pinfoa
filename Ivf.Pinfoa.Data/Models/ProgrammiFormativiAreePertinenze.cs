namespace Ivf.Pinfoa.Data.Model;

public class ProgrammiFormativiAreePertinenze : BaseTable
{
    public int IdProgrammaFormativoAreaPertinenza { get; set; }
    public string CodRegione2 { get; set; }
    public int IdProgrammaFormativo { get; set; }
    
    public virtual ProgrammiFormativi ProgrammaFormativo { get; set; }
    public virtual List<EdizioneAreePertinenze> EdizioniAreePertinenze { get; set; }
}