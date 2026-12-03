namespace Ivf.Pinfoa.Web.Models
{
    public class NewUserModel
    {
        public string CodiceFiscale { get; internal set; }
        public string Email { get; internal set; }
        public string Nome { get; internal set; }
        public string Cognome { get; internal set; }
        public string Telefono { get; internal set; }
        public bool Consultatore { get; internal set; } = false;
    }
}