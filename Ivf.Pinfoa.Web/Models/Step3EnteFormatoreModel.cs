using System.ComponentModel.DataAnnotations;

namespace Ivf.Pinfoa.Web.Models
{
    public class Step3EnteFormatoreModel
    {
        #region Properties

        [Required(ErrorMessage = "Il campo Codice Fiscale è obbligatorio")]
        public string? CodiceFiscale { get; internal set; }
        public int? DocumentoDelega { get; internal set; }
        
        [RegularExpression(@"^\d{11}$", ErrorMessage = "Il campo Partita Iva ammette solo 11 caratteri numerici")]
        public string? PartitaIva { get; internal set; }

        [Required(ErrorMessage = "Il campo Ragione Sociale è obbligatorio")]
        public string? RagioneSociale { get; internal set; }

        [Required(ErrorMessage = "Il campo Ruolo del soggetto presso l'Ente formatore è obbligatorio")]
        public string? RuoloSoggetto { get; internal set; }
        public string? RuoloSoggettoDesc { get; internal set; }

        [Required(ErrorMessage = "Il campo Tipologia è obbligatorio")]
        public string? TipologiEnteFormatore { get; internal set; }
        public string? TipologiEnteFormatoreDesc { get; internal set; }

        #endregion Properties
    }
}
