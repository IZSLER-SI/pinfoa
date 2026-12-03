namespace Ivf.Pinfoa.Data.Model;

public class ProgrammiFormativiDocenti : BaseTable
{
    public int IdProgrammaFormativoDocente { get; set; }
    
    public string? CodiceRuolo { get; set; }
    public string? Nome { get; set; }
    public string? Cognome { get; set; }
    public string? CodiceFiscale { get; set; }
    public string? TitoloStudio { get; set; }
    public bool FlgVisibilita { get; set; }
    public DateOnly DataAggiornamentoCV { get; set; }
    
    public int IdProgrammaFormativo { get; set; }
    public virtual ProgrammiFormativi ProgrammaFormativo { get; set; }
    
    public int? IdAllegatoCV { get; set; }
    public virtual Allegati? AllegatoCV { get; set; }
    
    public virtual List<EdizioniDocenti> EdizioneDocente { get; set; }
}