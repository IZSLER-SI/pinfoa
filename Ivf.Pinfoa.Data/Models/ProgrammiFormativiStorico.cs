namespace Ivf.Pinfoa.Data.Model;

public class ProgrammiFormativiStorico : BaseTable
{
    public int IdProgrammaFormativoStorico { get; set; }
    public int IdProgrammaFormativo { get; set; }
    public string Titolo { get; set; }
    public string? TipoProduzione { get; set; }
    public string? CodiceRuoloDestinazione { get; set; }
    public bool? FlgRiduzioneOrario30 { get; set; }
    public bool? FlgRiduzioneOrario20 { get; set; }
    public string? CodiceMetodologiaDidatica { get; set; }
    public string? CodiceTipoVerificaFinale { get; set; }
    public string? CodiceTipoCorso { get; set; }
    public DateTime? DataPresentazione { get; set; }
    public int IdStato { get; set; }
    public string? NoteStato { get; set; }
    public DateTime DataUltimoAggiornamentoStato { get; set; }
    public string IdUserUtimoAggiornamentoStato { get; set; }
    public int IdNormaRiferimento { get; set; }
    public int IdEnteFormatore { get; set; }
    public int? IdAllegatoProgrammaFormativo { get; set; }
    public DateTime DtStoricoInserimento { get; set; } = DateTime.Now;
    public bool FlagGestioneEsterna { get; set; } = false;
    
    public virtual ProgrammiFormativi ProgrammiFormativi { get; set; }
}