namespace Ivf.Pinfoa.Data.Model;

public class V_Ricerca_Utenti
{
    public string? Id_User { get; set; }
    public string? Nome { get; set; }
    public string? Cognome { get; set; }
    public string? Codice_Fiscale { get; set; }
    public string? Email { get; set; }
    public string? Ruolo { get; set; }
    public string? Cod_Ruolo { get; set; }
    public int? Id_Ente { get; set; }
    public string? Ente { get; set; }
    public string Stato_Iscrizione { get; set; }
    public bool Flg_Attivo { get; set; }
}