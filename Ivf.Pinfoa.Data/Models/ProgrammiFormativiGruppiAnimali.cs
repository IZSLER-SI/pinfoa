namespace Ivf.Pinfoa.Data.Model;

public class ProgrammiFormativiGruppiAnimali : BaseTable
{
    public int IdProgrammaFormativoGruppoAnimale { get; set; }
    public string CodiceGruppoAnimale { get; set; }
    public int IdProgrammaFormativo { get; set; }
    
    public virtual ProgrammiFormativi ProgrammaFormativo { get; set; }
    
}