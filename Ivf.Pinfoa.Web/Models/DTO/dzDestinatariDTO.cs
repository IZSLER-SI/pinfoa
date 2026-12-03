namespace Ivf.Pinfoa.Web.Models.DTO;

/// <summary>
/// DTO per i destinatari dei programmi formativi,
/// estende dzGenericDTO
/// e aggiunge la proprietà IdNorma per identificare la norma di riferimento associata al destinatario.
/// </summary>
public class dzDestinatariDTO : dzGenericDTO
{
    public string? IdNorma { get; set; }
}