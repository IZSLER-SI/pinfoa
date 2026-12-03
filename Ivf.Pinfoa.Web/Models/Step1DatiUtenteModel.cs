using Ivf.Pinfoa.Data.Model;
using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Web.ValidationAttribute;

namespace Ivf.Pinfoa.Web.Models
{
    public class Step1DatiUtenteModel
    {
        #region Properties

        
        public string Cittadinanza { get; set; }
        
        [CodiceFiscaleValido(ErrorMessage = "Il campo Codice Fiscale deve essere un codice fiscale valido")]
        public string CodiceFiscale { get; set; }

        [Required(ErrorMessage = "Il campo Cognome è obbligatorio")]
        public string Cognome { get; set; }

        [Required(ErrorMessage = "Il campo Data di nascita è obbligatorio")]
        public DateTime? DataNascita { get; set; }

        [Required(ErrorMessage = "Il campo Mail è obbligatorio")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo Email formalmente non corretto")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Il campo Luogo di nascita è obbligatorio")]
        public string LuogoNascita { get; set; }
        public string Nazionalita { get; set; }
        
        [Required(ErrorMessage = "Il campo Nome è obbligatorio")]
        public string Nome { get; set; }
        
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Indirizzo PEC formalmente non corretto")]
        public string Pec { get; set; }
        
        [Required(ErrorMessage = "Il campo Numero di recapito telefonico è obbligatorio")]
        public string RecapitoTelefonico { get; set; }
        public string TipologiaEnteFormatore { get; set; }
        public string? TipologiaEnteFormatoreDesc { get; internal set; }
        public string TipologiaRecapitoTelefonico { get; set; }
        public string TipologiaRecapitoTelefonicoDesc { get; internal set; }

        #endregion Properties
    }
}
