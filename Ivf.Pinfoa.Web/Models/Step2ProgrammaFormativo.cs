using System.ComponentModel.DataAnnotations;
using Ivf.Pinfoa.Web.Models.DTO;
using Microsoft.IdentityModel.Tokens;

namespace Ivf.Pinfoa.Web.Models;

public class Step2ProgrammaFormativo
{
    [Required(ErrorMessage = "Il campo Metodologia didattica è obbligatorio")]
    public dzGenericDTO? MetodologiaDidattica { get; set; }
    
    [Required(ErrorMessage = "Selezionare l'ente validatore")]
    [MinLength(1, ErrorMessage = "Deve essere selezionato almeno un area di competenza")]
    public List<dzGenericDTO> AreaCompetenza { get; set; } = new ();
    
    public List<dzGenericDTO> AreaCompetenzaStorico { get; set; } = new ();
    
    public bool FlgRiduzioneOrario20 { get; set; }
    public bool FlgRiduzioneOrario30 { get; set; }
    
    [Required(ErrorMessage = "Il campo Gruppo specie di animali è obbligatorio")]
    [MinLength(1, ErrorMessage = "Deve essere selezionato almeno un gruppo specie di animali")]
    public List<GroupData> GruppiSelezionati { get; set; } = new ();
    public List<GroupData> GruppiSelezionatiStorico { get; set; } = new ();
    public string GruppoValore
    {
        get => !GruppiSelezionati.IsNullOrEmpty()
            ? GruppiSelezionati.Select(gs => gs.Valore).Aggregate((a, b) => a + ", " + b)
            : string.Empty;
        set => throw new NotImplementedException();
    }
}