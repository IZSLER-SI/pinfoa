namespace Ivf.Pinfoa.Data.Model;

public class EdizioniDocenti : BaseTable
{
    public int IdEdizioneDocente { get; set; }
    public int IdProgrammaFormativoDocente { get; set; }
    public int IdEdizione { get; set; }
    public virtual ProgrammiFormativiDocenti ProgrammaFormativoDocente { get; set; }
    public virtual Edizioni Edizione { get; set; }
}