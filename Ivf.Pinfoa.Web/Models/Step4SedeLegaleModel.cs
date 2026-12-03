using System.ComponentModel.DataAnnotations;

namespace Ivf.Pinfoa.Web.Models
{
    public class Step4SedeLegaleModel
    {
        #region Properties

        [Required(ErrorMessage = "Il campo CAP è obbligatorio")]
        [RegularExpression(@"^\d{5}$", ErrorMessage = "CAP non formalmente corretto")]
        public string? Cap { get; internal set; }

        [Required(ErrorMessage = "Il campo Comune è obbligatorio")]
        public string? Comune { get; internal set; }
        public string? ComuneDesc { get; internal set; }

        [Required(ErrorMessage = "Il campo Indirizzo Email è obbligatorio")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo Email formalmente non corretto")]
        public string? Email { get; internal set; }

        [Required(ErrorMessage = "Il campo Indirizzo è obbligatorio")]
        public string? Indirizzo { get; internal set; }

        //[Required(ErrorMessage = "Il campo Nazione è obbligatorio")]
        //public string? Nazione { get; internal set; }
        //public string? NazioneDesc { get; internal set; }

        [Required(ErrorMessage = "Il campo Numero Civico è obbligatorio")]
        public string? NumeroCivico { get; internal set; }
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo PEC formalmente non corretto")]

        public string? Pec { get; internal set; }

        [Required(ErrorMessage = "Il campo Provincia è obbligatorio")]
        public string? Provincia { get; internal set; }
        public string? ProvinciaDesc { get; internal set; }

        [Required(ErrorMessage = "Il campo Numero di telefono è obbligatorio")]
        public string RecapitoTelefonico { get; internal set; }

        #endregion Properties
    }
}
