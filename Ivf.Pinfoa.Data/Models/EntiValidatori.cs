using System.Collections.ObjectModel;

namespace Ivf.Pinfoa.Data.Model
{
    public class EntiValidatori : BaseTable
    {

        public int IdEnteValidatore { get; set; }
        public string? RagioneSociale { get; set; }
        public string? CodiceFiscale { get; set; }
        public string? CodideListRegioniCompetenza { get; set; }
        
        public virtual ICollection<RacUserEntiValidatori> RacUserEntiValidatori { get; set; }
    }
}
