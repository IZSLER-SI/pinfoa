namespace Ivf.Pinfoa.Data.Model
{
    public class BaseTable
    {
        public bool Attivo { get; set; } = true;
        public DateTime DtInsertimento { get; set; }
        public DateTime? DtUltimoAggiornamento { get; set; }
        public string? UtenteUltimoAggiornamento { get; set; }
    }
}
