using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Models;

public class Step1ProgrammaFormativo
{
    public int? Id { get; set; }
    public int? IdEnteFormatore { get; set; }
    public dzGenericDTO Stato { get; set; }
    
    [Required(ErrorMessage = "Il campo Titolo è obbligatorio")]
    [MinLengthTrimmed(10, ErrorMessage = "Il campo Titolo deve avere almeno 10 caratteri")]
    public string Titolo { get; set; }
    
    [Required(ErrorMessage = "Il campo Ruolo e mansione è obbligatorio")]
    public dzGenericDTO? RuoloDestinazione { get; set; }
    
    public string? TipologiaProduzione { get; set; }
    
    [Required(ErrorMessage = "Il campo Norma di riferimento è obbligatorio")]
    public dzGenericDTO Norma { get; set; }
    
    public EnteFormatore EnteFormatore { get; set; } = new ();
    
    public IEnumerable<dzGenericDTO> TipologiaEnteFormatore { get; set; } = new List<dzGenericDTO>();
    public bool FlagEstero { get; set; }
}