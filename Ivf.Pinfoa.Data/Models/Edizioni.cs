namespace Ivf.Pinfoa.Data.Model;

public class Edizioni : BaseTable
{
    public int IdEdizione { get; set; }
    public string Titolo { get; set; }
    public int? NumeroMassimoPartedipanti { get; set; }
    public DateTime DataInizio { get; set; }
    public DateTime DataFine { get; set; }
    public string? SedeSvolgimento { get; set; }
    
    public string? EndpointFad { get; set; }
    public string? EmailSegretaria { get; set; }
    public string? NumeroTelefonoSegreteria { get; set; }
    public int IdStato { get; set; }
    public string? NoteStato { get; set; }
    public DateTime? DtAssunzioneResponsabilita  { get; set; }
    public int CodiceFlagClonazione { get; set; }
    public int IdEdizioneOriginario { get; set; }
    public int? IdAllegatoEdizione { get; set; }
    public virtual Allegati? AllegatoEdizione { get; set; }
    public int? IdProgrammaFormativo { get; set; }
    public virtual ProgrammiFormativi? ProgrammaFormativo { get; set; }
    public int? IdIndirizzoSvolgimento { get; set; }
    public virtual Indirizzi? IndirizzoSvolgimento { get; set; }
    public virtual List<SoggettiFormati>? SoggettoFormato { get; set; }
    public virtual List<EdizioniDocenti>? EdizioniDocenti { get; set; }
    public virtual List<EdizioneAreePertinenze>? EdizioniAreePertinenze { get; set; }
    public virtual List<EdizioniStorico>? EdizioniStoricos { get; set; }

}