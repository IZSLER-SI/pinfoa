using Ivf.Pinfoa.Data.Utility;

namespace Ivf.Pinfoa.Data.Model;

public class ProgrammiFormativi : BaseTable
{
    public int IdProgrammaFormativo { get; set; }
    public string Titolo { get; set; }
    public string? TipoProduzione { get; set; }
    public string? CodiceRuoloDestinazione { get; set; }
    public bool? FlgRiduzioneOrario30 { get; set; }
    public bool? FlgRiduzioneOrario20 { get; set; }
    public string? CodiceMetodologiaDidatica { get; set; }
    public string? CodiceTipoVerificaFinale { get; set; }
    public string? CodiceTipoCorso { get; set; } = ClassificationUtil.COD_TIPO_CORSO_STANDARD;
    public DateTime? DataPresentazione { get; set; }
    public int IdStato { get; set; }
    public string? NoteStato { get; set; }
    public DateTime DataUltimoAggiornamentoStato { get; set; }
    public string IdUserUtimoAggiornamentoStato { get; set; }
    public bool FlagGestioneEsterna { get; set; } = false;

    public int IdNormaRiferimento { get; set; }
    public virtual NormeRiferimento NormeRiferimento { get; set; }
    
    public int? IdEnteFormatore { get; set; }
    public virtual EntiFormatori? EnteFormatore { get; set; }
    
    public int? IdAllegatoProgrammaFormativo { get; set; }
    public virtual Allegati? AllegatoProgrammaFormativo { get; set; }

    public virtual List<ProgrammiFormativiAreePertinenze> ProgrammaFormativoAreaPertinenza { get; set; }
    public virtual List<ProgrammiFormativiDocenti> ProgrammaFormativoDocente { get; set; }
    public virtual List<ProgrammiFormativiGruppiAnimali> ProgrammaFormativoGruppoAnimale { get; set; }
    public virtual List<Edizioni> Edizioni { get; set; }
    public virtual List<V_Soggetti_Formati> VSoggettiFormati { get; set; }
    public virtual List<ProgrammiFormativiStorico> ProgrammiFormativiStoricos { get; set; }
}