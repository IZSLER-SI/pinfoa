using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Utility;

namespace Ivf.Pinfoa.Web.Models;

public class Step5ProgrammaFormativo
{
    public string MetodologiaDidattica { get; set; }
    [RequiredIfTrue("IsPresenza", ErrorMessage = "Il campo Denominazione Sede è obbligatorio")]
    public string DenominazioneSede { get; set; }
    [RequiredIfTrue("IsPresenza", ErrorMessage = "Il campo Indirizzo è obbligatorio")]
    public Indirizzi Indirizzo { get; set; } = new ();
    
    [RequiredIfTrue("IsFAD", ErrorMessage = "Il campo Url è obbligatorio")]
    [RegularExpression(@"^(?:http(s)?:\/\/)?[\w.-]+(?:\.[\w\.-]+)+[\w\-\._~:/?#[\]@!\$&'\(\)\*\+,;=.]+$", ErrorMessage = "Il campo Url deve essere un URL valido. Inserire link con 'https://' od 'http://'")]
    public string Url { get; set; }
    
    public bool IsFAD => MetodologiaDidattica != GeneralUtils.CODICEPRESENTE;
    public bool IsPresenza => MetodologiaDidattica == GeneralUtils.CODICEPRESENTE;

}