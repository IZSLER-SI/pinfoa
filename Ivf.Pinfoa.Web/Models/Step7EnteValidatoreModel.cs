using System.ComponentModel.DataAnnotations;

namespace Ivf.Pinfoa.Web.Models
{
    public class Step7EnteValidatoreModel
    {
        #region Properties

        [Required(ErrorMessage = "Il campo Codice Fiscale è obbligatorio")]
        public string? CodiceFiscale { get; internal set; }

        [Required(ErrorMessage = "Il campo Ragione Sociale è obbligatorio")]
        public string? RagioneSociale { get; internal set; }

        public string? RegioneOperazioni { get; internal set; }
        
        [Required(ErrorMessage = "Il campo Regioni in cui opera è obbligatorio")]
        public List<string> RegioneOperazioniList { get; internal set; }

        #endregion Properties
    }
}
