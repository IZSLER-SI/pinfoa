using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;
using Ivf.Pinfoa.Web.ValidationAttribute;

namespace Ivf.Pinfoa.Web.Models;

public class Docente
{
    public int? Id { get; set; }
    [Required(ErrorMessage = "Il campo Nome è obbligatorio")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "Il campo Cognome è obbligatorio")]
    public string Cognome { get; set; }
    [CodiceFiscaleValido(ErrorMessage = "Il campo Codice Fiscale deve essere un codice fiscale valido")]
    [Required(ErrorMessage = "Il campo Codice Fiscale è obbligatorio")]
    public string CodiceFiscale { get; set; }
    [Required(ErrorMessage = "Il campo Titolo di studio è obbligatorio")]
    public dzGenericDTO TitoloStudio { get; set; } = new();

    public dzGenericDTO Ruolo { get; set; } = new();

    [Required(ErrorMessage = "Il documento del CV è obbligatorio")]
    public Allegati Cv { get; set; }
    public bool StatoAttivo { get; set; }
    public bool Show { get;set; } = false;
    
    public bool isNew { get;set; } = false;
}