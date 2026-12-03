using Ivf.Pinfoa.Web.Models.DTO;

namespace Ivf.Pinfoa.Web.Models;

public class Storico
{
    public DateTime Data { get; set; }
    public dzGenericDTO Stato { get; set; }
    public string Utente { get; set; }
    public string NoteStato { get; set; }
}