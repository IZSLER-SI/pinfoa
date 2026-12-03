namespace Ivf.Pinfoa.Data.Model
{
    public class AspnetUsersInfoLogin : BaseTable
    {
        public int IdInfoLogin { get; set; }
        public string IdUser { get; set; }
        public string SessionId { get; set; }
        public string SessionNote { get; set; }
        public string TipoLogin { get; set; }
        public string CodiceUtenteLogin { get; set; }
        public bool SessioneAttiva { get; set; }

    }
}
