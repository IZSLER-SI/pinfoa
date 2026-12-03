using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Models;

public class Step4ProgrammaFormativo
{
    public int Id { get; set; }
    public dzGenericDTO Stato { get; set; }
    [Required(ErrorMessage = "Il campo Area di competenza è obbligatorio")]
    [MinLength(1, ErrorMessage = "Deve essere selezionato almeno un area di competenza")]
    public List<dzGenericDTO> AreaCompetenza { get; set; } = new ();
    public List<dzGenericDTO> StoricoAreaCompetenza { get; set; } = new ();
    public List<dzGenericDTO>? ListAreaCompetenza { get; set; } = new ();
    public string TitoloEdizione { get; set; }
    [Required(ErrorMessage = "Il campo Numero Max partecipanti è obbligatorio")]
    [Range(1, int.MaxValue, ErrorMessage = "Il numero massimo di partecipanti deve essere almeno 1")]
    public int MaxPartecipanti { get; set; }
    [Required(ErrorMessage = "Il campo Data inizio evento è obbligatorio")]
    [DateComparison(ErrorMessage = "Il campo Data fine evento è minore/uguale di Data inizio evento")]
    [DateTimeNotDefault(ErrorMessage = "Il campo Data inizio evento è obbligatorio")]
    public DateTime InizioEvento { get; set; }
    [Required(ErrorMessage = "Il campo Data fine evento è obbligatorio")]
    [DateTimeNotDefault(ErrorMessage = "Il campo Data fine evento è obbligatorio")]
    public DateTime FineEvento { get; set; }
    public List<SoggettiFormati> ListSoggettiFormati { get; set; } = new ();
    public int CodiceFlagValidazione { get; set; }
}