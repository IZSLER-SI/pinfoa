namespace Ivf.Pinfoa.Data.Model;

public class SwitchInvioEmailDaValidare : BaseTable
{
    public int IdSwitchInvioEmailDaValidare { get; set; }
    public string? IdUser { get; set; }
    public DateOnly DataInvio { get; set; }
    public string? SIdEdizioni  { get; set; }
    public int CodiceStatoElaborazione { get; set; } = 0;
    public string? NoteElaborazione  { get; set; }
    public string? Email  { get; set; }
    public string? Titolo  { get; set; }
    
    public string? Tabella  { get; set; }
    
    public string? NomeEnteFormatore  { get; set; }
    
    public DateOnly? DataValidazioneAutomatica { get; set; }
    
    public string? DataValidazioneAutomaticaString { get; set; }
}