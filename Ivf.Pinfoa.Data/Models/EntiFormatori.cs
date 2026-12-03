using System.Collections.ObjectModel;

namespace Ivf.Pinfoa.Data.Model
{
    public class EntiFormatori : BaseTable
    {

        public EntiFormatori()
        {
            IndirizzoSedeLegale = new Indirizzi();
            IndirizzoSedeOperativa = new Indirizzi();
        }

        public int IdEnteFormatore { get; set; }
        public string IdUserCreatore { get; set; }
        public string? CodiceTipologia { get; set; }
        public string? RagioneSociale { get; set; }
        public string? CodiceFiscale { get; set; }
        public string? PartitaIva { get; set; }
        
        public int? IdAllegatoDocDelega { get; set; }
        public int? IdIndirizzoSl { get; set; }
        public string? NumTelefonoSl { get; set; }
        public string? EmailSl { get; set; }
        public string? PecSl { get; set; }
        public string? CodiceListRegioniOperativo { get; set; }
        public int? IdIndirizzoSop { get; set; }
        public string? NumTelefonoSop { get; set; }
        public string? EmailSop { get; set; }
        public string? PecSop { get; set; }
        public string? NomeRefSegr { get; set; }
        public string? CognomeRefSegr { get; set; }
        public string? NumTelefonoRefSegr { get; set; }
        public string? EmailRefSegr { get; set; }

        public virtual ICollection<RacUserEntiFormatori> RacUserEntiFormatori { get; set; }
        public virtual Allegati Allegati { get; set; }
        public virtual Indirizzi IndirizzoSedeLegale { get; set; }
        public virtual Indirizzi IndirizzoSedeOperativa { get; set; }
        public virtual List<ProgrammiFormativi> ProgrammaFormativo { get; set; }

    }
}
