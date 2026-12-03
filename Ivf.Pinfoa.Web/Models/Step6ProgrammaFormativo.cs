using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;

namespace Ivf.Pinfoa.Web.Models;

public class Step6ProgrammaFormativo
{
    [Required(ErrorMessage = "Il campo Email segreteria è obbligatorio")]
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Il campo Email deve essere un indirizzo di posta elettronica valido")]
    public string Email { get; set; }
    
    [Required(ErrorMessage = "Il campo Telefono segreteria è obbligatorio")]
    [MinLengthTrimmed(8, ErrorMessage = "Il numero Telefono segreteria deve avere almeno 8 caratteri")]
    public string Telefono { get; set; }

    [Required(ErrorMessage = "La locandina dell'evento formativo è obbligatoria")]
    public Allegati Allegato { get; set; }
    public List<Docente> Docenti { get; set; } = [];
    [Required(ErrorMessage = "Deve essere selezionato almeno un docente")]
    [MinLength(1, ErrorMessage = "Deve essere selezionato almeno un docente")]
    public List<Docente> DocentiSelezionati { get; set; } = [];
    public List<Storico> Storico { get; set; } = [];
    public DateTime? DtAssunzioneResponsabilita { get; set; }
}