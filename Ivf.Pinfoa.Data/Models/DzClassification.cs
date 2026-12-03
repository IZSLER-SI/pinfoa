using System.ComponentModel;

namespace Ivf.Pinfoa.Data.Model
{
    public enum DzType
    {
        [Description("TipoRecapitoTelefonico")] TPRECTELE,
        [Description("CodiceStatoIscrizione")] CDSTATOISC,
        [Description("TipoLogin")] CDTPLOGIN,
        [Description("TipoAllegato")] CDTPALLEGA,
        [Description("TipoEnteFornitore")] CDTIPENFOR,
        [Description("CodiceRuoloSoggetto")] CDRUOLOSOG,
        [Description("Ruolo")] RUODESTFOR,
        [Description("MettologiaDidatica")] MET_DIDATT,
        [Description("Regione")] REGIONI_2,
        [Description("TipologiaVerificaFinale")] TP_VER_FIN,
        [Description("CodiceNazione")] CODNAZION,
        [Description("Stati")] CODSTPRFOR,
        [Description("Gruppo Animali")] GRPANIMALE,
        [Description("Titoli Studio")] TITOLOSTUD,
        [Description("Docenti")] RUOPROGFOR,
        [Description("Formatti Ammessi")] FORMATO_OK,
        [Description("Spazio Massimo consetito Val")] MAXDIMALL,
        [Description("MetologiaDidatica")] MET_DIDAT2,
        [Description("TipoCorso")] CDTPCORSO
    }

    public class DzClassification : BaseTable
    {
        public int IdClassification { get; set; }
        public string Codice { get; set; }
        public int? Val0 { get; set; }
        public string? Val1 { get; set; }
        public string? Val2 { get; set; }
        public string? Val3 { get; set; }
        public int? Ordine { get; set; }
        public string? Note { get; set; }
    }
}
