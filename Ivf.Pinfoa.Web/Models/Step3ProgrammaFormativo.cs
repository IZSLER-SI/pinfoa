using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Data.Model;
using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Models;

public class Step3ProgrammaFormativo
{
    [Required(ErrorMessage = "Il campo Tipologia Verifica Finale didattica è obbligatorio")]
    public dzGenericDTO? TipologiaVerificaFinale { get; set; }
    public Allegati? Allegato { get; set; }
    [Required(ErrorMessage = "Il campo Data presentazione del programma è obbligatorio")]
    public DateTime DataPresentazioneProgramma { get; set; }
    public Docente Responsabile { get; set; } = new ();
    public List<Docente> Docenti { get; set; } = [];
    public List<Edizione> Edizioni { get; set; } = [];
    public List<Storico> Storico { get; set; } = [];
}