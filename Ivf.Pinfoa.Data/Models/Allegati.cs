namespace Ivf.Pinfoa.Data.Model
{
    public class Allegati : BaseTable
    {
        public int IdAllegati { get; set; }
        public string NomeFile { get; set; }
        public string Formato { get; set; }
        public string CodiceTipoAllegato { get; set; }
        public string? Note { get; set; }
        public string? Endpoint { get; set; }
        public string? CodiceDocumentale { get; set; }
        public string? CodiceConservazione { get; set; }
        public string? CodiceEsternoAllegato { get; set; }
        public bool FlagDaRicevere { get; set; } = false;

        public virtual EntiFormatori? DatiEnteFormatore { get; set; }
        public virtual Edizioni? Edizione { get; set; }
        public virtual ProgrammiFormativi? ProgrammaFormativo { get; set; }
        public virtual ProgrammiFormativiDocenti? ProgrammaFormativoDocente { get; set; }
    }
}
