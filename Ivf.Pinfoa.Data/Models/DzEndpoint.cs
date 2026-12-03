namespace Ivf.Pinfoa.Data.Model
{
    public class DzEndpoint : BaseTable
    {
        public int IdEndpoint { get; set; }
        public string Codice { get; set; }
        public string Endpoint { get; set; }
        public string? Tns { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
        public string? Key { get; set; }
        public string? Note { get; set; }

    }
}
