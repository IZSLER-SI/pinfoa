using System.ComponentModel.DataAnnotations;
namespace Ivf.Pinfoa.Data.Model
{
    public class Indirizzi : BaseTable
    {
        public int IdIndirizzo { get; set; }
        [Required(ErrorMessage = "Il campo Indirizzo è obbligatorio")]
        public string? Indirizzo { get; set; }
        [Required(ErrorMessage = "Il campo civico è obbligatorio")]
        public string? Civico { get; set; }
        [Required(ErrorMessage = "Il CAP è obbligatorio")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "CAP non formalmente corretto")]
        public string? Cap { get; set; }
        [Required(ErrorMessage = "Il campo provincia è obbligatorio")]
        public string? CodiceProvincia { get; set; }
        [Required(ErrorMessage = "Il campo comune è obbligatorio")]
        public string? Comune { get; set; }
        public string? Nazione { get; set; }
        public virtual DatiResidenza DatiResidenza { get; set; }
        public virtual EntiFormatori DatiEnteFormatoreLegale { get; set; }
        public virtual EntiFormatori DatiEnteFormatoreOperativa { get; set; }
        public virtual Edizioni Edizione { get; set; }

    }
}
